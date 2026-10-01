# Chapter 11: Where files live and how to share them

> **Level:** 🟡 Intermediate · **Time:** ~45 min · **Applies to:** GitHub Copilot (VS Code · CLI · GitHub.com) · Kiro (IDE · CLI · Web) · Claude Code
>
> **Prerequisites:** [Chapter 02](02-instruction-files.md), [Chapter 03](03-kiro-steering.md), [Chapter 04](04-agent-skills.md), [Chapter 06](06-custom-agents.md), [Chapter 07](07-hooks.md), [Chapter 08](08-mcp-servers.md)
>
> **Stage:** 🟠 Advanced ([stage guide](../stages/advanced/README.md))

You've now met every kind of customization file. This chapter puts them all on one map, then shows you how to get the same good setup into ten repos without copy-pasting it ten times.

## 🎯 What you will learn

- You will be able to find the repo, user and org location of every customization for Copilot, Claude Code and Kiro, on Windows and on macOS/Linux.
- You will be able to decide what to commit to a repo and what to keep personal.
- You will be able to use customizations in VS Code multi-root workspaces, Kiro multi-root workspaces and monorepos.
- You will be able to share customizations across repos, from user folders and symlinks up to a synced ai-config repo, plugins and org-level settings.
- You will be able to pick the right level for each rule so your layers don't fight each other.

## 💡 Why it's important

Before: you polish a great `reviewer` agent and a release-notes skill in one repo. A month later, three repos have three slightly different copies, one has a bug you fixed elsewhere, and a teammate's Kiro ignores the skill completely because it's sitting in `.claude/skills/`.

After: the skill lives in one shared repo, a script syncs it into `.github/skills`, `.kiro/skills` and `.claude/skills` everywhere, and it refuses to overwrite anything someone changed locally. Your personal preferences sit in your home folder, and org-wide security rules come from GitHub or MDM. Every file has exactly one home.

## 📖 Content

### What it is

Every customization lives at one of three **scopes**:

| Scope | Who gets it | Versioned? | Typical content |
|---|---|---|---|
| **Repo** (project, workspace) | Everyone who clones the repo, plus cloud agents | Yes, in git | Stack, structure, commands, specs, repo-specific agents and hooks |
| **User** (personal, global) | Only you, in every repo on your machine | No (unless you sync it) | Your preferences and personal skills |
| **Org / enterprise** | Everyone in the organization | Depends on the mechanism | Security rules, compliance, standard agents |

There's one 2026 twist on the Copilot side. VS Code has several **[agent harnesses](../appendices/b-glossary.md#agent-harness)**: the built-in **Local** harness reads user files from VS Code profile storage, while **Copilot** and **Claude** sessions on the Agent Host read `~/.copilot` and `~/.claude` instead. So "where does my user-level file go?" depends on the harness. The tables below split them out.

### Where it lives

#### Repo scope

