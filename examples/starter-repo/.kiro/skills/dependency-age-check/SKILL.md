---
name: dependency-age-check
description: Find outdated NuGet, PyPI and npm dependencies and classify them as High (major behind), Medium (minor behind) or Low (patch behind), then plan the upgrades. Use when asked about outdated packages, evergreening, dependency updates, upgrade planning or "are we on the latest versions?".
license: MIT
compatibility: Requires the .NET 10 SDK or Python 3.10+, plus network access to api.nuget.org, pypi.org and registry.npmjs.org.
metadata:
  author: ai-primer
  version: "1.0"
---

# Dependency age check

Report how far behind each dependency is, then help plan the upgrades safely.

## Step 1: Pick a runtime

Both scripts scan the same files and give identical output. Use the first one that works:

1. **C# (preferred):** if `dotnet --version` reports `10.` or higher, use
   [scripts/dep-age.cs](scripts/dep-age.cs).
2. **Python:** otherwise, if `python3 --version` (or `python --version` on Windows) reports 3.10 or higher, use
   [scripts/dep_age.py](scripts/dep_age.py).

## Step 2: Run the scan from the repository root

Replace `<skill-dir>` with this skill's folder (for example `.github/skills/dependency-age-check`).

```bash
dotnet run --file <skill-dir>/scripts/dep-age.cs -- --path .
python3 <skill-dir>/scripts/dep_age.py --path .
```

`--file` makes `dotnet` run the script even when the current folder also contains a `.csproj`.

| Option | Default | Meaning |
|---|---|---|
| `--path <dir>` | `.` | Folder to scan recursively (skips `bin`, `obj`, `node_modules`, `.git`, virtual envs) |
| `--format markdown\|json` | `markdown` | Use `json` when you need to process the results further |
| `--fail-on none\|low\|medium\|high` | `none` | Exit with code `3` when findings at or above this level exist (useful in CI) |

It scans `*.csproj`, `*.fsproj`, `Directory.Packages.props`, `#:package` lines in file-based apps (`*.cs`), `requirements*.txt` and `package.json`.

Exit codes: `0` success, `2` invalid arguments, `3` findings at or above `--fail-on`.

## Step 3: Present the report

1. Show the markdown table from the script as-is. It is already sorted High → Medium → Low.
2. Mention anything under **Could not check** and suggest why (private feed, typo, no network).

## Step 4: Assess the High items (major versions behind)

Major upgrades usually contain breaking changes. For each **High** item, follow
[references/upgrade-assessment.md](references/upgrade-assessment.md), which explains how to
grade the impact, show before/after code, and propose an implementation order.

Only load that file when there is at least one High finding.

## Rules

- Never upgrade packages as part of this skill unless the user explicitly asks.
- Upgrade one major version at a time, and run the tests after each one.
- If a package is pinned on purpose (a comment in the project file says so), report it but don't recommend changing it.
