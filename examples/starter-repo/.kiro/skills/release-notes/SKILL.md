---
name: release-notes
description: Generate release notes or a changelog from git history by grouping Conventional Commits (feat, fix, perf, docs, breaking changes). Use when asked to draft release notes, write a changelog, summarise what changed since the last tag, or prepare a release.
license: MIT
compatibility: Requires git plus either the .NET 10 SDK or Python 3.10+. No network access needed.
metadata:
  author: ai-primer
  version: "1.0"
---

# Release notes

Turn git history into clear, human-friendly release notes.

## When to use this skill

- "Draft the release notes for v1.4.0"
- "What changed since the last tag?"
- "Update CHANGELOG.md for this release"

## Step 1: Pick a runtime

Both scripts give identical output. Use the first one that works:

1. **C# (preferred):** if `dotnet --version` reports `10.` or higher, run
   [scripts/release-notes.cs](scripts/release-notes.cs).
2. **Python:** otherwise, if `python3 --version` (or `python --version` on Windows) reports 3.10 or higher, run
   [scripts/release_notes.py](scripts/release_notes.py).

If neither is available, stop and tell the user what to install.

## Step 2: Run the script from the repository root

Replace `<skill-dir>` with this skill's folder (for example `.github/skills/release-notes` or `.kiro/skills/release-notes`).

```bash
# C# (.NET 10 file-based app)
dotnet run --file <skill-dir>/scripts/release-notes.cs -- --from v1.3.0 --to HEAD

# Python
python3 <skill-dir>/scripts/release_notes.py --from v1.3.0 --to HEAD
```

`--file` makes `dotnet` run the script even when the current folder also contains a `.csproj`.

Options (identical for both scripts):

| Option | Default | Meaning |
|---|---|---|
| `--from <ref>` | latest tag reachable from `--to` | Start of the range (exclusive) |
| `--to <ref>` | `HEAD` | End of the range (inclusive) |
| `--format markdown\|json` | `markdown` | Output format |
| `--help` | | Show usage |

Exit codes: `0` success, `1` git error (for example not a git repo or unknown ref), `2` invalid arguments.

## Step 3: Polish the draft

1. Read the script output. It groups commits but does not explain them.
2. Fill in [assets/release-notes-template.md](assets/release-notes-template.md):
   - Write 2 to 4 **Highlights** in plain English, aimed at users rather than developers.
   - Every item under **Breaking changes** needs an **Upgrade notes** entry that says what users must do.
   - Keep the grouped lists from the script output below the highlights.
3. Show the result to the user before writing it anywhere. Only prepend it to `CHANGELOG.md` if asked.

## Rules

- Never invent changes that are not in the script output.
- If the range contains zero commits, say so instead of producing an empty document.
- Do not run `git tag` or `git push`; this skill only reads history.
