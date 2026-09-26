#!/usr/bin/env python3
"""dep_age.py: find NuGet, PyPI and npm dependencies and classify how far behind they are.

    🔴 High   = a major version behind (likely breaking changes)
    🟠 Medium = a minor version behind
    🟡 Low    = a patch version behind

    python3 dep_age.py --path ./src
    python3 dep_age.py --format json --fail-on high

Exit codes: 0 = success, 2 = invalid arguments, 3 = findings at or above --fail-on.
Standard library only. Output matches dep-age.cs.
"""

from __future__ import annotations

import argparse
import json
import os
import re
import sys
import urllib.error
import urllib.parse
import urllib.request
import xml.etree.ElementTree as ET
from concurrent.futures import ThreadPoolExecutor
from datetime import datetime, timezone

SKIP_DIRS = {".git", "bin", "obj", "node_modules", ".venv", "venv", "__pycache__", "artifacts"}
FILE_BASED_PACKAGE = re.compile(r"^#:package\s+([^@\s]+)@(\S+)")
REQUIREMENT = re.compile(r"^\s*([A-Za-z0-9_.\-]+)(\[[^\]]*\])?\s*==\s*([0-9][^\s;#]*)")
NPM_VERSION = re.compile(r"^[\^~>=v\s]*(\d+(\.\d+){0,2})")
SEMVER = re.compile(r"^v?(\d+)(?:\.(\d+))?(?:\.(\d+))?")
RANK = {"high": 0, "medium": 1, "low": 2}
LABEL = {"high": "🔴 High", "medium": "🟠 Medium", "low": "🟡 Low"}


# ---- Scanning --------------------------------------------------------------------------

def walk(directory: str):
    """Yield files in a stable order: files first, then sub-folders (skipping build/vendor folders)."""
    entries = sorted(os.listdir(directory))
    for name in entries:
        path = os.path.join(directory, name)
        if os.path.isfile(path):
            yield path
    for name in entries:
        path = os.path.join(directory, name)
        if os.path.isdir(path) and name not in SKIP_DIRS:
            yield from walk(path)


def from_msbuild(path: str, rel: str):
    try:
        tree = ET.parse(path)
    except (ET.ParseError, OSError):
        return
    for e in tree.iter():
        tag = e.tag.split("}")[-1]  # strip any XML namespace
        if tag not in ("PackageReference", "PackageVersion"):
            continue
        package_id = e.get("Include") or e.get("Update")
        version = e.get("Version")
        if version is None:
            child = next((c for c in e if c.tag.split("}")[-1] == "Version"), None)
            version = child.text if child is not None else None
        # Skip MSBuild variables, ranges and wildcards; they can't be compared reliably.
        if not package_id or not version or not version.strip() or any(ch in version for ch in "$[(*"):
            continue
        yield ("nuget", package_id, version.strip(), rel)


def from_file_based_app(path: str, rel: str):
    # Directives must sit at the top of the file, so stop at the first code line.
    with open(path, encoding="utf-8", errors="replace") as f:
        for line in f:
            line = line.rstrip("\r\n")
            if line.startswith(("#!", "//", "#:property", "#:sdk")) or not line.strip():
                continue
            m = FILE_BASED_PACKAGE.match(line)
            if not m:
                if not line.startswith("#:"):
                    return
                continue
            if "*" not in m[2]:
                yield ("nuget", m[1], m[2], rel)


def from_requirements(path: str, rel: str):
    with open(path, encoding="utf-8", errors="replace") as f:
        for line in f:
            m = REQUIREMENT.match(line)
            if m:
                yield ("pypi", m[1], m[3], rel)


def from_package_json(path: str, rel: str):
    try:
        with open(path, encoding="utf-8") as f:
            doc = json.load(f)
    except (json.JSONDecodeError, OSError):
        return
    for section in ("dependencies", "devDependencies"):
        deps = doc.get(section)
        if not isinstance(deps, dict):
            continue
        for name, spec in deps.items():
            m = NPM_VERSION.match(spec if isinstance(spec, str) else "")
            if m:
                yield ("npm", name, m[1], rel)


def scan(root: str) -> list[tuple[str, str, str, str]]:
    results = []
    for path in walk(root):
        name = os.path.basename(path)
        rel = os.path.relpath(path, root).replace("\\", "/")
        if name.endswith((".csproj", ".fsproj")) or name == "Directory.Packages.props":
            results += from_msbuild(path, rel)
        elif name.endswith(".cs"):
            results += from_file_based_app(path, rel)
        elif name.startswith("requirements") and name.endswith(".txt"):
            results += from_requirements(path, rel)
        elif name == "package.json":
            results += from_package_json(path, rel)
    return results


# ---- Registry lookups ----------------------------------------------------------------------

