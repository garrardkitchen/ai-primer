# Appendix A: Cheat sheet

A one-pager to keep next to your monitor. It covers which feature to reach for, where each file lives, the commands you'll type most, and the frontmatter and JSON shapes to copy. Every item links back to the chapter that explains it. In the paths, `~` means your home folder (`%USERPROFILE%` on Windows; for Kiro the Windows path is inferred, because the docs only say `~/.kiro`).

## Which feature do I need?

| You need… | Copilot | Kiro | Claude Code | Chapter |
|---|---|---|---|---|
| Rules for almost every request | `.github/copilot-instructions.md`, `AGENTS.md` | `inclusion: always` steering, `AGENTS.md` | `CLAUDE.md` | [02](../chapters/02-instruction-files.md), [03](../chapters/03-kiro-steering.md) |
| Rules for some files only | `*.instructions.md` with `applyTo` | `inclusion: fileMatch` + `fileMatchPattern` | `.claude/rules/*.md` with `paths:` | [02](../chapters/02-instruction-files.md), [03](../chapters/03-kiro-steering.md) |
| Text guidance loaded only when relevant | `*.instructions.md` with `description` only | `inclusion: auto` + `name` + `description` | — | [05](../chapters/05-instructions-vs-skills.md) |
| A multi-step procedure, scripts or templates | Skill (`SKILL.md`) | Skill (`SKILL.md`) | Skill (`SKILL.md`) | [04](../chapters/04-agent-skills.md) |
| Something that must happen **every** time | Hook | Hook | — | [07](../chapters/07-hooks.md) |
| Different tools, permissions or persona | Custom agent (`.agent.md`) | Custom agent (JSON or Markdown) | — | [06](../chapters/06-custom-agents.md) |
| External data or APIs | MCP server | MCP server (or a Power) | — | [08](../chapters/08-mcp-servers.md) |
| Another team's agent to do work (agent ↔ agent) | A2A client in a skill script (no built-in A2A found) | A2A client in a skill script (no built-in A2A found) | — | [09](../chapters/09-agent-protocols.md) |
| Your agent inside another editor (Zed, JetBrains) | `copilot --acp` (public preview) | `kiro-cli acp` | — | [09](../chapters/09-agent-protocols.md) |
| A structured feature process | Planner agent + plan mode | Spec (`.kiro/specs/`) | — | [10](../chapters/10-spec-driven-development.md) |
| "Keep going until it's done" | `/goal` (= `/autopilot`) | `/goal --max N` | — | [15](../chapters/15-goals.md) |
| Generate → check → fix | Reviewer handoffs, `agentStop` hook | Reviewer sub-agent, `Stop` hook | — | [13](../chapters/13-loops.md) |
| Several agents in a pipeline | Orchestrator with `agents:`, `/fleet` | Orchestrator with `subagent` tool | — | [14](../chapters/14-agent-graphs.md) |
| Work that runs on a schedule | `copilot -p` + scheduler, `/every` | `kiro-cli chat --no-interactive` + scheduler, Web Automations | — | [12](../chapters/12-automations.md) |
| Answers grounded in your docs (RAG) | Search tools + semantic `#codebase`, MCP (e.g. Microsoft Learn) | `knowledgeBase` resource, `/knowledge`, MCP | — | [16](../chapters/16-agentic-design-patterns.md) |

A dash means the course doesn't cover that tool for this feature.

## Agentic patterns at a glance

