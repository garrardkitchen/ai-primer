#!/usr/bin/env python3
"""implement_story.py: pick up a GitLab user story, let an AI agent implement it, open a draft MR.

Designed to run on a schedule (cron, launchd, Task Scheduler, GitLab CI). Same behaviour as implement-story.cs.

    python3 implement_story.py --prompt prompts/implement-story.md --label ai-ready --agent kiro
    python3 implement_story.py --prompt prompts/implement-story.md --issue 42 --dry-run

Flow: fetch issue (glab) → new branch → run agent headless → verify (dotnet test) → commit → push → draft MR.
The agent never commits or pushes; this script does, but only after verification passes.

Exit codes: 0 = done (MR opened, questions posted, or nothing to do), 1 = a step failed, 2 = invalid arguments.
"""

import argparse
import json
import os
import re
import subprocess
import sys


def run(command: list[str], echo: bool = False) -> subprocess.CompletedProcess[str]:
    """Run without a shell (no quoting bugs); stdin is closed so agents can never wait for input."""
    if echo:
        print(f"▶ {command[0]} {command[1] if len(command) > 1 else ''} ...", flush=True)
    try:
        return subprocess.run(command, capture_output=True, text=True, encoding="utf-8", stdin=subprocess.DEVNULL)
    except FileNotFoundError:
        return subprocess.CompletedProcess(command, 127, "", f"'{command[0]}' is not installed or not on PATH")


def shorten(s: str) -> str:
    return (s[:57] + "..." if len(s) > 60 else s).replace("\r\n", " ").replace("\n", " ")


def preview(command: list[str]) -> subprocess.CompletedProcess[str]:
    shown = " ".join(f'"{shorten(a)}"' if (" " in a or "\n" in a) else a for a in command)
    print(f"[dry run] {shown}")
    return subprocess.CompletedProcess(command, 0, "", "")