def latest(ecosystem: str, name: str) -> tuple[str | None, str | None]:
    """Return (version, error). Exactly one of them is None."""
    if ecosystem == "nuget":
        url = f"https://api.nuget.org/v3-flatcontainer/{name.lower()}/index.json"
    elif ecosystem == "pypi":
        url = f"https://pypi.org/pypi/{urllib.parse.quote(name)}/json"
    else:
        url = f"https://registry.npmjs.org/{name.replace('/', '%2F')}/latest"

    request = urllib.request.Request(url, headers={"User-Agent": "ai-primer-dep-age/1.0"})
    try:
        with urllib.request.urlopen(request, timeout=15) as response:
            doc = json.load(response)
    except urllib.error.HTTPError as e:
        return (None, "not found in registry") if e.code == 404 else (None, f"registry returned HTTP {e.code}")
    except Exception:
        return None, "lookup failed (network error or timeout)"

    if ecosystem == "nuget":
        # NuGet lists versions oldest-first and includes prereleases (they contain '-').
        stable = [v for v in doc.get("versions", []) if "-" not in v]
        version = stable[-1] if stable else None
    elif ecosystem == "pypi":
        version = doc["info"]["version"]
    else:
        version = doc.get("version")
    return (version, None) if version else (None, "no stable version found")


def parse_version(version: str):
    m = SEMVER.match(version)
    return tuple(int(g) if g else 0 for g in m.groups()) if m else None


def behind(current: str, newest: str) -> str | None:
    """Return 'major', 'minor', 'patch', or None when current is up to date (or newer)."""
    c, n = parse_version(current), parse_version(newest)
    if c is None or n is None:
        return None
    for index, level in enumerate(("major", "minor", "patch")):
        if n[index] != c[index]:
            return level if n[index] > c[index] else None
    return None


# ---- Main -------------------------------------------------------------------------------------

def main() -> int:
    parser = argparse.ArgumentParser(prog="dep-age", description="Classify outdated NuGet, PyPI and npm dependencies.")
    parser.add_argument("--path", default=".", help="folder to scan recursively (default: current folder)")
    parser.add_argument("--format", choices=["markdown", "json"], default="markdown", help="output format")
    parser.add_argument("--fail-on", choices=["none", "low", "medium", "high"], default="none",
                        help="exit with code 3 if any finding is at or above this level")
    args = parser.parse_args()  # argparse exits with code 2 on invalid arguments

    if not os.path.isdir(args.path):
        print(f"error: folder not found: {args.path}", file=sys.stderr)
        return 2

    found = scan(args.path)

    # Look up each unique package once, 8 at a time.
    unique = sorted({(eco, name) for eco, name, _, _ in found})
    with ThreadPoolExecutor(max_workers=8) as pool:
        lookups = dict(zip(unique, pool.map(lambda key: latest(*key), unique)))

    # Group identical name+version pairs so each appears once with every file it was found in.
    groups: dict[tuple[str, str, str], dict] = {}
    for eco, name, version, rel in found:
        entry = groups.setdefault((eco, name.lower(), version), {"eco": eco, "name": name, "version": version, "files": []})
        if rel not in entry["files"]:
            entry["files"].append(rel)

    outdated, unknown, current = [], [], 0
    for g in groups.values():
        newest, error = lookups[(g["eco"], g["name"])]
        if newest is None:
            unknown.append({"name": g["name"], "ecosystem": g["eco"], "reason": error})
            continue
        level = behind(g["version"], newest)
        if level is None:
            current += 1
            continue
        priority = {"major": "high", "minor": "medium"}.get(level, "low")
        outdated.append({"priority": priority, "name": g["name"], "ecosystem": g["eco"], "current": g["version"],
                         "latest": newest, "behind": level, "foundIn": sorted(g["files"])})

    outdated.sort(key=lambda f: (RANK[f["priority"]], f["name"].lower(), f["current"]))
    unknown.sort(key=lambda u: u["name"].lower())

    summary = {p: sum(1 for f in outdated if f["priority"] == p) for p in ("high", "medium", "low")}
    summary.update(current=current, unknown=len(unknown))
    scanned = len(outdated) + current + len(unknown)

    if args.format == "json":
        report = {"path": args.path, "scanned": scanned, "summary": summary, "outdated": outdated, "unknown": unknown}
        print(json.dumps(report, indent=2, ensure_ascii=False))
    else:
        lines = [
            "# Dependency age report",
            "",
            f"_Scanned {scanned} package(s) in `{args.path}` on {datetime.now(timezone.utc):%Y-%m-%d}: "
            f"🔴 {summary['high']} high, 🟠 {summary['medium']} medium, 🟡 {summary['low']} low, ✅ {current} current._",
        ]
        if outdated:
            lines += ["", "| Priority | Package | Ecosystem | Current | Latest | Behind | Found in |", "|---|---|---|---|---|---|---|"]
            lines += [f"| {LABEL[f['priority']]} | {f['name']} | {f['ecosystem']} | {f['current']} | {f['latest']} | "
                      f"{f['behind']} | {', '.join(f['foundIn'])} |" for f in outdated]
        if unknown:
            lines += ["", "## ⚠️ Could not check", ""]
            lines += [f"- `{u['name']}` ({u['ecosystem']}): {u['reason']}" for u in unknown]
        sys.stdout.write("\n".join(lines) + "\n")

    if args.fail_on == "none":
        return 0
    return 3 if any(RANK[f["priority"]] <= RANK[args.fail_on] for f in outdated) else 0


if __name__ == "__main__":
    # Force UTF-8 so emoji output prints correctly on Windows consoles too.
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    sys.exit(main())
