#!/usr/bin/env python3
"""release_notes.py: group Conventional Commits from `git log` into release-notes sections.

    python3 release_notes.py --from v1.0.0 --to HEAD
    python3 release_notes.py --format json

Exit codes: 0 = success, 1 = git error, 2 = invalid arguments.
Standard library only. Output matches release-notes.cs exactly.
"""

from __future__ import annotations

import argparse
import json
import re
import subprocess
import sys
from datetime import datetime, timezone

# Output order. Anything unrecognised lands in "other".
SECTIONS = [
    ("breaking", "⚠️ Breaking changes"),
    ("feat", "✨ Features"),
    ("fix", "🐛 Bug fixes"),
    ("perf", "⚡ Performance"),
    ("docs", "📚 Documentation"),
    ("other", "🧹 Other changes"),
]

HEADER = re.compile(r"^(?P<type>[a-zA-Z]+)(\((?P<scope>[^)]+)\))?(?P<bang>!)?:\s*(?P<subject>.+)$")


def git(*arguments: str) -> subprocess.CompletedProcess[str]:
    """Run git with an argument list (never a shell string) and capture output."""
    return subprocess.run(["git", *arguments], capture_output=True, text=True, encoding="utf-8")


def main() -> int:
    parser = argparse.ArgumentParser(prog="release-notes", description="Group Conventional Commits into release notes.")
    parser.add_argument("--from", dest="from_ref", help="start of range, exclusive (default: latest tag reachable from --to)")
    parser.add_argument("--to", dest="to_ref", default="HEAD", help="end of range, inclusive (default: HEAD)")
    parser.add_argument("--format", choices=["markdown", "json"], default="markdown", help="output format")
    args = parser.parse_args()  # argparse exits with code 2 on invalid arguments

    # 1. Read git history
    if git("rev-parse", "--is-inside-work-tree").returncode != 0:
        print("error: not inside a git repository", file=sys.stderr)
        return 1

    from_ref = args.from_ref
    if from_ref is None:
        tag = git("describe", "--tags", "--abbrev=0", args.to_ref)
        if tag.returncode == 0:
            from_ref = tag.stdout.strip()

    rev_range = args.to_ref if from_ref is None else f"{from_ref}..{args.to_ref}"
    # %x1f = unit separator between fields, %x1e = record separator between commits.
    log = git("log", "--no-merges", "--pretty=format:%h%x1f%s%x1f%b%x1e", rev_range)
    if log.returncode != 0:
        print(f"error: git log failed for range '{rev_range}': {log.stderr.strip()}", file=sys.stderr)
        return 1

    # 2. Classify each commit
    sections: dict[str, list[dict]] = {key: [] for key, _ in SECTIONS}
    commit_count = 0

    for record in filter(None, log.stdout.split("\x1e")):
        fields = record.strip("\r\n").split("\x1f")
        if len(fields) < 2:
            continue
        commit_count += 1
        hash_, subject_line = fields[0], fields[1]
        body = fields[2] if len(fields) > 2 else ""

        match = HEADER.match(subject_line)
        if not match:
            sections["other"].append({"hash": hash_, "scope": None, "subject": subject_line})
            continue

        commit_type = match["type"].lower()
        is_breaking = bool(match["bang"]) or "BREAKING CHANGE" in body
        key = "breaking" if is_breaking else commit_type if commit_type in sections else "other"
        sections[key].append({"hash": hash_, "scope": match["scope"], "subject": match["subject"].strip()})

    non_empty = [
        {"key": key, "title": title, "items": sections[key]} for key, title in SECTIONS if sections[key]
    ]

    # 3. Write the output
    if args.format == "json":
        print(json.dumps({"range": rev_range, "commitCount": commit_count, "sections": non_empty}, indent=2, ensure_ascii=False))
        return 0

    lines = [
        f"# Release notes: {rev_range}",
        "",
        f"_Generated from {commit_count} commit(s) on {datetime.now(timezone.utc):%Y-%m-%d}._",
    ]
    if commit_count == 0:
        lines += ["", "No commits found in this range."]

    for section in non_empty:
        lines += ["", f"## {section['title']}", ""]
        for c in section["items"]:
            prefix = f"**{c['scope']}:** " if c["scope"] else ""
            lines.append(f"- {prefix}{c['subject']} ({c['hash']})")

    sys.stdout.write("\n".join(lines) + "\n")
    return 0


if __name__ == "__main__":
    # Force UTF-8 so emoji headings print correctly on Windows consoles too.
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    sys.exit(main())