def main() -> int:
    parser = argparse.ArgumentParser(prog="implement-story", description="Implement a GitLab user story with an AI agent.")
    parser.add_argument("--prompt", required=True, help="prompt template with {{iid}} {{title}} {{description}} {{url}}")
    parser.add_argument("--issue", help="GitLab issue number to implement")
    parser.add_argument("--label", help="or: take the oldest open issue with this label (e.g. ai-ready)")
    parser.add_argument("--agent", choices=["kiro", "copilot"], default="kiro", help="which CLI agent to run headless")
    parser.add_argument("--base", default="main", help="target branch for the merge request")
    parser.add_argument("--verify", default="dotnet test", help="command that must pass before committing")
    parser.add_argument("--issue-json", help="read the issue from a JSON file instead of calling glab (for testing)")
    parser.add_argument("--dry-run", action="store_true", help="print commands that would change anything")
    args = parser.parse_args()  # argparse exits with code 2 on invalid arguments

    def fail(message: str, code: int) -> int:
        print(f"error: {message}", file=sys.stderr)
        if code == 2:
            parser.print_usage(sys.stderr)
        return code

    if not os.path.isfile(args.prompt):
        return fail("--prompt must point to an existing file", 2)
    if args.issue_json is None and (args.issue is None) == (args.label is None):
        return fail("give exactly one of --issue or --label", 2)
    if args.issue is not None and not re.fullmatch(r"\d+", args.issue):
        return fail("--issue must be a number", 2)

    def step(command: list[str], what: str) -> bool:
        result = preview(command) if args.dry_run else run(command, echo=True)
        if result.returncode == 0:
            return True
        print(f"❌ {what} failed: {result.stderr.strip()}", file=sys.stderr)
        return False

    # 2. Fetch the issue (read-only, so it runs even in --dry-run)
    if args.issue_json:
        with open(args.issue_json, encoding="utf-8") as f:
            issue_text = f.read()
    else:
        fetch = (run(["glab", "issue", "view", args.issue, "--output", "json"]) if args.issue
                 else run(["glab", "issue", "list", "--label", args.label, "--output", "json"]))
        if fetch.returncode != 0:
            return fail(f"glab failed: {fetch.stderr.strip()}", 1)
        issue_text = fetch.stdout

    # `glab issue list` returns an array; pick the oldest (lowest iid). `view` returns one object.
    data = json.loads(issue_text)
    issue = min(data, key=lambda e: e["iid"]) if isinstance(data, list) and data else (None if isinstance(data, list) else data)
    if issue is None:
        print("No matching issues. Nothing to do.")
        return 0

    iid, title = str(issue["iid"]), issue.get("title") or ""
    description, url = issue.get("description") or "", issue.get("web_url") or ""
    print(f"📋 Issue #{iid}: {title}")

    # 3. Build the prompt and branch name
    with open(args.prompt, encoding="utf-8") as f:
        prompt = (f.read().replace("{{iid}}", iid).replace("{{title}}", title)
                  .replace("{{description}}", description).replace("{{url}}", url))
    slug = re.sub("[^a-z0-9]+", "-", title.lower()).strip("-")
    branch = f"ai/{iid}-{slug[:40].rstrip('-') if len(slug) > 40 else slug}"

    # 4. Run the pipeline
    # Claim the story first so the next scheduled run doesn't pick it up again.
    if args.label and not step(["glab", "issue", "update", iid, "--unlabel", args.label, "--label", "ai-in-progress"], "claim issue"):
        return 1
    # Always branch from the latest remote base, never from a stale local copy.
    if not step(["git", "fetch", "origin", args.base], "fetch base branch"):
        return 1
    if not step(["git", "switch", "-c", branch, f"origin/{args.base}"], "create branch"):
        return 1

    agent_command = (
        ["kiro-cli", "chat", "--no-interactive", "--trust-tools=fs_read,fs_write,execute_bash,grep,glob", prompt]
        if args.agent == "kiro"
        else ["copilot", "-p", prompt, "--allow-all-tools", "--deny-tool=shell(git push)", "--no-ask-user", "-s"])
    agent_run = preview(agent_command) if args.dry_run else run(agent_command, echo=True)
    if agent_run.returncode != 0:
        return fail(f"{args.agent} exited with {agent_run.returncode}", 1)

    # The agent was told to write questions instead of guessing. Post them, hand the issue back to a human, and stop.
    if os.path.isfile("AI_QUESTIONS.md"):
        with open("AI_QUESTIONS.md", encoding="utf-8") as f:
            step(["glab", "issue", "note", iid, "-m", "**The AI agent has questions before it can start** (posted by automation):\n\n" + f.read()],
                 "post questions")
        step(["glab", "issue", "update", iid, "--unlabel", "ai-in-progress", "--label", "ai-needs-info"], "relabel issue")
        if not args.dry_run:
            os.remove("AI_QUESTIONS.md")  # so the next run doesn't re-post stale questions
        return 0

    if not args.dry_run and not run(["git", "status", "--porcelain"]).stdout.strip():
        print("The agent made no changes. Nothing to commit.")
        return 0

    shell = ["cmd", "/c", args.verify] if os.name == "nt" else ["sh", "-c", args.verify]
    if not step(shell, "verify"):
        return fail("verification failed; leaving the branch for a human to inspect", 1)

    summary = "(agent summary)" if args.dry_run else agent_run.stdout.strip()
    for command, what in [
        (["git", "add", "--all"], "stage"),
        (["git", "commit", "-m", f"feat: {title} (#{iid})"], "commit"),
        (["git", "push", "-u", "origin", branch], "push"),
        (["glab", "mr", "create", "--source-branch", branch, "--target-branch", args.base,
          "--title", f"Draft: {title} (#{iid})", "--description", f"{summary}\n\nCloses #{iid}",
          "--label", "ai-generated", "--draft", "--remove-source-branch", "--yes"], "open merge request"),
    ]:
        if not step(command, what):
            return 1

    print(f"[dry run] complete: nothing was changed for #{iid}" if args.dry_run
          else f"✅ Draft merge request opened for #{iid} from {branch}")
    return 0


if __name__ == "__main__":
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    sys.exit(main())