| Feature | Copilot: VS Code (Local) | Copilot: CLI / Agent Host | Claude Code | Kiro |
|---|---|---|---|---|
| Always-on instructions | `.github/copilot-instructions.md`, `AGENTS.md`, `CLAUDE.md` (setting `chat.useClaudeMdFile`) | `.github/copilot-instructions.md`, `AGENTS.md`, `CLAUDE.md`, `.claude/CLAUDE.md`, `GEMINI.md` | `CLAUDE.md`, `.claude/CLAUDE.md` | `.kiro/steering/*.md` (`inclusion: always`), `AGENTS.md` |
| Targeted / on-demand instructions | `.github/instructions/**/*.instructions.md`, `.claude/rules/*.md` | `.github/instructions/**/*.instructions.md` | `.claude/rules/*.md` (`paths:`) | `.kiro/steering/*.md` (`fileMatch`, `auto`, `manual`) |
| [Skills](../appendices/b-glossary.md#skill) | `.github/skills/`, `.claude/skills/`, `.agents/skills/` | same three | `.claude/skills/`, plus nested `<subdir>/.claude/skills/` | `.kiro/skills/` **only** |
| [Custom agents](../appendices/b-glossary.md#custom-agent) | `.github/agents/`, `.claude/agents/` | `.github/agents/`, `.claude/agents/` (cwd → git root, deepest wins) | `.claude/agents/` (see note) | `.kiro/agents/*.json` or `*.md` |
| [Hooks](../appendices/b-glossary.md#hook) | `.github/hooks/*.json`; `.claude/settings.json` (needs `chat.useClaudeHooks`); `hooks:` in `.agent.md` | `.github/hooks/*.json`; `.github/copilot/settings.json`; `.claude/settings.json` | `.claude/settings.json` | `.kiro/hooks/*.json` |
| [MCP](../appendices/b-glossary.md#mcp) | `.vscode/mcp.json`, `.mcp.json` | `.mcp.json`, `.github/mcp.json` (not `.vscode/mcp.json`) | `.mcp.json` | `.kiro/settings/mcp.json` |
| Prompt files / commands | `.github/prompts/*.prompt.md` (deprecated for Agent Host) | `.claude/commands/*.md` | `.claude/commands/*.md` (legacy; skills win) | `manual` steering, run as `/name` |
| Specs | — | — | — | `.kiro/specs/<name>/` |

Note: Copilot reads `.claude/agents/`, but this course's research didn't cover Claude Code's own agent, hook and MCP rules, so the Claude Code column shows the file names Copilot treats as "Claude format". Check the Claude Code docs before relying on them there.

#### User scope

| Feature | Copilot: VS Code (Local) | Copilot: CLI / Agent Host | Claude Code | Kiro |
|---|---|---|---|---|
| Instructions | VS Code profile storage (create them in the **Agent Customizations** editor; the exact folder isn't documented) | `~/.copilot/copilot-instructions.md`, `~/.copilot/instructions/` | `~/.claude/CLAUDE.md`, `~/.claude/rules` | `~/.kiro/steering/*.md` (AGENTS.md there too) |
| Skills | `~/.copilot/skills/`, `~/.claude/skills/`, `~/.agents/skills/` | `~/.copilot/skills/`, `~/.agents/skills/` | `~/.claude/skills/` | `~/.kiro/skills/` |
| Custom agents | `~/.copilot/agents`, `~/.claude/agents` | `~/.copilot/agents/` | not covered here | `~/.kiro/agents/` |
| Hooks | `~/.copilot/hooks/*.json`, `~/.claude/settings.json` | `~/.copilot/hooks/*.json`, `~/.copilot/settings.json` | `~/.claude/settings.json` | `~/.kiro/hooks/` |
| MCP | Profile `mcp.json` (**MCP: Open User Configuration**) | `~/.copilot/mcp-config.json` | not covered here | `~/.kiro/settings/mcp.json` |
| Plugins / powers | Auto-discovers `~/.copilot/installed-plugins/` | `~/.copilot/installed-plugins/<marketplace>/<plugin>/` | plugins | `~/.kiro/powers/` |
| Move the home folder | — | `COPILOT_HOME` | — | `KIRO_HOME` |

#### Windows vs macOS / Linux

In every table in this course, `~` means your home folder.

| Path | Windows | macOS | Linux |
|---|---|---|---|
| `~` | `%USERPROFILE%` | `/Users/<you>` | `/home/<you>` |
| VS Code user settings folder | `%APPDATA%\Code\User\` | `$HOME/Library/Application Support/Code/User/` | `$HOME/.config/Code/User/` |
| Copilot home | `%USERPROFILE%\.copilot\` | `~/.copilot/` | `~/.copilot/` |
| Kiro home | `%USERPROFILE%\.kiro\` (inferred) | `~/.kiro/` | `~/.kiro/` |
| Claude home | `%USERPROFILE%\.claude\` (inferred) | `~/.claude/` | `~/.claude/` |
| Copilot policy hooks (admin) | `C:\ProgramData\GitHub\Copilot\policy.d\*.json` or registry `HKLM\Software\Policies\GitHub\Copilot` | `/etc/github-copilot/policy.d/*.json` | `/etc/github-copilot/policy.d/*.json` |

> ⚠️ **Watch out:** Kiro's docs only say `~/.kiro`, so the Windows path is inferred from `~`, not documented. The same goes for the Claude row, which this course's research didn't confirm for Windows. If a file doesn't load, run `/context show` in Kiro to see what's loaded, and check the tool's own settings UI.

#### Org / enterprise scope

| Tool | Mechanism |
|---|---|
| **Copilot** | Org instructions: org **Settings → Copilot → Custom instructions** (used by Copilot Chat on GitHub.com, code review and the cloud agent; VS Code needs `github.copilot.chat.organizationInstructions.enabled`). Org agents: `/agents/` in the org's `.github` or `.github-private` repo (VS Code needs `github.copilot.chat.organizationCustomAgents.enabled`). Enterprise agents: `/agents/` in the `.github-private` repo of the designated org. Org/enterprise **remote skills** (CLI). Policy hooks (table above). Plugins and marketplaces |
| **Claude Code** | Enterprise skills in the managed settings directory (for example `/etc/claude-code/.claude/skills/` on Linux); plugins |
| **Kiro** | "Team steering": push files into `~/.kiro/steering` with MDM or Group Policy (the same trick works for other `~/.kiro` folders). Powers. Configuration Sync is personal, not org-wide (see below) |

### Using it in a single repo

Here's what the starter repo commits. Everything in it is safe to share because nothing contains a secret:

```text
starter-repo/
├── AGENTS.md                       ← Copilot and Kiro both read this
├── .github/
│   ├── copilot-instructions.md     ← Copilot, always on
│   ├── instructions/               ← Copilot, targeted (applyTo / description)
│   ├── agents/                     ← Copilot custom agents
│   ├── hooks/guardrails.json       ← Copilot hooks
│   └── skills/                     ← skills (synced copy)
├── .kiro/
│   ├── steering/                   ← Kiro steering (always, fileMatch, auto, manual)
│   ├── agents/                     ← Kiro custom agents (JSON)
│   ├── hooks/guardrails.json       ← Kiro hooks
│   ├── settings/mcp.json           ← Kiro MCP servers
│   ├── skills/                     ← skills (synced copy)
│   └── specs/todo-due-dates/       ← Kiro spec
├── .claude/skills/                 ← skills (synced copy)
├── .vscode/mcp.json                ← VS Code MCP servers
├── .mcp.json                       ← portable MCP (Copilot CLI, Claude Code)
└── .ai-config.lock.json            ← written by the sync script
```

**Commit:** everything above. Cloud agents (Copilot cloud agent, Kiro Web) only see what's in the repo; Kiro Web and Mobile never read `~/.kiro`.

**Keep personal:**

- Anything in your home folder (`~/.copilot`, `~/.claude`, `~/.kiro`).
- The `.local` variants: `CLAUDE.local.md`, `.claude/settings.local.json`, `.github/copilot/settings.local.json`. Add them to `.gitignore` (a course recommendation).
- Kiro workspace permissions, which live outside the repo on purpose (`~/.kiro/workspace-roots/<hash>/permissions.yaml`), so a cloned repo can't inject permission rules.
- Tokens. Reference them instead: `${ENV_VAR}` in Kiro's `mcp.json`, `${input:id}` in `.vscode/mcp.json`.

```gitignore
# Personal AI config (course recommendation)
CLAUDE.local.md
.claude/settings.local.json
.github/copilot/settings.local.json
```

> ⚠️ **Watch out:** Kiro Configuration Sync uploads an `mcp.json` *with* its literal `env` values. Keep secrets in environment variables, not in the file. Also note that Kiro CLI 2.24 no longer loads project `.env` files automatically.

### Using it in a VS Code workspace

A multi-root workspace opens several folders in one window. The course ships [primer.code-workspace](../examples/workspace/primer.code-workspace):

```jsonc
{
  "folders": [
    { "name": "📦 TodoApi (starter repo)", "path": "../starter-repo" },
    { "name": "🧠 Shared skills", "path": "../skills" },
    { "name": "🔄 Sharing scripts", "path": "../sharing" }
  ],
  "settings": {
    "chat.useCustomizationsInParentRepositories": true,
    "chat.useNestedAgentsMdFiles": true,
    "files.eol": "\n"
  }
}
```

**Copilot in VS Code:**

- By default, VS Code only discovers customization files inside your open workspace folders. Discovery runs per folder, so each folder's `.github/` is picked up. The exact merge rules across roots aren't fully documented, so test with **Chat: Open Customizations**, which lists what's loaded.
- `chat.useCustomizationsInParentRepositories` (default **off**) walks up from each folder to the first `.git` and collects every customization in between. It only kicks in when the folder has no `.git` of its own, the parent does, and the parent is trusted.
- Put `chat.*` settings in the `.code-workspace` file's `settings`, as above. A folder's own `.vscode/settings.json` only applies resource-scoped settings, and whether the `chat.*` settings are resource-scoped isn't documented.

**Kiro IDE** (File → Add Folder to Workspace, or drag a folder in):

| Customization | Multi-root rule |
|---|---|
| Steering | Every root's `.kiro/steering` appears in one list, labelled by root. `always` files load regardless of root. `fileMatch` files load only when the agent works on a matching file **in the same root** |
| Hooks | File hooks fire only for files in the same root as the hook |
| MCP | All roots' servers start at launch; on a name clash the **last root wins**; every server's cwd is the **first** root. Prefix names, e.g. `todoapi-github` |
| New files | New steering files and hooks ask which root to use; new specs go to the root Kiro picks |
| Context | `#codebase` indexes all roots; a duplicate `#file` shows a picker |

**Kiro CLI** has no multi-root concept. It resolves `.kiro/` from the directory you start it in.

#### Monorepos

| Need | Copilot | Claude Code | Kiro |
|---|---|---|---|
| Per-package instructions | Nested `AGENTS.md` (nearest wins on GitHub; VS Code needs `chat.useNestedAgentsMdFiles`). The CLI reads instruction files from the repo root, the cwd, the folders between, and folders on the path of files being worked on | Not covered in this course's research; check the Claude Code docs | `AGENTS.md` in subdirectories (e.g. `services/api/AGENTS.md`); `fileMatch` steering with package globs |
| Per-package skills | CLI checks parent `.github/skills` (monorepo); VS Code uses the parent-repo setting | Project skills load from the cwd and every parent up to the repo root; nested `<subdir>/.claude/skills/` loads when Claude touches files there | Not documented; keep skills in the root `.kiro/skills/` |
| Per-package agents | CLI walks cwd → git root; deepest wins | — | Project > global by name |

### Sharing it across repos

Here are your options, from the simplest to the most governed:

```mermaid
flowchart LR
    A[User folders<br/>just me] --> B[Symlinks<br/>me, one machine]
    B --> C[Shared ai-config repo<br/>+ sync script]
    C --> D[Plugins / Powers<br/>installable bundles]
    D --> E[Org / enterprise<br/>GitHub, MDM]
```

| Method | Who gets it | In git? | Cloud agents see it? | Copilot | Claude Code | Kiro |
|---|---|---|---|---|---|---|
| User folders | You | No | No | Yes | Yes | Yes |
| Symlinks | You (and whoever clones, if the link target is inside the repo) | Link only | Only if the target is in the repo | Not documented | Documented | Unverified |
| Sync script | Every synced repo | Yes, real files | Yes | Yes | Yes | Yes |
| Git submodule / subtree | Every repo that includes it | Yes | Subtree yes; submodule depends on the clone | Needs extra wiring (below) | Needs extra wiring | Needs extra wiring |
| CLI env vars / `--add-dir` | You (or your CI job) | No | No | Yes (CLI) | `--add-dir` | `KIRO_HOME` only |
| Plugins / Powers | Anyone who installs | Marketplace repo | Varies | Plugins | Plugins | Powers |
| Org / enterprise | Whole org | Varies | Yes (GitHub) | Yes | Managed settings dir | MDM copy |

**1. User folders.** The quickest win: put a personal skill in `~/.copilot/skills/`, `~/.claude/skills/` and `~/.kiro/skills/` and it works in every repo on your machine. It isn't shared or versioned, and cloud sessions ignore it (Kiro Web never reads `~/.kiro`; Claude Code cloud sessions don't read `~/.claude/skills/`).

**2. Symlinks.** Keep one real folder and link it into each tool's folder (see Worked example 2). Claude Code documents symlinked skill folders. Kiro's symlink behaviour is **unverified**, and Copilot's docs don't mention it, so test before you depend on it. Git stores symlinks as links, and not every Windows clone recreates them, so check on a teammate's machine too.

**3. A shared ai-config repo plus a sync script.** The most portable option: real files, committed in each repo, so every tool and every cloud agent sees them. See Worked example 1.

**4. Git submodule or subtree.** These put the shared repo's files in a *subfolder*, like `ai-config/`. The tools only look in fixed folders (`.github/skills`, `.kiro/skills`, …), so you still need symlinks, a sync step or CLI flags on top. A submodule also has to be initialised after cloning, or the folder is empty. In practice, the sync script replaces this.

**5. CLI environment variables and flags.** Handy for your own machine and CI jobs:

```bash
# macOS / Linux (Copilot CLI)
export COPILOT_CUSTOM_INSTRUCTIONS_DIRS="$HOME/src/ai-config"   # comma-separated; reads AGENTS.md + *.instructions.md
export COPILOT_SKILLS_DIRS="$HOME/src/ai-config/skills"         # extra skill directories
copilot --add-dir "$HOME/src/ai-config"                        # loads its .github/skills and .github/agents as trusted
```

```powershell
# Windows PowerShell (Copilot CLI)
$env:COPILOT_CUSTOM_INSTRUCTIONS_DIRS = "$HOME\src\ai-config"
$env:COPILOT_SKILLS_DIRS = "$HOME\src\ai-config\skills"
```

Check `copilot help environment` for the exact value format of `COPILOT_SKILLS_DIRS`. Kiro has no additive equivalent; `KIRO_HOME` *moves* the whole `~/.kiro` folder rather than adding to it.

**6. Plugins and Powers.** Installable bundles:

- **VS Code agent plugins:** enable `chat.plugins.enabled`. The default marketplaces are `github/copilot-plugins` and `github/awesome-copilot`; add your own with `chat.plugins.marketplaces: ["owner/repo"]`, or a local folder with `chat.pluginLocations`. A repo can recommend plugins in `.github/copilot/settings.json` or `.claude/settings.json` with `extraKnownMarketplaces` and `enabledPlugins`.
- **Copilot CLI:** `/plugin install`, or `copilot plugin install <source>`. GitHub's docs also describe `gh skill` for installing skills from repos.
- **Claude Code:** plugins (`.claude-plugin/plugin.json`); plugin skills are namespaced as `/plugin:skill`.
- **Kiro Powers:** bundle MCP, skills and steering, and activate on keywords. The new format is the Agent Plugins spec (`plugin.json`), the same spec VS Code's Agent Plugins 1.0 format uses. Whether one plugin folder installs cleanly in both tools isn't documented, so test it.

**7. Org and enterprise.** Use the org scope table above for rules everyone must follow. On GitHub, org instructions and org agents apply without touching any repo. For Kiro, MDM pushes files into `~/.kiro/steering`.

**8. Kiro Configuration Sync (personal).** Kiro Web → **Settings > Sync** uploads one top-level folder of `~/.kiro` at a time (`steering/`, `agents/`, `hooks/`, `skills/`, `powers/` or `settings/`). It only goes local → cloud, and replaces rather than merges. Turn on **Apply your cloud configuration to local sessions** and new local IDE and CLI sessions load that cloud config without writing files. On the Copilot side, VS Code **Settings Sync** can roam "Prompts and Instructions" and "MCP Servers" for the Local harness, but `~/.copilot/instructions` and `~/.claude/rules` don't roam.

### Worked examples

#### Example 1: syncing a shared ai-config repo

The course ships [sync-ai-config.cs](../examples/sharing/sync-ai-config.cs) (C#) and [sync_ai_config.py](../examples/sharing/sync_ai_config.py) (Python, identical behaviour). Your shared repo looks like this:

```text
ai-config/                      copied into each target repo as
├── AGENTS.md                   → AGENTS.md
├── .github/**                  → .github/**
├── .kiro/**                    → .kiro/**
└── skills/<name>/**            → .github/skills/<name>/**  (--tools copilot)
                                  .kiro/skills/<name>/**    (--tools kiro)
                                  .claude/skills/<name>/**  (--tools claude)
```

That fan-out solves the "one skill, three tools" problem from [Chapter 04](04-agent-skills.md): Kiro only reads `.kiro/skills/`, so the script writes a real copy there too.

The safety trick is the lock file. The core decision, per file:

```csharp
var currentHash = Hash(dest);
var managed = previous.TryGetValue(rel, out var lockedHash);

if (currentHash == newHash) { next[rel] = newHash; Report("unchanged", rel); }
else if (managed && currentHash == lockedHash) { Copy(sourceFile, dest); next[rel] = newHash; Report("updated", rel); }
else
{
    if (managed) next[rel] = lockedHash!; // keep tracking it so the conflict is reported again next time
    Report("conflict", rel, managed ? "changed locally" : "not created by sync");
}
```

In words: a file is only overwritten if it still matches the SHA-256 hash recorded in `.ai-config.lock.json` at the last sync. If someone edited it locally, or the sync never created it, it's reported as a conflict and left alone. The starter repo's [.ai-config.lock.json](../examples/starter-repo/.ai-config.lock.json) is exactly such a lock file.

Run it (C# first, then Python). Always start with `--dry-run`:

```bash
cd examples/sharing
dotnet run --file sync-ai-config.cs -- --source ../ai-config --target ../repo-a --target ../repo-b --tools copilot,kiro,claude --dry-run
python3 sync_ai_config.py --source ../ai-config --target ../repo-a --tools copilot,kiro,claude --dry-run
```

This is real output from a test run with one skill and an `AGENTS.md` (temp paths shortened). First sync:

```text
Syncing …/repo-a
  added     .claude/skills/release-notes/SKILL.md
  added     .claude/skills/release-notes/assets/release-notes-template.md
  …
  added     .kiro/skills/release-notes/scripts/release_notes.py
  added     AGENTS.md
  summary: 13 added, 0 updated, 0 unchanged, 0 removed, 0 conflict(s)
```

Then someone edits `AGENTS.md` in `repo-a`, and you update the skill in `ai-config`:

```text
Syncing …/repo-a
  updated   .claude/skills/release-notes/SKILL.md
  updated   .github/skills/release-notes/SKILL.md
  updated   .kiro/skills/release-notes/SKILL.md
  conflict  AGENTS.md  (changed locally)
  summary: 0 added, 3 updated, 9 unchanged, 0 removed, 1 conflict(s)
```

The exit code is `1` when there are conflicts (`0` = success, `2` = bad arguments), so a CI job or scheduled run ([Chapter 12](12-automations.md)) can flag it. Resolve a conflict by moving the local change into `ai-config`, or by reverting the local edit.

> 💡 **Tip:** Run the sync on a branch and open a merge request, like any other change. The diff shows reviewers exactly what the shared config changed.

#### Example 2: one skill folder, symlinked into three tools

If you'd rather not copy, keep the real folder in one place and link it. From the repo root on macOS/Linux:

```bash
mkdir -p .github/skills .claude/skills .kiro/skills
ln -s ../../shared-skills/release-notes .github/skills/release-notes
ln -s ../../shared-skills/release-notes .claude/skills/release-notes
ln -s ../../shared-skills/release-notes .kiro/skills/release-notes
```

On Windows (Command Prompt, from the repo root):

```bat
mklink /D .github\skills\release-notes ..\..\shared-skills\release-notes
mklink /D .claude\skills\release-notes ..\..\shared-skills\release-notes
mklink /D .kiro\skills\release-notes ..\..\shared-skills\release-notes
```

The relative link target is resolved from the folder the link sits in, hence `../../`. Then check each tool actually sees it: type `/skills` in Copilot, `/release-notes` in Claude Code, and `/context show` in Kiro. Because Kiro's symlink support is unverified, the sync script is the safer default.

#### Example 3: one personal rule, three tools

Say you have a personal "evergreening" rule: whenever you touch dependencies, list outdated versions and rate them High/Medium/Low. It belongs at **user** scope, since it's about how *you* work:

| Tool | Put it in | Frontmatter |
|---|---|---|
| Kiro | `~/.kiro/steering/evergreening.md` | `inclusion: always`, or `auto` with `name` + `description` |
| Copilot CLI / Agent Host | `~/.copilot/instructions/evergreening.instructions.md` | `applyTo: '**'` for always, or `description` only for on-demand |
| Copilot VS Code (Local) | Created in the Agent Customizations editor (profile storage) | same as above |
| Claude Code | `~/.claude/rules/evergreening.md` or `~/.claude/CLAUDE.md` | `paths:` for rules files |

```markdown
---
inclusion: auto
name: evergreening
description: Dependency upgrade rules. Use when adding, updating or reviewing package versions.
---
List every package that is not on its latest version as a table, and rate it High (major behind), Medium (minor) or Low (patch).
```

> ⚠️ **Watch out:** Check front matter keys carefully. A typo like `descroption:` is harmless with `inclusion: always`, but it silently breaks `auto`, because `auto` needs both `name` and `description`.

Even better: turn it into a skill (the course's [dependency-age-check](../examples/skills/dependency-age-check/SKILL.md) does this with a script) and put it in all three personal skill folders.

### When to use it (and when not to)

| Put it at… | When it's… | Example | Not for… |
|---|---|---|---|
| **Org / enterprise** | A non-negotiable for everyone | "Never commit secrets"; a policy `preToolUse` hook running a guard | Anything a team might reasonably disagree with |
| **Shared ai-config repo** | A team convention used in many repos | The release-notes skill, the reviewer agent, C# style rules | Project-specific facts |
| **Repo** | True for this project only | `AGENTS.md` commands, `tech.md`, specs, MCP servers the project needs | Your personal taste |
| **User** | About how *you* like to work | Your evergreening rule, your explanation style | Anything a teammate or cloud agent needs to get the same result |

The golden rule: **one rule, one home.** If the same rule lives at two levels, sooner or later the copies drift and the agent sees both. How the tools combine layers:

| Tool | How layers combine |
|---|---|
| Copilot (VS Code) | Additive. The docs say not to depend on any file order or precedence |
| Copilot (GitHub.com) | All sets are provided; personal > repo > org when they conflict |
| Copilot CLI | Combined, identical duplicates removed, no general precedence order. Skills: first found wins (`.github/skills` > `.agents/skills` > `.claude/skills` > … > `~/.copilot/skills` > …) |
| Claude Code | Skills: enterprise > personal > project |
| Kiro | Steering, skills and hooks from all scopes are merged. Steering conflicts: workspace wins. Skills and agents with the same name: workspace wins (agents show a warning). MCP: agent > workspace > global. Permissions: deny wins |

### Common pitfalls

- **Skill in the wrong folder for Kiro.** Kiro reads only `.kiro/skills/`, not `.claude/skills/` or `.agents/skills/`. Sync or link a copy there.
- **Expecting cloud agents to see your home folder.** They only see the repo. Kiro Web never reads `~/.kiro`.
- **Harness confusion in VS Code.** A user-level instruction made for the Local harness (profile storage) isn't read by a Copilot session on the Agent Host (`~/.copilot`), and vice versa.
- **`fileMatch` across roots.** In a Kiro multi-root workspace, a `fileMatch` steering file only applies to files in its own root.
- **MCP name clashes in multi-root.** The last root wins, silently. Prefix server names.
- **Assuming symlinks work everywhere.** Only Claude Code documents them. Test in each tool.
- **Duplicating org rules in repos.** When the org rule changes, the repo copies don't.
- **Secrets in synced files.** Configuration Sync uploads `mcp.json` `env` values literally; the sync script copies whatever is in `ai-config`. Use environment variable references.

## 🛠️ Try it yourself

1. **Map your machine.** For each tool you use, list which user-level folders already exist (`~/.copilot`, `~/.claude`, `~/.kiro`). *Expected:* a short list, and probably a surprise or two.
2. **Open the multi-root workspace.** In VS Code, **File > Open Workspace from File…** → `examples/workspace/primer.code-workspace`. Open **Chat: Open Customizations** and find the starter repo's agents and skills. *Expected:* they appear, labelled with their folder.
3. **Sync into a scratch repo.** Create `/tmp/ai-config/skills/` (or `%TEMP%\ai-config\skills\`), copy `examples/skills/release-notes` into it, create an empty target folder, and run the sync script with `--dry-run`, then without it. *Expected:* 12 files added across `.github/skills`, `.kiro/skills` and `.claude/skills`, plus a new `.ai-config.lock.json`.
4. **Trigger a conflict.** Edit one synced `SKILL.md` in the target and run the sync again. *Expected:* `conflict … (changed locally)` and exit code `1`.
5. **Place a rule.** Pick one rule from your team and decide its level using the table in "When to use it". Write it once, in that place only.

## 🧠 Quiz

**1. You want a skill to work in Copilot, Claude Code *and* Kiro from one repo. Where must a copy definitely exist?**

<details><summary>Show answer</summary>

In `.kiro/skills/<name>/`, because Kiro reads only that folder. `.claude/skills/<name>/` then covers Claude Code, and Copilot reads `.claude/skills/` too (or use `.github/skills/`). The sync script's `--tools copilot,kiro,claude` does exactly this.

</details>

**2. What's the Windows equivalent of `~/.copilot/hooks/`, and why does the course flag `%USERPROFILE%\.kiro` differently?**

<details><summary>Show answer</summary>

`%USERPROFILE%\.copilot\hooks\`, which is documented. Kiro's docs only say `~/.kiro`, so the Windows path is inferred, not documented.

</details>

**3. In a Kiro IDE multi-root workspace, two roots both define an MCP server called `github`. Which one runs?**

<details><summary>Show answer</summary>

The one from the **last** root. Prefix server names (e.g. `todoapi-github`) to avoid silent clashes.

</details>

**4. Your company wants every developer's Copilot to follow "never commit secrets" without editing 200 repos. Which mechanism fits?**

<details><summary>Show answer</summary>

Org-level custom instructions on GitHub (org **Settings → Copilot → Custom instructions**), optionally backed by a policy hook for enforcement. For Kiro, push a steering file into `~/.kiro/steering` via MDM.

</details>

**5. The sync script reports `conflict AGENTS.md (changed locally)`. What happened, and what did it do to the file?**

<details><summary>Show answer</summary>

Someone edited `AGENTS.md` in the target repo since the last sync, so its hash no longer matches the lock file. The script left the file untouched and exited with code `1`.

</details>

## ✅ What you've learned

- Every customization has a repo, user and (sometimes) org home, and the Copilot user location depends on the harness.
- Commit project facts and shared config; keep `.local` files, home folders, permissions and tokens personal.
- VS Code discovers customizations per workspace folder (plus parent repos if you opt in); Kiro IDE loads every root's `.kiro/` with same-root rules for `fileMatch` and file hooks; Kiro CLI has no multi-root.
- Sharing runs from user folders and symlinks, through a synced ai-config repo, to plugins, Powers and org-level settings.
- One rule, one home: pick the level deliberately and know how each tool merges the layers.

## 🔗 References

- [VS Code: Customization overview](https://code.visualstudio.com/docs/copilot/customization/overview): harnesses, discovery, parent-repository setting
- [VS Code: Custom instructions](https://code.visualstudio.com/docs/copilot/customization/custom-instructions): instruction file locations, user-level locations, Settings Sync
- [VS Code: Agent skills](https://code.visualstudio.com/docs/copilot/customization/agent-skills): skill folders for project and user scope
- [VS Code: Agent plugins](https://code.visualstudio.com/docs/copilot/customization/agent-plugins): plugins, marketplaces and plugin formats
- [VS Code: Multi-root workspaces](https://code.visualstudio.com/docs/editing/workspaces/multi-root-workspaces): `.code-workspace` file format
- [VS Code: Settings](https://code.visualstudio.com/docs/configure/settings): user settings folders per OS
- [GitHub Docs: Customization cheat sheet](https://docs.github.com/en/copilot/reference/customization-cheat-sheet): which customization works where
- [GitHub Docs: Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): CLI locations, `COPILOT_SKILLS_DIRS`, `--add-dir`, plugins
- [GitHub Docs: Add organization instructions](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/add-custom-instructions/add-organization-instructions): org-level instructions
- [GitHub Docs: Create custom agents](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/customize-cloud-agent/create-custom-agents): org and enterprise agents
- [GitHub Docs: Hooks configuration](https://docs.github.com/en/copilot/reference/hooks-configuration): policy, user and repo hook locations
- [Claude Code: Skills](https://code.claude.com/docs/en/skills): skill locations, nesting, symlinks, precedence
- [Kiro: Configuration](https://kiro.dev/docs/configuration/): global vs project paths and conflict resolution
- [Kiro: Steering](https://kiro.dev/docs/steering/): global/workspace steering, team steering via MDM, AGENTS.md
- [Kiro: Multi-root workspaces](https://kiro.dev/docs/ide/editor/multi-root-workspaces/): per-root rules for steering, hooks and MCP
- [Kiro: Configuration Sync](https://kiro.dev/docs/web/cloud-configuration/): uploading `~/.kiro` folders to Kiro Web
- [Kiro: Powers](https://kiro.dev/docs/powers/): bundling MCP, skills and steering
- [Agent Skills specification](https://agentskills.io/specification): the portable SKILL.md format
- [Agent Plugins](https://agent-plugins.org): the plugin spec used by Kiro Powers and VS Code plugins
- [AGENTS.md](https://agents.md): the cross-tool instructions file

## 🌟 The takeaway

> When every rule has exactly one home and one way to travel, your best setup stops living in one repo and starts working for you everywhere.

---

[⬅️ Previous](10-spec-driven-development.md) · [🏠 Contents](../README.md) · [Next ➡️](12-automations.md)
