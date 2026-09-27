#!/usr/bin/env python3
"""acp_probe.py: talk to an Agent Client Protocol (ACP) agent and report what it supports.

ACP is JSON-RPC 2.0 over stdio: the client (usually an editor) starts the agent as a child
process, writes one JSON message per line to its stdin and reads one per line from its stdout.

This probe plays the client role. It:
  1. spawns the agent command (default: `kiro-cli acp`),
  2. sends `initialize` and prints the protocol version, agent info, capabilities and auth methods,
  3. optionally (--new-session) sends `session/new` and prints the session ID,
  4. closes stdin and stops the agent.

It never sends `session/prompt`, so no model is called and no credits are used.

    python3 acp_probe.py
    python3 acp_probe.py --new-session
    python3 acp_probe.py --agent-cmd "copilot --acp" --new-session --verbose

Exit codes: 0 = success, 1 = protocol or agent error, 2 = invalid arguments.
Standard library only. Output matches acp-probe.cs.
"""

from __future__ import annotations

import argparse
import json
import os
import queue
import shlex
import signal
import subprocess
import sys
import threading
import time

PROTOCOL_VERSION = 1  # the ACP major version this client speaks
CLIENT_INFO = {"name": "acp-probe", "title": "ACP Probe (AI Primer)", "version": "1.0.0"}
# Advertise nothing, so the agent must not call fs/* or terminal/* on us.
CLIENT_CAPABILITIES = {"fs": {"readTextFile": False, "writeTextFile": False}, "terminal": False}
SHUTDOWN_GRACE_SECONDS = 3.0


class ProbeError(Exception):
    """A protocol or agent failure. Maps to exit code 1."""


def to_json(value) -> str:
    """Compact JSON, the same text System.Text.Json produces in the C# version."""
    return json.dumps(value, separators=(",", ":"), ensure_ascii=False)


def text(value) -> str:
    """Display form: strings as-is, missing values as empty, everything else as JSON."""
    if value is None:
        return ""
    return value if isinstance(value, str) else to_json(value)


