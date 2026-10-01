# Chapter 04: Agent Skills (Copilot, Claude Code, Kiro)

> **Level:** 🟡 Intermediate · **Time:** ~50 min · **Applies to:** GitHub Copilot (VS Code, CLI, cloud agent) · Claude Code · Kiro (IDE, CLI, Web, Mobile)
>
> **Prerequisites:** [Chapter 02](02-instruction-files.md), [Chapter 03](03-kiro-steering.md)
>
> **Stage:** 🟡 Practitioner ([stage guide](../stages/practitioner/README.md))

Instructions and steering tell an agent how your repo *is*. Skills teach it how to *do* something: a step-by-step procedure, with scripts and templates, that it loads only when the job calls for it. Better still, one skill folder works in GitHub Copilot, Claude Code and Kiro.

## 🎯 What you will learn

- You will be able to explain the Agent Skills open standard and lay out a skill folder (`SKILL.md`, `scripts/`, `references/`, `assets/`).
- You will be able to write valid, portable `SKILL.md` frontmatter and describe how [progressive disclosure](../appendices/b-glossary.md#progressive-disclosure) keeps skills cheap.
- You will be able to install and invoke a skill in Copilot, Claude Code and Kiro, and know where each tool looks.
- You will be able to ship one skill to all three tools with a copy or sync strategy.
- You will be able to write skill scripts as C# [file-based apps](../appendices/b-glossary.md#file-based-app) (and Python) that agents can run safely.

## 💡 Why it's important

Say your team writes release notes by hand every sprint. Before skills, you'd paste a long "how we write release notes" section into `copilot-instructions.md`. It then costs [tokens](../appendices/b-glossary.md#token) on *every* request, including "rename this variable", and the agent still has to guess how to group commits.

With a skill, the agent sees a one-line description until someone says "draft the release notes". Only then does it load the procedure, run a tested script that groups the commits the same way every time, and fill in a template. You get cheaper context, repeatable output, and a folder that works in all three tools.

## 📖 Content

### What it is

A [skill](../appendices/b-glossary.md#skill) is a folder that contains a `SKILL.md` file: YAML frontmatter plus a Markdown body. The format was originally developed by Anthropic and released as an open standard at [agentskills.io](https://agentskills.io/specification). Copilot, Claude Code and Kiro all implement it.

```text
release-notes/                    ← folder name = skill name
├── SKILL.md                      ← required: frontmatter + instructions
├── scripts/                      ← optional: code the agent runs
│   ├── release-notes.cs
│   └── release_notes.py
├── references/                   ← optional: extra docs, loaded on demand
└── assets/                       ← optional: templates, images, data
    └── release-notes-template.md
```

The standard frontmatter fields:

| Field | Required | Rules |
|---|---|---|
| `name` | yes | 1–64 characters; `a-z`, `0-9` and `-` only; no leading or trailing hyphen; no `--`; **must match the folder name** |
| `description` | yes | 1–1024 characters; says what the skill does **and** when to use it; include trigger keywords |
| `license` | no | A license name, or the name of a bundled license file |
| `compatibility` | no | 1–500 characters; environment needs (product, system packages, network) |
| `metadata` | no | A string→string map; use unique key names |
| `allowed-tools` | no | Pre-approved tools; **experimental**, and support varies by tool |

### Progressive disclosure

Skills stay cheap because the agent loads them in three levels:

```mermaid
flowchart LR
    A["1. Metadata<br/>name + description<br/>~100 tokens per skill<br/>loaded at startup"] -->|request matches<br/>or /skill-name| B["2. SKILL.md body<br/>under 5000 tokens<br/>under 500 lines"]
    B -->|instructions say so| C["3. Resources<br/>scripts/, references/, assets/<br/>loaded only when used"]
```

Two rules follow from this:

- **Files must be referenced from `SKILL.md`** to be used. VS Code's docs say plainly that unreferenced files are not loaded. Use relative Markdown links (link text in square brackets, then the relative path `scripts/dep-age.cs` in parentheses).
- **Keep references one level deep**, with paths relative to the skill root. Don't make `references/a.md` point at `references/b.md` that points at `c.md`.

### Where it lives

On Windows, `~` means your user profile folder (`%USERPROFILE%`). GitHub's docs spell this out for Copilot's `~/.copilot` folder; for Kiro it is inferred, because Kiro's docs only write `~/.kiro`.

| Scope | Windows | macOS / Linux |
|---|---|---|
| Copilot, project | `.github\skills\`, `.claude\skills\`, `.agents\skills\` | `.github/skills/`, `.claude/skills/`, `.agents/skills/` |
| Copilot, personal | `%USERPROFILE%\.copilot\skills\`, `%USERPROFILE%\.agents\skills\` | `~/.copilot/skills/`, `~/.agents/skills/` (VS Code also reads `~/.claude/skills/`) |
| Claude Code, project | `.claude\skills\` | `.claude/skills/` (cwd and every parent up to the repo root, plus nested `<subdir>/.claude/skills/`) |
| Claude Code, personal | the docs write `~/.claude/skills/` | `~/.claude/skills/` |
| Claude Code, enterprise | managed settings folder | e.g. `/etc/claude-code/.claude/skills/` on Linux |
| Kiro, workspace | `.kiro\skills\` | `.kiro/skills/` (IDE, CLI, Web, Mobile) |
| Kiro, global | `%USERPROFILE%\.kiro\skills\` (inferred) | `~/.kiro/skills/` (IDE and CLI only) |

> ⚠️ **Watch out:** Kiro only reads `.kiro/skills/`. Its docs don't list `.agents/skills` or `.claude/skills`, and there is an open feature request for `~/.claude/skills` support ([#11038](https://github.com/kirodotdev/Kiro/issues/11038)). Assume Kiro will not see a skill that lives anywhere else.

### Three tools side by side

Here is how the same standard plays out in each tool.

| | GitHub Copilot | Claude Code | Kiro |
|---|---|---|---|
| `name` | Required; must equal the folder; invalid names **fail to load silently** | Optional; defaults to the folder name | Required; must equal the folder |
| `description` | Required, ≤ 1024 characters | Recommended; `description` + `when_to_use` are truncated at 1,536 characters in the listing | Required, ≤ 1024 characters |
| Extra fields | `argument-hint`, `user-invocable`, `disable-model-invocation`, `context: fork` (needs `github.copilot.chat.skillTool.enabled`); CLI adds `allowed-tools` | `when_to_use`, `argument-hint`, `arguments`, `disable-model-invocation`, `user-invocable`, `allowed-tools`, `disallowed-tools`, `model`, `effort`, `context: fork`, `agent`, `background`, `hooks`, `paths`, `shell` | None beyond the spec (`license`, `compatibility`, `metadata`) |
| Automatic use | Yes, from `description` | Yes, from `description` | Yes, from `description` |
| By hand | `/skill-name`; `/skills` opens the menu | `/skill-name`; up to 6 skills stacked in one message | `/skill-name`; text after the command is passed as context |
| Argument placeholders | Not documented for Copilot | `$ARGUMENTS`, `$ARGUMENTS[N]`, `$N`, `${CLAUDE_SKILL_DIR}`, `${CLAUDE_PROJECT_DIR}` | `$ARGUMENTS` and `$` placeholders, **CLI only** |
| Slash-only (no auto-load) | `disable-model-invocation: true` | `disable-model-invocation: true` | Not possible ([#10985](https://github.com/kirodotdev/Kiro/issues/10985)) |
| Name clash | CLI: first match wins (order below); VS Code: not documented | Enterprise > personal > project; plugin skills are namespaced `/plugin:skill` | Workspace beats global |
| Org / team | CLI org and enterprise remote skills; plugins; VS Code extensions via `contributes.chatSkills` | Managed settings folder; plugins | Copy into `~/.kiro` via MDM; Web **Settings > Skills** |

#### GitHub Copilot details

- **VS Code:** type `/create-skill` to generate a skill, or `/skills` to browse. `context: fork` runs the skill in a [subagent](../appendices/b-glossary.md#subagent). Plugin skills get a `/plugin-name:skill` prefix automatically, so never put a prefix in `name`.
- **Copilot CLI** searches in this order, and the first match wins: `.github/skills` > `.agents/skills` > `.claude/skills` > parent `.github/skills` (monorepos) > `~/.copilot/skills` > `~/.agents/skills` > plugins > `COPILOT_SKILLS_DIRS` > `--add-dir` roots > built-in skills. Org and enterprise remote skills are added on top.
- **CLI management:** `/skills [list|info|add [--project]|remove|reload]` inside a session. GitHub's docs also describe a `copilot skill list|add|remove|enable|disable` command, but it doesn't appear in the `copilot --help` output of CLI 1.0.64, so check `copilot --help` on your version first.
- **`allowed-tools` in the CLI:** the listed tools are "automatically allowed when the skill is active".
- **Cloud agent and code review** read the same repo folders. Code review reads skills from the PR's **head** branch.

#### Claude Code details

- Project skills are found in the working directory and every parent up to the repo root. Nested `<subdir>/.claude/skills/` folders load when Claude touches files in that subfolder, and `--add-dir` folders count too.
- `allowed-tools` grants tools for the invoking turn only, and is **not** gated by workspace trust.
- Legacy `.claude/commands/*.md` files still work; a skill with the same name wins.
- Cloud sessions and routines do not read `~/.claude/skills/`, so commit anything they need.
- Don't name a skill folder `synced`.
- Uploading to claude.ai or the Skills API accepts only the six standard fields; Claude Code's extra fields make that upload **fail**.

#### Kiro details

- **IDE:** **Agent Steering & Skills** panel → **+** → **Import a skill**, from a GitHub URL (a subfolder or the `SKILL.md` itself, not the repo root) or a local folder.
- **CLI:** copy the folder into `.kiro/skills/`, then run `/context show` to see what's loaded.
- **Web:** **Settings > Skills** → **Add skill**, from a template or a zip upload (maximum 25 files, text only).
- **Custom agents** may need the skills listed as resources. Kiro's docs disagree on whether custom agents inherit skills (see chapter 03, "Known conflicts"), so the safe choice is:

```json
"resources": ["skill://.kiro/skills/*/SKILL.md", "skill://~/.kiro/skills/*/SKILL.md"]
```

### Using it in a single repo

The portability rule: **use only the spec fields, with `name` equal to the folder name.** Write to Copilot's stricter rules (required `name`, `description` ≤ 1024 characters) and the same folder loads everywhere.

Then put a copy where each tool looks. The starter repo does exactly this:

```text
examples/starter-repo/
├── .github/skills/{release-notes,dependency-age-check}/   ← Copilot
├── .claude/skills/{release-notes,dependency-age-check}/   ← Claude Code (Copilot reads this too)
├── .kiro/skills/{release-notes,dependency-age-check}/     ← Kiro
└── .ai-config.lock.json                                  ← SHA-256 of every synced file
```

> 💡 **Tip:** Copilot also reads `.claude/skills/`, so two copies (`.claude/skills` and `.kiro/skills`) are enough to reach all three tools. The course keeps `.github/skills` as well so each tool's folder is obvious. If you do keep both, remember the Copilot CLI picks `.github/skills` first when the names match.

### Using it in a VS Code workspace

In a multi-root workspace, VS Code discovers customizations inside each open folder. The course's [primer.code-workspace](../examples/workspace/primer.code-workspace) opens the starter repo, the shared skills and the sharing scripts together. For monorepos, the setting `chat.useCustomizationsInParentRepositories` (off by default) makes VS Code walk up from each folder to the git root and collect skills on the way. Chapter 11 covers the details, including Kiro's multi-root rules.

### Sharing it across repos

"One skill, three tools, many repos" needs one source of truth:

```mermaid
flowchart LR
    S["ai-config repo<br/>skills/release-notes/"] -->|sync-ai-config.cs<br/>--tools copilot,kiro,claude| G[".github/skills/"]
    S --> K[".kiro/skills/"]
    S --> C[".claude/skills/"]
    G --> Co[GitHub Copilot]
    C --> Cl[Claude Code]
    C -.also read by.-> Co
    K --> Ki[Kiro]
```

Your options, from simplest to most governed:

- **Personal folders:** `~/.copilot/skills`, `~/.claude/skills` and `~/.kiro/skills` for skills that follow *you*.
- **Symlinks:** Claude Code documents support for symlinked skill folders. Whether Kiro follows symlinks isn't documented, so test it before you rely on it.
- **A sync script:** [sync-ai-config.cs](../examples/sharing/sync-ai-config.cs) (or [sync_ai_config.py](../examples/sharing/sync_ai_config.py)) fans `skills/<name>/**` out to each tool's folder. Its lock file means local edits are reported as conflicts instead of being overwritten. The default is `--tools copilot,kiro`, so add `claude` explicitly:

```bash
dotnet run --file sync-ai-config.cs -- --source ../ai-config --target ../repo-a --tools copilot,kiro,claude --dry-run
```

- **Plugins and marketplaces** (Copilot and Claude Code), **Kiro Powers**, **Kiro Web Settings > Skills** and **Configuration Sync**: chapter 11 compares them all.

### Worked examples

#### Example 1: the `release-notes` skill

Folder: [examples/skills/release-notes/](../examples/skills/release-notes/SKILL.md). Frontmatter uses spec fields only, so it's portable:

```markdown
---
name: release-notes
description: Generate release notes or a changelog from git history by grouping Conventional Commits (feat, fix, perf, docs, breaking changes). Use when asked to draft release notes, write a changelog, summarise what changed since the last tag, or prepare a release.
license: MIT
compatibility: Requires git plus either the .NET 10 SDK or Python 3.10+. No network access needed.
metadata:
  author: ai-primer
  version: "1.0"
---
```

Look at the description: it says *what* ("group Conventional Commits") and *when* ("draft release notes, write a changelog, summarise what changed since the last tag"). Those phrases are what the agent matches against.

The body opens with the **"pick a runtime"** pattern. The skill ships the same script twice and tells the agent how to choose:

```markdown
## Step 1: Pick a runtime

Both scripts give identical output. Use the first one that works:

1. **C# (preferred):** if `dotnet --version` reports `10.` or higher, run
   [scripts/release-notes.cs](scripts/release-notes.cs).
2. **Python:** otherwise, if `python3 --version` (or `python --version` on Windows) reports 3.10 or higher, run
   [scripts/release_notes.py](scripts/release_notes.py).

If neither is available, stop and tell the user what to install.
```

This way the skill works on a .NET developer's laptop and on a Python-only CI runner. The Markdown links also satisfy the "files must be referenced" rule.

Step 2 tells the agent exactly how to run the script. Because one `SKILL.md` is copied into three folders, it uses a `<skill-dir>` placeholder instead of a fixed path, and `dotnet run --file` so the command still works when the repo root contains a project:

```bash
# C# (.NET 10 file-based app)
dotnet run --file <skill-dir>/scripts/release-notes.cs -- --from v1.3.0 --to HEAD

# Python
python3 <skill-dir>/scripts/release_notes.py --from v1.3.0 --to HEAD
```

The C# script, [release-notes.cs](../examples/skills/release-notes/scripts/release-notes.cs), follows the script rules you'll see below: flags instead of prompts, errors on stderr, distinct exit codes.

```csharp
for (var i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--help" or "-h":
            Console.WriteLine(Usage);
            return 0;
        case "--from" when i + 1 < args.Length:
            from = args[++i];
            break;
        case "--to" when i + 1 < args.Length:
            to = args[++i];
            break;
        case "--format" when i + 1 < args.Length && args[i + 1] is "markdown" or "json":
            format = args[++i];
            break;
        default:
            Console.Error.WriteLine($"error: unknown or incomplete argument '{args[i]}'");
            Console.Error.WriteLine(Usage);
            return 2;
    }
}
```

The Python twin, [release_notes.py](../examples/skills/release-notes/scripts/release_notes.py), does the same with `argparse`, which exits with code 2 on bad arguments for free:

```python
parser = argparse.ArgumentParser(prog="release-notes", description="Group Conventional Commits into release notes.")
parser.add_argument("--from", dest="from_ref", help="start of range, exclusive (default: latest tag reachable from --to)")
parser.add_argument("--to", dest="to_ref", default="HEAD", help="end of range, inclusive (default: HEAD)")
parser.add_argument("--format", choices=["markdown", "json"], default="markdown", help="output format")
args = parser.parse_args()  # argparse exits with code 2 on invalid arguments
```

Real output on a small repo with three commits since `v1.0.0`:

```text
# Release notes: v1.0.0..HEAD

_Generated from 3 commit(s) on 2026-09-26._

## ⚠️ Breaking changes

- rename /items to /todos (420cab5)

## ✨ Features

- **todos:** add due dates (1cbb113)

## 🐛 Bug fixes

- return 404 for unknown ids (a0c9332)
```

Step 3 of the skill then has the agent fill in [the template](../examples/skills/release-notes/assets/release-notes-template.md) with plain-English highlights and upgrade notes. The script does the deterministic grouping and the agent does the writing.

#### Example 2: the `dependency-age-check` skill

Folder: [examples/skills/dependency-age-check/](../examples/skills/dependency-age-check/SKILL.md). It scans `*.csproj`, `*.fsproj`, `Directory.Packages.props`, `#:package` lines in `.cs` files, `requirements*.txt` and `package.json`, asks the NuGet, PyPI and npm APIs for the latest versions, and grades each package: High (a major version behind), Medium (minor) or Low (patch).

```text
| Priority | Package | Ecosystem | Current | Latest | Behind | Found in |
| 🔴 High | Newtonsoft.Json | nuget | 12.0.3 | 13.0.4 | major | src/Api/Api.csproj, tools/hello.cs |
| 🟠 Medium | Serilog | nuget | 4.0.0 | 4.4.0 | minor | src/Api/Api.csproj |
```

This skill shows **progressive disclosure at level 3**. The upgrade guide lives in [references/upgrade-assessment.md](../examples/skills/dependency-age-check/references/upgrade-assessment.md), and `SKILL.md` only sends the agent there when it's needed:

```markdown
## Step 4: Assess the High items (major versions behind)

Major upgrades usually contain breaking changes. For each **High** item, follow
[references/upgrade-assessment.md](references/upgrade-assessment.md), which explains how to
grade the impact, show before/after code, and propose an implementation order.

Only load that file when there is at least one High finding.
```

A clean repo never pays for that guide. It also has a CI-friendly flag: `--fail-on high` makes the script exit with code `3` when High findings exist. The grading logic in [dep-age.cs](../examples/skills/dependency-age-check/scripts/dep-age.cs) is one line:

```csharp
var priority = behind switch { "major" => "high", "minor" => "medium", _ => "low" };
```

### Writing skill scripts as C# file-based apps

.NET 10 lets you run a single `.cs` file with no `.csproj`. That's ideal for skills. The essentials:

| Topic | What to do |
|---|---|
| Run it | `dotnet run app.cs`, `dotnet app.cs`, or `dotnet run --file app.cs`. Use `--file` when a `.csproj` sits in the current folder, or `dotnet run` runs the *project* instead |
| Pass arguments | After `--`: `dotnet run app.cs -- --from v1.3.0` |
| Shebang (macOS/Linux) | First line `#!/usr/bin/env -S dotnet --`, then `chmod +x app.cs` and run `./app.cs` |
| Line endings | LF only. A CRLF shebang makes `./app.cs` fail. The starter repo's `.gitattributes` forces LF |
| Packages | `#:package Name@1.2.3` at the top of the file; pin exact versions |
| First run | Compiles (a few seconds); later runs are cached. `dotnet publish app.cs` makes a native AOT executable if speed matters |
| stdin | In an agent's shell, stdin can look redirected with nothing piped, so `Console.In.ReadToEnd()` hangs. Run scripts with `</dev/null`, or read stdin only behind an explicit flag |

> ⚠️ **Watch out:** File-based apps default to `PublishAot=true`, and that turns off reflection-based `System.Text.Json` even under plain `dotnet run`. You get `Reflection-based serialization has been disabled for this application`. Use a source-generated context, as both course scripts do:

```csharp
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = true)]
[JsonSerializable(typeof(ReleaseNotes))]
partial class AppJson : JsonSerializerContext;

// ...then serialize through it:
Console.WriteLine(JsonSerializer.Serialize(result, AppJson.Default.ReleaseNotes));
```

The alternatives are `#:property PublishAot=false`, or parsing with `JsonDocument` / `JsonNode`, which don't need reflection.

**Script design rules** from agentskills.io, which both course scripts follow:

1. **No interactive prompts.** This is a hard requirement: agents can't answer them.
2. **`--help`** documents the interface.
3. **Helpful errors** go to **stderr**; results go to **stdout**.
4. **Structured output** (JSON or CSV) when the agent needs to process it further (`--format json`).
5. **Distinct, documented exit codes** (release-notes: 0/1/2; dep-age: 0/2/3).
6. **Idempotent**, with `--dry-run` for anything that changes state.
7. **Predictable output size**: harnesses truncate somewhere around 10–30K characters.

For Python, agentskills.io points to PEP 723 inline dependencies run with `uv run`, which plays the same role as `#:package` in C#. The course's Python scripts avoid the question by using the standard library only.

### When to use it (and when not to)

| A skill is right when… | Use something else when… |
|---|---|
| It's a procedure with steps ("draft release notes", "check dependency age") | It's a rule for nearly every request → instructions or [steering](03-kiro-steering.md) |
| It needs a script, template or reference doc | It must happen every time, guaranteed → a [hook](07-hooks.md) |
| It's needed now and then, not constantly | It needs different tools or permissions → a [custom agent](06-custom-agents.md) |
| You want the same capability in Copilot, Claude Code and Kiro | It needs live external data → an [MCP server](08-mcp-servers.md) |

Chapter 05 goes deep on the instructions-vs-skills choice.

### Security

Skills are text; they can't execute anything themselves. But if the agent is allowed to use the shell, it may run the commands and scripts a skill references, with **your** permissions. So:

- Read a third-party skill's `SKILL.md` and scripts before installing it, just as you would a package.
- Be careful with `allowed-tools`: in Claude Code it pre-approves tools and isn't gated by workspace trust.
- Keep hooks such as [guard.cs](../examples/starter-repo/scripts/hooks/guard.cs) in place as a safety net (chapter 07).

### Common pitfalls

- **`name` doesn't match the folder** (or contains capitals, `_`, `.`, `/` or `:`). In VS Code the skill silently fails to load.
- **A vague description.** "Helpers for releases" rarely matches. Name the tasks and trigger words users actually type.
- **Unreferenced files.** A script that `SKILL.md` never links to won't be loaded.
- **The skill is only in `.github/skills`.** Kiro reads only `.kiro/skills/`, and Claude Code reads `.claude/skills/`.
- **Tool-specific fields in a shared skill.** `when_to_use` or `context: fork` are fine in Claude Code but break a claude.ai upload and mean nothing to Kiro. Keep shared skills to the spec fields.
- **`dotnet run script.cs` in a folder with a `.csproj`.** It runs the project instead. Use `dotnet run --file`.
- **Scripts that wait for input.** Add `</dev/null` and never prompt.
- **A slow C# script in a tight loop.** The first run compiles. Warm it up, publish it, or offer the Python version.

## 🛠️ Try it yourself

1. **Use the skill in each tool.** In your copy of the starter repo (already a git repo with one commit from chapter 00), tag that first commit: `git tag v1.0.0`. Then add three commits (`git commit --allow-empty -m "..."` is fine for practice): `feat: add due dates`, `fix: return 404 for unknown ids` and `docs: update README`. Ask Copilot, Claude Code (if installed) and Kiro: *"Draft release notes since v1.0.0."* Expected: each one runs `release-notes.cs` (or the Python version) and produces sections such as "Features" and "Bug fixes".
2. **Invoke it by name.** Type `/release-notes` in each tool. In the Kiro CLI, run `/context show` first and see whether both skills are listed.
3. **Break it.** Change `name:` to `Release_Notes` in both `.github/skills/release-notes/SKILL.md` and `.claude/skills/release-notes/SKILL.md` (Copilot reads both folders). Start a new VS Code chat and type `/`. Expected: the skill has vanished from Copilot's list without any error. Put both back.
4. **Write your own portable skill.** Create `ai-config/skills/test-summary/SKILL.md` with only `name: test-summary` and a description such as *"Run the test suite and summarise failures. Use when asked to run tests or check whether the build is green."* The body should tell the agent to run `dotnet test` and list each failing test with its message.
5. **Sync it.** From `examples/sharing`, run `dotnet run --file sync-ai-config.cs -- --source <your ai-config> --target <your starter-repo copy> --tools copilot,kiro,claude --dry-run`. Expected: it lists the three `test-summary` folders it would create. Run it again without `--dry-run`, then ask each tool *"are the tests green?"*

## 🧠 Quiz

**1. A skill folder is called `release-notes` but its frontmatter says `name: releaseNotes`. What happens in VS Code?**

<details><summary>Show answer</summary>

It silently fails to load. `name` must equal the folder name and may only use lowercase letters, digits and hyphens.

</details>

**2. What are the three levels of progressive disclosure, and roughly how big is each?**

<details><summary>Show answer</summary>

(1) Metadata, name + description, about 100 tokens per skill, loaded at startup. (2) The `SKILL.md` body, under 5000 tokens and 500 lines, loaded on activation. (3) Resources in `scripts/`, `references/` and `assets/`, loaded only when the instructions call for them.

</details>

**3. You put a new skill in `.claude/skills/deploy-check/`. Which of Copilot, Claude Code and Kiro will find it?**

<details><summary>Show answer</summary>

Copilot and Claude Code. Kiro reads only `.kiro/skills/` (and `~/.kiro/skills/`), so copy or sync it there too.

</details>

**4. You want a `/db-reset` skill that must never run unless someone types the command. How do you do it in Copilot and Claude Code, and what about Kiro?**

<details><summary>Show answer</summary>

Add `disable-model-invocation: true` in Copilot and Claude Code. Kiro has no opt-out (issue #10985), so for Kiro use a `manual` steering file or a guarding hook instead.

</details>

**5. Your C# skill script serializes a record with `JsonSerializer.Serialize(obj)` and crashes under `dotnet run`. Why, and what's the fix?**

<details><summary>Show answer</summary>

File-based apps default to `PublishAot=true`, which disables reflection-based JSON. Use a source-generated `JsonSerializerContext` (or `#:property PublishAot=false`).

</details>

## ✅ What you've learned

- A skill is a folder with `SKILL.md` (plus optional `scripts/`, `references/`, `assets/`) following the agentskills.io open standard.
- Frontmatter needs `name` (= folder, lowercase and hyphens) and a what-and-when `description`, and progressive disclosure keeps unused skills down to about 100 tokens.
- Copilot reads `.github/`, `.claude/` and `.agents/skills`, Claude Code reads `.claude/skills`, Kiro reads only `.kiro/skills`, and each has its own extras and invocation rules.
- One portable skill reaches all three tools when you stick to spec fields and copy or sync it into each tool's folder.
- Good skill scripts are C# file-based apps (or Python) with flags, `--help`, stderr diagnostics, exit codes and AOT-safe JSON.

## 🔗 References

- [Agent Skills specification](https://agentskills.io/specification): the open standard, frontmatter fields, folder layout, progressive disclosure
- [Agent Skills: using scripts](https://agentskills.io/skill-creation/using-scripts): rules for scripts that agents run
- [VS Code: Agent skills](https://code.visualstudio.com/docs/copilot/customization/agent-skills): Copilot in VS Code, locations, extra fields, `/create-skill`
- [GitHub Docs: About agent skills](https://docs.github.com/en/copilot/concepts/agents/about-agent-skills): skills across Copilot surfaces
- [GitHub Docs: Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): CLI skill search order, `/skills`, `allowed-tools`
- [Claude Code: Skills](https://code.claude.com/docs/en/skills): Claude Code locations, extra fields, substitutions, precedence
- [Kiro: Skills](https://kiro.dev/docs/skills/): Kiro locations, activation, import, Web upload
- [Microsoft Learn: File-based apps](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps): running single-file C# programs, directives, shebangs

## 🌟 The takeaway

> Write a procedure once as a skill, and every agent you use, in every repo, can do it the same tested way, while paying for it only when it's needed.

---

[⬅️ Previous](03-kiro-steering.md) · [🏠 Contents](../README.md) · [Next ➡️](05-instructions-vs-skills.md)
