#!/usr/bin/env python3
"""guard.py: a "PreToolUse" hook that blocks destructive shell commands.

Works with GitHub Copilot, VS Code and Kiro hooks. Same rules as guard.cs.

How it works:
  1. The agent runtime pipes a JSON description of the tool call to stdin.
  2. We collect every string in that JSON (the payload shapes differ per tool)
     and check them against a list of dangerous patterns.
  3. On a match: print a deny decision to stdout, a reason to stderr, and exit 2.
     Exit code 2 means "block" in Copilot and Kiro; VS Code reads the JSON decision.

Try it:
  echo '{"toolName":"bash","toolArgs":"{\\"command\\":\\"rm -rf /\\"}"}' | python3 guard.py; echo $?
"""

import json
import re
import sys

RULES = [
    (r"\brm\s+-[a-z]*(rf|fr)[a-z]*\b", "recursive force delete (rm -rf)"),
    (r"\bRemove-Item\b.*-Recurse\b.*-Force\b", "recursive force delete (Remove-Item -Recurse -Force)"),
    (r"\bgit\s+push\b.*(--force\b|\s-f\b)", "force push"),
    (r"\bgit\s+reset\s+--hard\b", "git reset --hard discards work"),
    (r"\bgit\s+clean\s+-[a-z]*f", "git clean deletes untracked files"),
    (r"\bdrop\s+(table|database)\b", "dropping a database object"),
    (r"\bmkfs(\.|\s)", "formatting a disk"),
    (r"\bchmod\s+-R\s+777\b", "making everything world-writable"),
    (r"\b(curl|wget)\b[^|]*\|\s*(sudo\s+)?(ba|z)?sh\b", "piping a download straight into a shell"),
]


def collect(text: str, into: list[str]) -> None:
    """Recursively gather every string value. Strings that look like JSON are parsed too,
    because some runtimes send tool arguments as a JSON *string*. Invalid JSON is scanned as text."""
    if text.lstrip().startswith(("{", "[")):
        try:
            walk(json.loads(text), into)
            return
        except json.JSONDecodeError:
            pass  # fall through and scan as plain text
    into.append(text)


def walk(value, into: list[str]) -> None:
    if isinstance(value, dict):
        for v in value.values():
            walk(v, into)
    elif isinstance(value, list):
        for v in value:
            walk(v, into)
    elif isinstance(value, str):
        collect(value, into)


def main() -> int:
    texts: list[str] = []
    collect(sys.stdin.read(), texts)

    for pattern, reason in RULES:
        if any(re.search(pattern, t, re.IGNORECASE) for t in texts):
            message = f"Blocked by guard hook: {reason}. If this is really needed, ask the user to run it themselves."
            # Copilot reads permissionDecision; VS Code reads hookSpecificOutput. Kiro uses the exit code + stderr.
            print(json.dumps({
                "permissionDecision": "deny",
                "permissionDecisionReason": message,
                "hookSpecificOutput": {
                    "hookEventName": "PreToolUse",
                    "permissionDecision": "deny",
                    "permissionDecisionReason": message,
                },
            }))
            print(message, file=sys.stderr)
            return 2

    return 0  # allow: print nothing


if __name__ == "__main__":
    sys.exit(main())