class AcpConnection:
    """A minimal JSON-RPC 2.0 client over a child process's stdin/stdout."""

    def __init__(self, argv: list[str], verbose: bool):
        self.verbose = verbose
        self.next_id = 0
        self.inbox: queue.Queue = queue.Queue()
        self.notifications: list[tuple[str, str]] = []  # (method, sessionUpdate kind)
        try:
            self.proc = subprocess.Popen(
                argv,
                stdin=subprocess.PIPE,
                stdout=subprocess.PIPE,
                stderr=subprocess.PIPE,
                # Own process group, so shutdown also stops any helper processes the agent starts.
                start_new_session=(os.name == "posix"),
            )
        except OSError as e:
            raise ProbeError(f"could not start agent {to_json(argv[0])}: {e.strerror or e}") from e
        threading.Thread(target=self._read_stdout, daemon=True).start()
        threading.Thread(target=self._read_stderr, daemon=True).start()

    def log(self, line: str) -> None:
        if self.verbose:
            print(line, file=sys.stderr, flush=True)

    def _read_stdout(self) -> None:
        for raw in self.proc.stdout:  # one JSON-RPC message per line
            line = raw.decode("utf-8", errors="replace").strip()
            if line:
                self.inbox.put(line)
        self.inbox.put(None)  # EOF: the agent closed stdout or exited

    def _read_stderr(self) -> None:
        # Always drain stderr so the agent can't block on a full pipe; show it only with --verbose.
        for raw in self.proc.stderr:
            self.log("[agent stderr] " + raw.decode("utf-8", errors="replace").rstrip())

    def send(self, message: dict) -> None:
        line = to_json(message)
        self.log("--> " + line)
        try:
            self.proc.stdin.write((line + "\n").encode("utf-8"))
            self.proc.stdin.flush()
        except OSError as e:
            # The agent is gone. Keep reading: its last output (or EOF) explains why.
            self.log(f"[probe] could not write to agent: {e.strerror or e}")

    def request(self, method: str, params: dict, timeout: float) -> dict:
        """Send a request and wait for its response, handling anything that arrives first."""
        request_id = self.next_id
        self.next_id += 1
        self.send({"jsonrpc": "2.0", "id": request_id, "method": method, "params": params})
        deadline = time.monotonic() + timeout
        while True:
            remaining = deadline - time.monotonic()
            if remaining <= 0:
                raise ProbeError(f"timed out after {timeout:g}s waiting for the {method} response")
            try:
                line = self.inbox.get(timeout=remaining)
            except queue.Empty:
                continue
            if line is None:
                raise ProbeError(f"agent exited before answering {method}")
            self.log("<-- " + line)
            try:
                message = json.loads(line)
            except json.JSONDecodeError:
                raise ProbeError(f"agent wrote a line that is not JSON: {line[:200]}") from None
            if not isinstance(message, dict):
                raise ProbeError(f"agent wrote a JSON value that is not a message: {line[:200]}")

            if "method" in message and "id" in message:
                self._answer_agent_request(message)  # the agent is calling us
            elif "method" in message:
                self._record_notification(message)  # one-way message, e.g. session/update
            elif message.get("id") == request_id:
                if "error" in message:
                    err = message["error"] if isinstance(message["error"], dict) else {}
                    detail = f" data={to_json(err['data'])}" if "data" in err else ""
                    raise ProbeError(f"{method} failed: code={text(err.get('code'))} "
                                     f"message={to_json(err.get('message'))}{detail}")
                result = message.get("result")
                return result if isinstance(result, dict) else {}
            else:
                self.log(f"[probe] ignoring response for unknown id {to_json(message.get('id'))}")

    def _record_notification(self, message: dict) -> None:
        params = message.get("params")
        update = params.get("update") if isinstance(params, dict) else None
        kind = update.get("sessionUpdate") if isinstance(update, dict) else None
        self.notifications.append((text(message["method"]), text(kind)))

    def _answer_agent_request(self, message: dict) -> None:
        # We advertise no fs/terminal capabilities and never prompt, so requests are unexpected.
        # Answer anyway: a JSON-RPC peer must reply to every request, or the agent may wait forever.
        if message["method"] == "session/request_permission":
            reply = {"jsonrpc": "2.0", "id": message["id"], "result": {"outcome": {"outcome": "cancelled"}}}
        else:
            reply = {"jsonrpc": "2.0", "id": message["id"],
                     "error": {"code": -32601, "message": f"Method not found: {text(message['method'])}"}}
        self.send(reply)

    def close(self) -> None:
        """Close stdin (the stdio way to say goodbye), then stop the agent if it lingers."""
        try:
            self.proc.stdin.close()
        except OSError:
            pass
        try:
            self.proc.wait(timeout=SHUTDOWN_GRACE_SECONDS)
            self.log(f"[probe] agent exited with code {self.proc.returncode}")
            return
        except subprocess.TimeoutExpired:
            self.log(f"[probe] agent still running after {SHUTDOWN_GRACE_SECONDS:g}s; stopping it")
        for sig, wait in ((signal.SIGTERM, 2.0), (signal.SIGKILL, 2.0)) if os.name == "posix" else ((None, 2.0),):
            try:
                if sig is None:
                    self.proc.kill()
                else:
                    os.killpg(self.proc.pid, sig)  # the whole process group
            except (ProcessLookupError, PermissionError):
                pass
            try:
                self.proc.wait(timeout=wait)
                return
            except subprocess.TimeoutExpired:
                continue


# ---- Output --------------------------------------------------------------------------

def flatten(value, prefix: str = "") -> list[tuple[str, str]]:
    """{"a": {"b": true}} -> [("a.b", "true")]. Empty objects stay as {} (in ACP, {} means "supported")."""
    if isinstance(value, dict) and value:
        rows = []
        for key, child in value.items():
            rows.extend(flatten(child, f"{prefix}.{key}" if prefix else key))
        return rows
    return [(prefix, to_json(value))]


def print_initialize(result: dict) -> None:
    info = result.get("agentInfo") if isinstance(result.get("agentInfo"), dict) else {}
    title = f" \"{text(info.get('title'))}\"" if info.get("title") else ""
    version = f" {text(info.get('version'))}" if info.get("version") else ""
    print(f"Protocol version : {to_json(result.get('protocolVersion'))} (client asked for {PROTOCOL_VERSION})")
    print(f"Agent            : {text(info.get('name')) or '(no agentInfo)'}{title}{version}")

    print("Agent capabilities:")
    caps = result.get("agentCapabilities")
    if isinstance(caps, dict) and caps:
        for key, val in flatten(caps):
            print(f"  {key} = {val}")
    else:
        print("  (none advertised)")

    methods = result.get("authMethods") if isinstance(result.get("authMethods"), list) else []
    print(f"Auth methods     : {len(methods)}")
    for m in methods:
        if not isinstance(m, dict):
            continue
        kind = text(m.get("type")) or "agent"  # no type means "agent" (the agent runs the login)
        desc = f" - {text(m.get('description'))}" if m.get("description") else ""
        print(f"  [{kind}] {text(m.get('id'))}: {text(m.get('name'))}{desc}")

    extra = [k for k in result if k not in ("protocolVersion", "agentInfo", "agentCapabilities", "authMethods")]
    if extra:
        print(f"Other fields     : {', '.join(extra)}")