| Pattern | Also known as | Use when | Chapter section |
|---|---|---|---|
| RAG | Retrieval-augmented generation, grounding | The agent needs private or changing knowledge | [RAG](../chapters/16-agentic-design-patterns.md#2-rag-retrieval-augmented-generation) |
| Prompt chaining | Sequential, pipeline | Fixed steps in order | [Prompt chaining](../chapters/16-agentic-design-patterns.md#3-prompt-chaining-sequential) |
| Routing | Handoff, triage | Distinct kinds of request | [Routing](../chapters/16-agentic-design-patterns.md#4-routing-handoff) |
| Planning | Plan-then-execute | Big or risky changes | [Planning](../chapters/16-agentic-design-patterns.md#5-planning-plan-then-execute) |
| Reflection | Self-critique | A cheap quality boost | [Reflection](../chapters/16-agentic-design-patterns.md#6-reflection-self-critique) |
| Fan-out / fan-in | Parallelization, concurrent | Independent chunks; voting for confidence | [Parallelization](../chapters/16-agentic-design-patterns.md#7-parallelization-fan-out--fan-in-and-voting) |
| Orchestrator-workers | Supervisor, magentic | Subtasks unknown up front | [Orchestrator-workers](../chapters/16-agentic-design-patterns.md#8-orchestrator-workers-supervisor-magentic) |
| Evaluator-optimizer | Maker-checker, critic loop | Clear criteria; iterate until they pass (with a cap) | [Evaluator-optimizer](../chapters/16-agentic-design-patterns.md#9-evaluator-optimizer-maker-checker) |
| Group chat | Debate, roundtable | Several read-only perspectives | [Group chat](../chapters/16-agentic-design-patterns.md#10-group-chat-debate) |
| Autonomous agent | Goal loop, autopilot | Open-ended but verifiable outcome | [Autonomous agent](../chapters/16-agentic-design-patterns.md#11-autonomous-agent-goal-loop) |
| Human-in-the-loop | HITL, approval gates | Anything irreversible or ambiguous | [Human-in-the-loop](../chapters/16-agentic-design-patterns.md#12-human-in-the-loop) |
| Guardrails | Hooks, policies | Rules that must never be broken | [Guardrails](../chapters/16-agentic-design-patterns.md#13-guardrails) |
| ReAct | Think→act→observe, tool use | Default coding-agent loop | [F2](../chapters/F2-how-an-agent-differs-from-chat.md), [Tool use](../chapters/16-agentic-design-patterns.md#1-augmented-llm-and-tool-use) |
| Planner–critic | Plan then review | Risky changes needing a second pass | [Planning](../chapters/16-agentic-design-patterns.md#5-planning-plan-then-execute) + [Evaluator-optimizer](../chapters/16-agentic-design-patterns.md#9-evaluator-optimizer-maker-checker) |
| Evals / HITL / injection | Goldens, approval gates, untrusted content | Trust before autonomy | [F4](../chapters/F4-evals-safety-and-trust.md) |

## Where files live

| Feature | Copilot: repo | Copilot: user | Kiro: repo | Kiro: user | Claude Code |
|---|---|---|---|---|---|
| Always-on rules | `.github/copilot-instructions.md`, `AGENTS.md` | `~/.copilot/copilot-instructions.md` (Agent Host, CLI) | `.kiro/steering/*.md`, `AGENTS.md` | `~/.kiro/steering/` | `CLAUDE.md`, `.claude/CLAUDE.md`, `~/.claude/CLAUDE.md` |
| Targeted rules | `.github/instructions/**/*.instructions.md` | `~/.copilot/instructions/` | `.kiro/steering/*.md` (fileMatch/auto/manual) | `~/.kiro/steering/` | `.claude/rules/*.md`, `~/.claude/rules` |
| Skills | `.github/skills/`, `.claude/skills/`, `.agents/skills/` | `~/.copilot/skills/`, `~/.agents/skills/` (VS Code also `~/.claude/skills/`) | `.kiro/skills/` only | `~/.kiro/skills/` | `.claude/skills/`, `~/.claude/skills/` |
| Custom agents | `.github/agents/*.agent.md`, `.claude/agents/` | `~/.copilot/agents/` (VS Code also `~/.claude/agents`) | `.kiro/agents/*.json` or `*.md` | `~/.kiro/agents/` | — |
| Hooks | `.github/hooks/*.json` | `~/.copilot/hooks/*.json` | `.kiro/hooks/*.json` | `~/.kiro/hooks/` | — |
| MCP | `.vscode/mcp.json` (VS Code), `.mcp.json`, `.github/mcp.json` (CLI) | `~/.copilot/mcp-config.json`, VS Code profile `mcp.json` | `.kiro/settings/mcp.json` | `~/.kiro/settings/mcp.json` | — |
| Prompt files / commands | `.github/prompts/*.prompt.md` (Local harness only; deprecated for Agent Host) | VS Code profile | `inclusion: manual` steering → `/name` | `~/.kiro/steering/` | `.claude/commands/*.md` (legacy) |
| Specs | — | — | `.kiro/specs/<name>/` | — | — |

The Copilot "user" paths are for the CLI and VS Code's Agent Host. VS Code's Local harness keeps user-level instructions and prompt files in profile storage instead; create them through the Agent Customizations editor, because the exact folder isn't documented. VS Code user settings live in `%APPDATA%\Code\User\` (Windows), `$HOME/Library/Application Support/Code/User/` (macOS) and `$HOME/.config/Code/User/` (Linux). Details: [Chapter 11](../chapters/11-where-files-live-and-sharing.md).

## Key commands

| Task | Kiro CLI | Kiro IDE | Copilot CLI | VS Code (Copilot) |
|---|---|---|---|---|
| What's loaded? | `/context show` | Agent Steering & Skills panel | `/instructions`, `/skills list` | Agent Customizations editor (`Chat: Open Customizations`) |
| Hooks | `/hooks` | Agent Hooks panel | (JSON files) | `/hooks`, `/create-hook` |
| MCP | `/mcp`, `kiro-cli mcp add\|list\|status` | **Kiro: Open workspace MCP config (JSON)** | `/mcp`, `copilot mcp add` | `MCP: List Servers`, `MCP: Add Server` |
| Agents | `--agent X`, `/agent swap`, `kiro-cli agent create\|validate\|migrate` | Agent picker in the chat input | `--agent X`, `/agent` | Agent picker; plugins via `@agentPlugins` in the Extensions view |
| Plan first | `/plan` or `Shift+Tab` | Plan agent | `--plan`, `Shift+Tab` | Planner custom agent |
| Specs | `/spec new\|run\|view <name>` (V3), `/spec analyze_requirements` | Specs panel, `#spec:<name>` | — | — |
| Goal loop | `/goal --max 10 …`, `/goal clear`, `Ctrl+S` to steer | — | `/goal …` (= `/autopilot`), `--max-ai-credits N` | — |
| Sub-agents | Ask in the prompt ("use the reviewer agent to…"); `Ctrl+G` opens the monitor | Ask in the prompt | `/fleet` (parallel), `task` tool | `runSubagent` tool (enable it in Configure Tools) |
| Generate a file | `/agent create` | Generate Steering Docs | — | `/init`, `/create-instructions`, `/create-skill`, `/create-prompt`, `/create-hook` |

Claude Code: skills run as `/skill-name`; `$ARGUMENTS` and `${CLAUDE_SKILL_DIR}` work in the body.

### Headless one-liners

```bash
# Kiro (unattended runs need KIRO_API_KEY; add --require-mcp-startup to exit 3 if MCP fails)
kiro-cli chat --no-interactive --trust-tools=fs_read,fs_write,execute_bash,grep,glob "$(cat prompt.md)" </dev/null

# Copilot
copilot -p "$(cat prompt.md)" --allow-all-tools --deny-tool='shell(git push)' --no-ask-user -s </dev/null
copilot --autopilot --allow-all-tools --max-autopilot-continues 10 -p "Make dotnet test pass"   # always set the cap

# The course wrappers (from examples/automations): fresh branch → agent → AI_VERIFY → commit → push → draft MR
AI_VERIFY="dotnet test" ./run-agent.sh kiro prompts/evergreening.md ~/src/todo-api
dotnet run --file implement-story.cs -- --prompt prompts/implement-story.md --label ai-ready --dry-run

# .NET file-based apps (put args after --; --file is needed when a .csproj is in the folder)
dotnet run --file .github/skills/release-notes/scripts/release-notes.cs -- --help
```

In CI, pipe the agent through `tee` only with `pipefail` on (`set -o pipefail` in GitLab, `shell: bash` in GitHub Actions), or a failing agent looks green.

### Exit codes that matter

| Where | `0` | `1` | `2` | Other | Timeout |
|---|---|---|---|---|---|
| Copilot `preToolUse` hook | allow (or read the JSON decision) | — | deny | crash = deny | **allow** (fail-open) |
| Kiro hook | success | warning, continues | blocks PreToolUse, UserPromptSubmit, PreTaskExec | warning, continues | default 60 s; outcome not documented |
| `guard.cs` / `guard.py` | allow | — | deny (reason on stderr) | — | — |
| Course skill scripts | success | git error (release-notes) | invalid arguments | `3` = findings at/above `--fail-on` (dep-age) | — |
| `run-agent.sh` / `.ps1` | draft MR opened, or nothing changed | `AI_VERIFY` failed (branch kept for you to inspect) | unknown agent (`.sh`) | `.sh` only: the agent's own code if it fails | — |
| `implement-story.cs` / `.py` | done: MR opened, questions posted, or nothing to do | a step failed (including verify) | invalid arguments | — | — |

## Frontmatter and config blocks

Every block below is copied exactly from the starter repo or the course skills, so you can open the file and compare. The field notes sit under each block.

### Copilot instruction file ([`tests.instructions.md`](../examples/starter-repo/.github/instructions/tests.instructions.md))

```markdown
---
name: 'Test conventions'
description: 'How to write xUnit tests for TodoApi.'
applyTo: 'tests/**/*.cs'
---
```

| Field | Meaning |
|---|---|
| `name` | VS Code display name (defaults to the file name) |
| `description` | VS Code: loads the file on demand when the task matches (see [`api-design.instructions.md`](../examples/starter-repo/.github/instructions/api-design.instructions.md), which has no `applyTo`) |
| `applyTo` | Glob(s) relative to the workspace root; comma-separate several; `**` = everything |
| `excludeAgent` | GitHub.com and CLI docs: `'code-review'` or `'cloud-agent'` |

No `applyTo` and no `description` = manual attach only. Claude Code rules (`.claude/rules/*.md`) use `paths:` (an array of globs) instead of `applyTo`.

### Kiro steering ([`.kiro/steering/`](../examples/starter-repo/.kiro/steering/), front matter must be the very first content)

| Mode | Front matter (starter repo file) | Loads when |
|---|---|---|
| `always` (the default) | `inclusion: always` ([product.md](../examples/starter-repo/.kiro/steering/product.md)) | Every request |
| `fileMatch` | see [testing.md](../examples/starter-repo/.kiro/steering/testing.md) below | The agent works on a matching file |
| `auto` | see [api-design.md](../examples/starter-repo/.kiro/steering/api-design.md) below | The request matches `description`; also runs as `/api-design` |
| `manual` | `inclusion: manual` ([release-checklist.md](../examples/starter-repo/.kiro/steering/release-checklist.md)) | You type `#release-checklist` or `/release-checklist` |

```yaml
---
inclusion: fileMatch
fileMatchPattern: ["tests/**/*.cs", "**/*Tests.cs"]
---
```

```yaml
---
inclusion: auto
name: api-design
description: REST API design rules. Use when adding or changing HTTP endpoints, routes, status codes or request/response models.
---
```

`fileMatchPattern` takes a string or an array. `auto` needs both `name` and `description`. Pull a live file into steering with `#[[file:src/TodoApi/Program.cs]]`.

### SKILL.md, portable across Copilot, Claude Code and Kiro ([dependency-age-check](../examples/skills/dependency-age-check/SKILL.md))

```markdown
---
name: dependency-age-check
description: Find outdated NuGet, PyPI and npm dependencies and classify them as High (major behind), Medium (minor behind) or Low (patch behind), then plan the upgrades. Use when asked about outdated packages, evergreening, dependency updates, upgrade planning or "are we on the latest versions?".
license: MIT
compatibility: Requires the .NET 10 SDK or Python 3.10+, plus network access to api.nuget.org, pypi.org and registry.npmjs.org.
metadata:
  author: ai-primer
  version: "1.0"
---
```

| Field | Rule |
|---|---|
| `name` | Required. Must equal the folder name; `a-z`, `0-9`, `-`; max 64; no leading, trailing or double hyphen |
| `description` | Required. Max 1024 characters; say what it does **and** when to use it |
| `compatibility` | Optional. Max 500 characters |
| `license`, `metadata` | Optional |

Run a skill's C# script with `dotnet run --file <skill-dir>/scripts/<script>.cs -- <args>`. The `--file` makes it work even when the repo root has a `.csproj`.

| Tool-only extras | Fields |
|---|---|
| Copilot (VS Code) | `argument-hint`, `user-invocable`, `disable-model-invocation`, `context: fork` |
| Copilot CLI | `allowed-tools` |
| Claude Code | `when_to_use`, `arguments`, `allowed-tools`, `disallowed-tools`, `model`, `effort`, `context: fork`, `agent`, … |
| Kiro | none; no opt-out of auto-activation |

Layout: `SKILL.md` + optional `scripts/`, `references/`, `assets/`. Files load only if `SKILL.md` references them.

### Copilot custom agent ([`reviewer.agent.md`](../examples/starter-repo/.github/agents/reviewer.agent.md))

```markdown
---
name: Reviewer
description: Reviews code changes for correctness, tests and conventions. Read-only.
tools: ['read', 'search', 'execute']
handoffs:
  - label: Fix review findings
    agent: Implementer
    prompt: Address every finding in the review above, then run the tests.
    send: false
---
```

The body below the front matter is the agent's prompt. Tool aliases: `execute`, `read`, `edit`, `search`, `agent`, `web`, `todo`. `handoffs` work in VS Code only (GitHub.com ignores them). Other fields: `agents` (subagent allow-list; needs `agent` in `tools`; `['*']` = all, `[]` = none, see [feature-builder.agent.md](../examples/starter-repo/.github/agents/feature-builder.agent.md)), `model` (string or prioritized list), `user-invocable`, `disable-model-invocation`, `target` (`vscode` | `github-copilot`), `mcp-servers`. On GitHub.com and in the CLI, `description` is required.

### Kiro custom agent ([`reviewer.json`](../examples/starter-repo/.kiro/agents/reviewer.json))

```json
{
  "name": "reviewer",
  "description": "Reviews code changes for correctness, tests and conventions. Replies APPROVED or NEEDS_CHANGES.",
  "prompt": "You are the evaluator in an evaluator-optimizer loop. Check that the change matches the plan, that every behaviour change has a test, that `dotnet test` passes, and that the steering rules are followed. Reply with APPROVED and a one-line summary, or NEEDS_CHANGES followed by a numbered list of findings (file, line, suggested fix). Never edit files.",
  "tools": ["read", "shell"],
  "allowedTools": ["read"],
  "resources": [
    "file://AGENTS.md",
    "file://.kiro/steering/**/*.md"
  ]
}
```

Its partner [`implementer.json`](../examples/starter-repo/.kiro/agents/implementer.json) adds `write` and `todo_list` to `tools` and loads skills with `"skill://.kiro/skills/*/SKILL.md"`. Other fields: `mcpServers`, `excludedTools`, `toolAliases`, `permissions.rules[]` (`capability`, `match`, `effect: allow|ask|deny`), `toolsSettings.subagent.availableAgents|trustedAgents`, `includeMcpJson`, `model`, `keyboardShortcut`, `welcomeMessage`. Orchestrators need `subagent` in `tools` (see [feature-builder.json](../examples/starter-repo/.kiro/agents/feature-builder.json)). The Markdown format (IDE 1.0 / CLI V3) puts the same fields in front matter and the prompt in the body. The starter repo ships JSON because the Markdown format failed validation on the default V2 CLI engine.

### Copilot hooks ([`.github/hooks/guardrails.json`](../examples/starter-repo/.github/hooks/guardrails.json))

```json
{
  "version": 1,
  "hooks": {
    "preToolUse": [
      {
        "type": "command",
        "matcher": "bash|powershell",
        "bash": "dotnet run --file scripts/hooks/guard.cs",
        "powershell": "dotnet run --file scripts/hooks/guard.cs",
        "cwd": ".",
        "timeoutSec": 30
      }
    ],
    "postToolUse": [
      {
        "type": "command",
        "matcher": "edit|create",
        "bash": "dotnet format whitespace . --folder --verbosity quiet",
        "powershell": "dotnet format whitespace . --folder --verbosity quiet",
        "cwd": ".",
        "timeoutSec": 60
      }
    ]
  }
}
```

Deny from `preToolUse`: print `{"permissionDecision":"deny","permissionDecisionReason":"..."}` or exit 2. Keep going from `agentStop`: print `{"decision":"block","reason":"..."}` (capped at 8 blocks in a row). The VS Code Local harness uses PascalCase events, no `version`, and `command`/`windows`/`osx`/`linux` fields.

### Kiro hooks ([`.kiro/hooks/guardrails.json`](../examples/starter-repo/.kiro/hooks/guardrails.json))

```json
{
  "version": "v1",
  "hooks": [
    {
      "name": "Block destructive shell commands",
      "description": "Runs guard.cs before every shell command; exit code 2 blocks it.",
      "trigger": "PreToolUse",
      "matcher": "shell|execute_bash",
      "action": { "type": "command", "command": "dotnet run --file scripts/hooks/guard.cs" },
      "timeout": 60
    },
    {
      "name": "Format C# files the agent saves",
      "trigger": "PostFileSave",
      "matcher": "\\.cs$",
      "action": { "type": "command", "command": "dotnet format whitespace . --folder --include {{filePath}}" }
    },
    {
      "name": "Run tests before finishing",
      "description": "Agent action: costs credits, so keep the prompt short.",
      "trigger": "Stop",
      "action": {
        "type": "agent",
        "prompt": "If you changed any C# code in this turn, run `dotnet test` and fix any failures before you finish. If you changed no code, do nothing."
      }
    }
  ]
}
```

Triggers: `UserPromptSubmit`, `Stop`, `SessionStart`, `PreToolUse`, `PostToolUse`, `PostFileCreate`, `PostFileSave`, `PostFileDelete`, `PreTaskExec`, `PostTaskExec` (not all run in the CLI; see [Chapter 07](../chapters/07-hooks.md)). `action.type` is `command` (free) or `agent` (uses credits, needs `prompt`). `timeout` is in seconds (default 60). File triggers fire only for agent edits. A command `Stop` hook can print `{"decision":"block","reason":"..."}` to keep the agent going.

### MCP configs

VS Code, [`.vscode/mcp.json`](../examples/starter-repo/.vscode/mcp.json) (top-level `servers`, a `type` per server, optional `inputs`):

```json
{
  "servers": {
    "microsoft-learn": {
      "type": "http",
      "url": "https://learn.microsoft.com/api/mcp"
    },
    "gitlab": {
      "type": "http",
      "url": "https://gitlab.com/api/v4/mcp",
      "headers": { "X-Gitlab-Mcp-Server-Tool-Name-Prefix": "gitlab_" }
    }
  }
}
```

Copilot CLI, [`.mcp.json`](../examples/starter-repo/.mcp.json) (top-level `mcpServers`; also `.github/mcp.json` or `~/.copilot/mcp-config.json`). The GitHub cloud agent takes the same shape in repo **Settings → Copilot → MCP servers**, where `type` and `tools` are required:

```json
{
  "mcpServers": {
    "microsoft-learn": {
      "type": "http",
      "url": "https://learn.microsoft.com/api/mcp",
      "tools": ["*"]
    }
  }
}
```

Kiro, [`.kiro/settings/mcp.json`](../examples/starter-repo/.kiro/settings/mcp.json) (also `~/.kiro/settings/mcp.json`; priority agent > workspace > global):

```json
{
  "mcpServers": {
    "microsoft-learn": {
      "url": "https://learn.microsoft.com/api/mcp"
    },
    "gitlab": {
      "url": "https://gitlab.com/api/v4/mcp",
      "headers": { "X-Gitlab-Mcp-Server-Tool-Name-Prefix": "gitlab_" },
      "disabled": true
    }
  }
}
```

Local (stdio) servers use `command`, `args` and `env` in every tool. Kiro adds `autoApprove` and `disabledTools` lists. Secrets: `${input:id}` (VS Code), `${ENV}` (Kiro), `COPILOT_MCP_`-prefixed secrets (cloud agent). Never commit tokens.

---

[⬅️ Previous](../chapters/17-capstone.md) · [🏠 Contents](../README.md) · [Next ➡️](b-glossary.md)
