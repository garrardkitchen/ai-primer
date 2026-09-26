#!/usr/bin/env python3
"""sync_ai_config.py: copy a shared "ai-config" repo into one or more target repos.

Source layout (your shared ai-config repo)       Copied into each target repo as
  AGENTS.md                                      AGENTS.md
  .github/**   (instructions, agents, hooks)     .github/**
  .kiro/**     (steering, agents, hooks)         .kiro/**
  skills/<name>/**                               .github/skills/<name>/** (copilot)
                                                 .kiro/skills/<name>/**   (kiro)
                                                 .claude/skills/<name>/** (claude)

Safe by design: a lock file (.ai-config.lock.json) in each target records what was synced.
Files you changed locally, or files the sync didn't create, are never overwritten; they are
reported as conflicts instead.

    python3 sync_ai_config.py --source ../ai-config --target ../repo-a --target ../repo-b --dry-run

Exit codes: 0 = success, 1 = completed with conflicts, 2 = invalid arguments.
Standard library only. Behaves exactly like sync-ai-config.cs.
"""

import argparse
import hashlib
import json
import os
import shutil
import sys

LOCK_FILE = ".ai-config.lock.json"
SKILL_FOLDERS = {"copilot": ".github/skills", "kiro": ".kiro/skills", "claude": ".claude/skills"}


def file_hash(path: str) -> str:
    with open(path, "rb") as f:
        return hashlib.sha256(f.read()).hexdigest()


def build_plan(source: str, tools: list[str]) -> dict[str, str]:
    """Map each target-relative path to the source file it comes from."""
    plan = {}
    for folder, _, files in os.walk(source):
        for name in files:
            file = os.path.join(folder, name)
            rel = os.path.relpath(file, source).replace("\\", "/")
            if rel == "AGENTS.md" or rel.startswith((".github/", ".kiro/")):
                plan[rel] = file
            elif rel.startswith("skills/"):
                for tool in tools:
                    plan[f"{SKILL_FOLDERS[tool]}/{rel[len('skills/'):]}"] = file
    return dict(sorted(plan.items()))


def sync_target(target: str, plan: dict[str, str], dry_run: bool) -> int:
    print(f"{'[dry run] ' if dry_run else ''}Syncing {target}")
    lock_path = os.path.join(target, LOCK_FILE)
    previous: dict[str, str] = {}
    if os.path.exists(lock_path):
        with open(lock_path, encoding="utf-8") as f:
            previous = json.load(f)["files"]
    nxt: dict[str, str] = {}
    counts = {"added": 0, "updated": 0, "unchanged": 0, "removed": 0, "conflict": 0}

    def report(action: str, path: str, note: str | None = None) -> None:
        counts[action] += 1
        if action != "unchanged":
            print(f"  {action:<9} {path}{'' if note is None else f'  ({note})'}")

    def copy(src: str, dest: str) -> None:
        if not dry_run:
            os.makedirs(os.path.dirname(dest), exist_ok=True)
            shutil.copyfile(src, dest)

    for rel, source_file in plan.items():
        dest = os.path.join(target, rel)
        new_hash = file_hash(source_file)

        if not os.path.exists(dest):
            copy(source_file, dest)
            nxt[rel] = new_hash
            report("added", rel)
            continue

        current_hash = file_hash(dest)
        managed = rel in previous

        if current_hash == new_hash:
            nxt[rel] = new_hash
            report("unchanged", rel)
        elif managed and current_hash == previous[rel]:
            copy(source_file, dest)
            nxt[rel] = new_hash
            report("updated", rel)
        else:
            if managed:
                nxt[rel] = previous[rel]  # keep tracking it so the conflict is reported again next time
            report("conflict", rel, "changed locally" if managed else "not created by sync")

    # Files synced last time that are no longer in the source.
    for rel, locked_hash in sorted(previous.items()):
        if rel in plan:
            continue
        dest = os.path.join(target, rel)
        if not os.path.exists(dest):
            continue
        if file_hash(dest) == locked_hash:
            if not dry_run:
                os.remove(dest)
            report("removed", rel)
        else:
            nxt[rel] = locked_hash
            report("conflict", rel, "removed from source but changed locally")

    if not dry_run:
        with open(lock_path, "w", encoding="utf-8", newline="\n") as f:
            f.write(json.dumps({"files": dict(sorted(nxt.items()))}, indent=2) + "\n")

    print(f"  summary: {counts['added']} added, {counts['updated']} updated, {counts['unchanged']} unchanged, "
          f"{counts['removed']} removed, {counts['conflict']} conflict(s)")
    return counts["conflict"]


def main() -> int:
    parser = argparse.ArgumentParser(prog="sync-ai-config", description="Copy a shared ai-config repo into target repos.")
    parser.add_argument("--source", required=True, help="your shared ai-config repo (checked out locally)")
    parser.add_argument("--target", action="append", required=True, help="a repo to update (repeatable)")
    parser.add_argument("--tools", default="copilot,kiro", help="where to copy skills/: any of copilot,kiro,claude")
    parser.add_argument("--dry-run", action="store_true", help="show what would change without writing anything")
    args = parser.parse_args()  # argparse exits with code 2 on invalid arguments

    tools = [t.strip() for t in args.tools.split(",") if t.strip()]
    if not os.path.isdir(args.source) or any(not os.path.isdir(t) for t in args.target) or any(t not in SKILL_FOLDERS for t in tools):
        print("error: --source and every --target must be existing folders; --tools must be copilot, kiro and/or claude",
              file=sys.stderr)
        return 2

    plan = build_plan(args.source, tools)
    conflicts = sum(sync_target(t, plan, args.dry_run) for t in args.target)
    return 1 if conflicts else 0


if __name__ == "__main__":
    sys.exit(main())