def print_session(result: dict) -> None:
    print(f"Session ID       : {text(result.get('sessionId'))}")
    shown = {"sessionId"}

    modes = result.get("modes")  # stable v1: Session Modes
    if isinstance(modes, dict):
        available = modes.get("availableModes") if isinstance(modes.get("availableModes"), list) else []
        ids = [text(m.get("id")) for m in available if isinstance(m, dict)]
        print(f"Modes            : current={text(modes.get('currentModeId'))}; available={', '.join(ids)}")
        shown.add("modes")

    models = result.get("models")  # sent by Kiro; not part of the stable v1 schema
    if isinstance(models, dict):
        available = models.get("availableModels") if isinstance(models.get("availableModels"), list) else []
        print(f"Models           : current={text(models.get('currentModelId'))}; available={len(available)}")
        shown.add("models")

    options = result.get("configOptions")  # stable v1: Session Config Options
    if isinstance(options, list):
        print(f"Config options   : {len(options)}")
        for opt in options:
            if isinstance(opt, dict):
                print(f"  {text(opt.get('id'))} = {to_json(opt.get('currentValue'))}")
        shown.add("configOptions")

    extra = [k for k in result if k not in shown]
    if extra:
        print(f"Other fields     : {', '.join(extra)}")


def print_notifications(notes: list[tuple[str, str]]) -> None:
    counts: dict[str, int] = {}
    for method, kind in notes:
        label = f"{method} ({kind})" if kind else method
        counts[label] = counts.get(label, 0) + 1
    print(f"Notifications    : {len(notes)}")
    for label, n in counts.items():
        print(f"  {label} x{n}")


# ---- Main ----------------------------------------------------------------------------

def parse_args(argv: list[str]) -> argparse.Namespace:
    p = argparse.ArgumentParser(description="Probe an Agent Client Protocol (ACP) agent without prompting it.")
    p.add_argument("--agent-cmd", default="kiro-cli acp", help='agent command line (default: "kiro-cli acp")')
    p.add_argument("--new-session", action="store_true", help="also call session/new (cwd = current directory)")
    p.add_argument("--timeout", type=float, default=30.0, help="seconds to wait for each response (default: 30)")
    p.add_argument("--verbose", action="store_true", help="log JSON-RPC traffic and agent stderr to stderr")
    args = p.parse_args(argv)  # argparse exits with code 2 on bad arguments
    if not args.timeout > 0:
        p.error("--timeout must be a number greater than 0")
    try:
        args.argv = shlex.split(args.agent_cmd)
    except ValueError as e:
        p.error(f"--agent-cmd: {e}")
    if not args.argv:
        p.error("--agent-cmd must not be empty")
    return args


def main(argv: list[str]) -> int:
    args = parse_args(argv)
    sys.stdout.reconfigure(line_buffering=True)  # keep stdout and --verbose stderr in order
    print(f"Agent command    : {args.agent_cmd}")
    conn = None
    try:
        conn = AcpConnection(args.argv, args.verbose)
        init = conn.request("initialize", {
            "protocolVersion": PROTOCOL_VERSION,
            "clientCapabilities": CLIENT_CAPABILITIES,
            "clientInfo": CLIENT_INFO,
        }, args.timeout)
        print_initialize(init)
        if init.get("protocolVersion") != PROTOCOL_VERSION:
            # Spec: a client that doesn't support the agent's chosen version SHOULD close the connection.
            raise ProbeError(f"agent chose protocol version {to_json(init.get('protocolVersion'))}, "
                             f"this probe speaks {PROTOCOL_VERSION}")
        if args.new_session:
            session = conn.request("session/new", {"cwd": os.getcwd(), "mcpServers": []}, args.timeout)
            print_session(session)
        print_notifications(conn.notifications)
        return 0
    except ProbeError as e:
        if conn is not None:
            print_notifications(conn.notifications)
        print(f"error: {e}", file=sys.stderr)
        return 1
    finally:
        if conn is not None:
            conn.close()


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
