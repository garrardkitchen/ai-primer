# Chapter 06: Custom agents and agent patterns

> **Level:** 🟡 Intermediate · **Time:** ~55 min · **Applies to:** GitHub Copilot · Kiro · Claude Code (partial)
>
> **Prerequisites:** [Chapter 04](04-agent-skills.md), [Chapter 05](05-instructions-vs-skills.md)
>
> **Stage:** 🟠 Advanced ([stage guide](../stages/advanced/README.md))

So far you have taught one agent how your project works. Now you'll build a small team: a planner that never touches code, an implementer that does, and a reviewer that sends work back until it's right.

## 🎯 What you will learn

- You will be able to explain what a custom agent is and what it bundles together.
- You will be able to write a Copilot `.agent.md` file and a Kiro agent JSON (or Markdown) file.
- You will be able to chain agents with Copilot handoffs and delegate to subagents in both tools.
- You will be able to name Anthropic's agent patterns, evaluator-optimizer included, and map each one to a Copilot or Kiro feature.
- You will be able to choose the simplest pattern that solves your problem.

## 💡 Why it's important

Before: one general-purpose agent plans, codes and "reviews" its own work in a single long chat. It edits files while it's still planning, it marks its own homework, and its [context window](../appendices/b-glossary.md#context-window) fills with noise. After: a read-only Planner produces a plan, an Implementer follows it, and a strict Reviewer either approves or hands back a numbered list of fixes. Each agent has only the tools it needs, so a planner *can't* accidentally edit `Program.cs`.

## 📖 Content

### What it is

A [custom agent](../appendices/b-glossary.md#custom-agent) is a saved persona. It bundles four things:

| Ingredient | What it controls | Copilot field | Kiro field |
|---|---|---|---|
| Instructions | Role, rules, output format | Markdown body | `prompt` (or the Markdown body) |
| Tools | What it is *allowed* to do | `tools` | `tools`, `allowedTools`, `permissions` |
| Model | Which LLM runs it | `model` | `model` |
| Context | What it knows at start | instruction files it inherits | `resources` (`file://`, `skill://`) |

Agents can also call other agents. A [subagent](../appendices/b-glossary.md#subagent) runs a focused task in its own fresh context and returns only the result. A [handoff](../appendices/b-glossary.md#handoff) (Copilot) passes the conversation on to the next agent with a prepared prompt.

### Where it lives

| Scope | Tool | Windows | macOS / Linux |
|---|---|---|---|
| Repo | Copilot (VS Code, CLI, GitHub.com) | `.github\agents\*.agent.md` | `.github/agents/*.agent.md` |
| Repo | VS Code and Copilot CLI also read | `.claude\agents\` | `.claude/agents/` |
| Repo | Kiro | `.kiro\agents\<name>.json` or `.md` | `.kiro/agents/<name>.json` or `.md` |
| User | Copilot in VS Code | `%USERPROFILE%\.copilot\agents`, `%USERPROFILE%\.claude\agents` | `~/.copilot/agents`, `~/.claude/agents` |
| User | Copilot CLI | `%USERPROFILE%\.copilot\agents\` | `~/.copilot/agents/` |
| User | Kiro | `%USERPROFILE%\.kiro\agents\` (inferred) | `~/.kiro/agents/` |
| Org | GitHub | `/agents/AGENT.md` in the org's `.github` or `.github-private` repo | same |
| Enterprise | GitHub | `/agents/` in `.github-private` of the designated org | same |

> ⚠️ **Watch out:** Kiro's docs only say `~/.kiro`. The Windows path `%USERPROFILE%\.kiro` is inferred, not documented. Set `KIRO_HOME` if you want to be sure where it lives.

Name clashes: Copilot uses repo > org > enterprise (the filename without `.agent.md` is the key). Kiro uses workspace > global and shows a warning. Kiro only loads workspace agents when the workspace is trusted. In VS Code, org agents need `github.copilot.chat.organizationCustomAgents.enabled: true`.

### Copilot custom agents (`.agent.md`)

An `.agent.md` file is YAML [frontmatter](../appendices/b-glossary.md#frontmatter) plus a Markdown body (the instructions; GitHub.com caps the body at 30,000 characters). Filenames may use `.`, `-`, `_`, letters and digits. An old `.chatmode.md` just needs renaming to `.agent.md`.

The three Copilot surfaces support slightly different fields:

| Field | VS Code | GitHub.com cloud agent | Copilot CLI |
|---|---|---|---|
| `name` | ✓ | ✓ | ✓ |
| `description` | ✓ | ✓ **required** | ✓ **required** |
| `tools` | ✓ (list; `<server>/*` for all MCP tools) | ✓ | ✓ (default `["*"]`) |
| `model` | ✓ (string or prioritized array) | ✓ | ✓ (`models` priority list overrides it) |
| `agents` | ✓ subagent allow-list (`['*']` all, `[]` none) | — | — |
| `handoffs` | ✓ | ignored | — |
| `argument-hint` | ✓ | ignored | — |
| `user-invocable`, `disable-model-invocation` | ✓ | ✓ | not listed (unverified) |
| `mcp-servers` | GitHub target only | ✓ | ✓ |
| `target` | `vscode` or `github-copilot` | ✓ | — |
| `hooks` | Preview, Local harness only | — | — |
| Other | `infer` (deprecated) | `metadata`; `infer` retired | `modelPolicy`, `reasoningEffort`, `infer`, `include-custom-instructions` |

The `tools` list accepts cross-product aliases (case-insensitive): `execute` (shell), `read`, `edit`, `search`, `agent` (call other agents), `web` and `todo` (these last two aren't available on the cloud agent). `tools: []` means no tools; leaving it out, or `["*"]`, means all tools. Unknown names are silently ignored.

Here is the starter repo's planner ([planner.agent.md](../examples/starter-repo/.github/agents/planner.agent.md)):

```markdown
---
name: Planner
description: Turns a feature request into a step-by-step implementation plan. Read-only; never edits files.
tools: ['read', 'search', 'web']
handoffs:
  - label: Start implementation
    agent: Implementer
    prompt: Implement the plan above, one step at a time, running the tests after each step.
    send: false
---

# Planner

You are a senior .NET engineer who plans before anyone codes.
```

No `edit` or `execute` in `tools`, so the Planner physically can't change files. The `handoffs` entry offers "Start implementation", which moves the conversation to the Implementer with that prompt. `send` controls whether the prompt is submitted automatically (default `false`); a handoff can also set its own `model`.

**Subagents in Copilot:**

- VS Code (Local harness): the `runSubagent` tool (`agent/runSubagent`; enable it in Configure Tools). A subagent gets no parent history, is stateless and can't ask you questions. You invoke one in plain language, e.g. "Use the Reviewer subagent to…" (names are case-sensitive).
- `agents:` limits which agents an orchestrator may call. It needs `agent` in `tools`.
- Subagents calling subagents is off by default (`chat.subagents.allowInvocationsFromSubagents`), with a maximum depth of **5**.
- Model choice: an explicit model in the call > the agent's `model` > the main chat's model.
- Copilot CLI: the `task` tool runs subagents. Built-in agents include `explore`, `task`, `general-purpose`, `code-review`, `security-review`, `research` and `rubber-duck`. Pick one with `/agent` or `--agent NAME`, or mention `@AGENT-NAME` in a prompt.

> ⚠️ **Watch out:** in Copilot CLI, `include-custom-instructions` defaults to `false`, so a custom agent used as a subagent gets **no** repo instructions unless you set it to `true`.

### Kiro custom agents (JSON or Markdown)

A Kiro agent is a JSON file (or, in IDE 1.0 / CLI V3, a Markdown file whose front matter is the config and whose body is the system prompt). `name` is optional and defaults to the filename. Nested folders work: `~/.kiro/agents/team/planner.md` becomes agent `team/planner`.

| Field | Purpose |
|---|---|
| `name`, `description` | Identity. `description` is also how sub-agents get picked |
| `prompt` | Inline text, or `"file://./prompt.md"` (relative to the agent file) |
| `tools` | Tags `read`, `write`, `shell`, `web`, `subagent`, `knowledge`, `todo_list`, `@mcp`, `@builtin`, `*`, or `@server/tool` |
| `excludedTools`, `toolAliases` | Remove or rename tools |
| `allowedTools` | Run without prompting (globs `*` and `?`, but **not** a bare `"*"`) |
| `permissions.rules[]` | `capability` + `match[]` + `effect: allow\|ask\|deny` |
| `resources` | `file://` (loaded at start), `skill://` (loaded progressively), or a knowledge base |
| `mcpServers`, `includeMcpJson`, `includePowers` | MCP and [powers](../appendices/b-glossary.md#power) (see [Chapter 08](08-mcp-servers.md)) |
| `toolsSettings` | Deprecated for shell/fs rules; still used for MCP and `subagent.availableAgents` / `trustedAgents` |
| `model`, `keyboardShortcut`, `welcomeMessage` | Model (falls back to the default with a warning), toggle shortcut, greeting |
| `hooks` | Legacy, CLI only. In V3 use `.kiro/hooks/` ([Chapter 07](07-hooks.md)) |

The starter repo's Kiro planner ([planner.json](../examples/starter-repo/.kiro/agents/planner.json)):

```json
{
  "name": "planner",
  "description": "Turns a feature request into a step-by-step implementation plan. Read-only; never edits files.",
  "prompt": "You are a senior .NET engineer who plans before anyone codes. ...",
  "tools": ["read", "web"],
  "allowedTools": ["read"],
  "resources": [
    "file://AGENTS.md",
    "file://.kiro/steering/**/*.md"
  ]
}
```

The same kind of agent in the Markdown format (IDE 1.0 / CLI V3), taken from Kiro's docs:

```markdown
---
name: security-reviewer
description: Read-only security reviewer. Use to audit code for vulnerabilities.
tools: ["read"]
resources:
  - file://.kiro/steering/**/*.md
  - skill://.kiro/skills/**/SKILL.md
permissions:
  rules:
    - capability: fs_write
      effect: deny
---
You are a security reviewer. Report findings; never modify files.
```

> 💡 **Tip:** the starter repo ships **JSON** agents because the Markdown format failed `kiro-cli agent validate` on the default CLI engine (V2). Use Markdown only in the IDE or with `kiro-cli --v3`.

**Why list steering in `resources`?** The Kiro docs disagree. The steering page says custom agents don't auto-include steering, while the configuration reference says they inherit it unless `chat.disableInheritingDefaultResources` is `true` (open issue [#11515](https://github.com/kirodotdev/Kiro/issues/11515)). Listing `file://.kiro/steering/**/*.md` explicitly works either way. Run `/context show` to see what actually loaded.

**Create, check and switch:**

```bash
kiro-cli agent create reviewer -d .kiro/agents          # terminal; also list|edit|validate|migrate|set-default
kiro-cli agent validate --path .kiro/agents/planner.json  # check one config (exit 0 = valid)
kiro-cli chat --agent planner                           # start with an agent
```

Inside a chat: `/agent create [name] [-D desc] [--directory workspace|global|./path]` (AI-assisted; default location is global), `/agent swap [name]`, `/agent set-default`. In the IDE, click "Default" in the chat input bar to open the agent picker. Built-in agents include Default, Spec, Quick Spec, Bug Fix and Plan (read-only; `Shift+Tab` or `/plan`). Kiro Web can't use a custom agent as the primary agent, only as a sub-agent.

**Sub-agents in Kiro:**

- Each sub-agent gets its own context window and history. It shares steering, MCP, workspace files and permissions with the main agent.
- Selection is automatic (by `description`) or explicit: "Use the reviewer agent to analyze src/".
- Built-in sub-agents: Context gathering and General purpose.
- They run in parallel, or as a [DAG](../appendices/b-glossary.md#dag) with dependencies that is planned up front and can't change mid-run.
- A stage can have a review loop: `target` (stage to re-run), `trigger` (output text of at least 4 characters, e.g. `NEEDS_CHANGES`) and `max_iterations` (1–10). A stage can't loop to itself, and mutual A → B → A loops aren't allowed either.
- An orchestrator needs `subagent` (or `@builtin`) in `tools`. `trustedAgents` run without prompts, which non-interactive runs need.

### Copilot and Kiro side by side

| | GitHub Copilot | Kiro |
|---|---|---|
| File | `.github/agents/reviewer.agent.md` | `.kiro/agents/reviewer.json` (or `.md` in V3/IDE) |
| Instructions | Markdown body | `prompt` |
| Read-only | omit `edit` from `tools` | `tools: ["read", ...]`, or a `fs_write` deny rule |
| Chain agents | `handoffs` (buttons in chat) | no handoff field: switch with `/agent swap <name>`, or let an orchestrator delegate (DAG stages) |
| Delegate | `agent` tool + `agents:` | `subagent` tool + `availableAgents` |
| Loop back | Reviewer handoff → Implementer | review loop `trigger` + `max_iterations` |
| Start in CLI | `copilot --agent NAME` | `kiro-cli chat --agent reviewer` |

Both reviewers end with a strict verdict so the loop has something to test: Copilot's replies `APPROVED` or `CHANGES REQUESTED`, Kiro's replies `APPROVED` or `NEEDS_CHANGES`.

### Using it in a single repo

Commit `.github/agents/` and `.kiro/agents/` next to your code, so everyone gets the same team. Keep personal experiments in `~/.copilot/agents` or `~/.kiro/agents`.

### Using it in a VS Code workspace

Discovery runs per workspace folder. Monorepo parents are covered by `chat.useCustomizationsInParentRepositories`; see [Chapter 11](11-where-files-live-and-sharing.md).

### Sharing it across repos

Use GitHub org or enterprise agents for Copilot, and a shared config repo, a sync script or Kiro Configuration Sync for Kiro. [Chapter 11](11-where-files-live-and-sharing.md) covers all the options.

### Worked examples

**1. A handoff chain (Copilot, with Kiro twins).** [planner.agent.md](../examples/starter-repo/.github/agents/planner.agent.md) hands off to [implementer.agent.md](../examples/starter-repo/.github/agents/implementer.agent.md), which hands off to [reviewer.agent.md](../examples/starter-repo/.github/agents/reviewer.agent.md). The Reviewer hands back:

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

```mermaid
flowchart LR
  P[Planner<br/>read-only] -->|Start implementation| I[Implementer]
  I -->|Request review| R[Reviewer]
  R -->|Fix review findings| I
  R -->|APPROVED| Done([Done])
```

The Kiro twins are [planner.json](../examples/starter-repo/.kiro/agents/planner.json), [implementer.json](../examples/starter-repo/.kiro/agents/implementer.json) and [reviewer.json](../examples/starter-repo/.kiro/agents/reviewer.json). Kiro agents have no `handoffs` field, so you move along the chain yourself with `/agent swap implementer`, then `/agent swap reviewer` (or use the orchestrator below). Of the three, only the implementer has `write`; the reviewer gets `shell` just so it can run `dotnet test`:

```json
"tools": ["read", "write", "shell", "todo_list"],
"allowedTools": ["read"],
```

**2. An orchestrator (both tools).** [feature-builder.agent.md](../examples/starter-repo/.github/agents/feature-builder.agent.md) coordinates three subagents and caps the loop:

```markdown
---
name: Feature Builder
description: Orchestrates a feature end to end by delegating to the Planner, Implementer and Reviewer subagents.
tools: ['agent', 'read', 'search', 'todo']
agents: ['Planner', 'Implementer', 'Reviewer']
---
...
4. If the Reviewer replies `CHANGES REQUESTED`, send the findings back to the Implementer, then review again.
   Stop after **3** review rounds and ask the user for help instead of looping forever.
```

The Kiro version, [feature-builder.json](../examples/starter-repo/.kiro/agents/feature-builder.json), implements the plan itself and delegates only planning and review, so `implementer` isn't in its `availableAgents`:

```json
"tools": ["read", "write", "shell", "subagent", "todo_list"],
"toolsSettings": {
  "subagent": {
    "availableAgents": ["planner", "reviewer", "security-reviewer"],
    "trustedAgents": ["planner", "reviewer"]
  }
}
```

### Anthropic's agent patterns

Anthropic's article [Building effective agents](https://www.anthropic.com/engineering/building-effective-agents) (Dec 2024; the post itself notes the tooling has moved on) gives you a shared vocabulary. It separates two families:

- **Workflows**: LLMs run through predefined code paths. Predictable.
- **Agents**: the LLM directs its own process and tool use. Flexible, but harder to predict.

Everything starts from the **[augmented LLM](../appendices/b-glossary.md#augmented-llm)**: a model plus retrieval, tools and memory, for example through MCP ([Chapter 08](08-mcp-servers.md)).

> 💡 **Tip:** the Copilot and Kiro mappings below are **this course's suggestions**, not something Anthropic, GitHub or Kiro document.

#### 0. The augmented LLM (building block)

Every agent in this chapter is already an augmented LLM. Copilot: instruction files and skills for knowledge, `tools` and MCP servers for actions. Kiro: steering and skills for knowledge, `tools`, MCP servers and `resources` (including knowledge bases) for actions and retrieval.

#### 1. Prompt chaining

Sequential steps, each working on the previous step's output, with optional programmatic "gates" between them. Use it when a task splits cleanly into fixed subtasks.

```mermaid
flowchart LR
  A[Step 1] --> G{Gate} -->|pass| B[Step 2] --> C[Step 3]
```

Copilot: a `handoffs` chain Planner → Implementer → Reviewer. Kiro: spec phases (requirements → design → tasks), a sub-agent DAG, or a Kiro Crew "Pipeline" workflow.

#### 2. Routing

Classify the input, then send it to a specialised handler or model. Use it when requests fall into distinct categories.

```mermaid
flowchart LR
  In[Request] --> R{Router} --> A[Bug fixer]
  R --> B[Docs writer]
  R --> C[Security reviewer]
```

Copilot: a coordinator agent with an `agents:` allow-list, and a `model` per agent. Kiro: sub-agent auto-selection by `description`, and a `model` per agent.

#### 3. Parallelization

Two flavours: **sectioning** (split into independent subtasks run at once) and **voting** (run the same task several times for confidence). Use it for speed or confidence. See [parallelization](../appendices/b-glossary.md#parallelization).

```mermaid
flowchart LR
  T[Task] --> A[Worker A] & B[Worker B] & C[Worker C] --> M[Merge]
```

Copilot: CLI `/fleet`, or "use two subagents to review…". Kiro: parallel sub-agents, spec task "waves", or a Crew "Fan-out" workflow.

#### 4. Orchestrator-workers

A central LLM breaks the task down *dynamically*, delegates to workers, then combines their results. Unlike parallelization, the subtasks aren't known in advance. Multi-file coding changes are the classic case. See [orchestrator-workers](../appendices/b-glossary.md#orchestrator-workers).

```mermaid
flowchart LR
  O[Orchestrator] -->|decides| W1[Worker] & W2[Worker] --> S[Synthesize]
```

Copilot: the Feature Builder with the `agent` tool, or `/fleet`. Kiro: the main agent plus sub-agents, or the Crew conductor.

#### 5. Evaluator-optimizer

One LLM generates; another evaluates and gives feedback, in a loop, until the result passes. It fits when you have **clear evaluation criteria** and iteration measurably improves the result. This is the pattern behind the starter repo's reviewers. See [evaluator-optimizer](../appendices/b-glossary.md#evaluator-optimizer).

```mermaid
flowchart LR
  G[Generator] -->|draft| E[Evaluator]
  E -->|feedback| G
  E -->|passes criteria| Out([Accept])
```

Copilot: the Reviewer → Implementer handoff, a reviewer subagent loop, or an `agentStop`/`Stop` hook returning `decision: "block"`. Kiro: a sub-agent review loop (`trigger: NEEDS_CHANGES`), a `Stop` hook with `decision: block`, `/goal`, or Crew "Judge-and-verify". At code level, [review-loop.cs](../examples/graphs/review-loop.cs) runs the same loop offline with Microsoft Agent Framework ([Chapter 14](14-agent-graphs.md)).

> ⚠️ **Watch out:** always cap the loop. Feature Builder stops after 3 rounds, Kiro review loops allow at most 10 iterations, and Copilot's stop-hook guard ends after 8 consecutive blocks.

#### 6. Autonomous agent

An LLM using tools in a loop, grounded in feedback from the environment (test results, compiler output), with stopping conditions such as a maximum number of iterations. Use it for open-ended problems where you can't script the path.

```mermaid
flowchart LR
  Goal --> Act[Act with tools] --> Obs[Observe env] --> Check{Done or max?}
  Check -->|no| Act
  Check -->|yes| Stop([Stop])
```

Copilot: autopilot, `/goal`, the cloud agent. Kiro: `/goal --max N`, Web autonomous mode, automations ([Chapter 12](12-automations.md), [Chapter 15](15-goals.md)).

#### Anthropic's three principles

1. **Simplicity.** Start with the simplest thing (often a single well-prompted call). Add complexity only when it measurably helps.
2. **Transparency.** Show the agent's planning steps.
3. **A good agent-computer interface (ACI).** Document tools well and make them hard to misuse ("poka-yoke").

| If you need… | Start with |
|---|---|
| Fixed steps in order | Prompt chaining |
| Different handling per request type | Routing |
| Speed or a second opinion | Parallelization |
| Unknown subtasks | Orchestrator-workers |
| Quality against a checklist | Evaluator-optimizer |
| An open-ended outcome | Autonomous agent, with a budget |

[Chapter 13](13-loops.md) turns evaluator-optimizer into deliberate loops, and [Chapter 14](14-agent-graphs.md) combines patterns into graphs. [Chapter 16](16-agentic-design-patterns.md) gathers every pattern in the course (including RAG, planning, reflection, group chat, human-in-the-loop and guardrails) into one catalogue, with aliases and links back to each section.

### When to use it (and when not to)

Use a custom agent when you need **different tools, permissions or a model** for a role (read-only reviewers, security auditors), or a repeatable multi-agent flow. Don't create an agent just to hold knowledge: rules belong in instructions or steering ([Chapter 02](02-instruction-files.md), [Chapter 03](03-kiro-steering.md)), procedures in skills ([Chapter 04](04-agent-skills.md)).

Claude Code: VS Code and Copilot CLI read `.claude/agents/`, and Claude Code skills can use `context: fork` and `agent` fields. Claude Code's own subagent format isn't covered by this course's research, so check [code.claude.com](https://code.claude.com/docs/en/skills) before relying on it.

### Common pitfalls

- **A vague `description`.** Both tools pick subagents by description. "Helps with code" never gets chosen; "Read-only security audit… Use for vulnerability reviews" does.
- **Too many tools.** A reviewer with `edit` will "just fix it" and stop being an evaluator.
- **No stop condition.** Every loop needs a verdict word and a round cap.
- **Expecting shared memory.** Subagents start fresh. Put everything they need in the prompt.
- **Missing context.** Copilot CLI subagents skip repo instructions unless `include-custom-instructions: true`; Kiro agents may skip steering unless it's in `resources`.
- **Markdown Kiro agents on V2.** Validate with `kiro-cli agent validate --path <file>`; use JSON if it fails.
- **`allowedTools: ["*"]` in Kiro.** A bare `"*"` isn't supported.

## 🛠️ Try it yourself

1. In your copy of the starter repo, open Copilot Chat in VS Code, pick **Planner** and ask: "Add a `GET /todos/count` endpoint." Expected: a numbered plan and no file edits.
2. Use the **Start implementation** handoff, then **Request review**. Expected: the Reviewer replies `APPROVED` or `CHANGES REQUESTED` with numbered findings.
3. In Kiro, run `kiro-cli agent validate --path .kiro/agents/feature-builder.json`, then `kiro-cli chat --agent feature-builder` and give it the same request. Expected: it asks the planner sub-agent for a plan, implements, then asks the reviewer.
4. Stretch: write a `docs-writer` agent for both tools (Copilot: `tools: ['read', 'edit']`; Kiro: `"tools": ["read", "write"]`) and decide which Anthropic pattern it belongs in.

## 🧠 Quiz

**1. What four ingredients does a custom agent bundle?**

<details><summary>Show answer</summary>

Instructions, tools, a model and starting context. Restricting tools is what makes a read-only reviewer truly read-only.

</details>

**2. Your Copilot CLI custom agent, used as a subagent, ignores `.github/copilot-instructions.md`. Why?**

<details><summary>Show answer</summary>

`include-custom-instructions` defaults to `false` for Copilot CLI agents. Set it to `true`.

</details>

**3. You want generated SQL migrations checked against a clear checklist and revised until they pass. Which Anthropic pattern, and how would you build it in each tool?**

<details><summary>Show answer</summary>

Evaluator-optimizer. Copilot: an Implementer and a read-only Reviewer with handoffs (or a stop hook returning `decision: "block"`). Kiro: a reviewer sub-agent with a review loop (`trigger: NEEDS_CHANGES`, `max_iterations`), or a `Stop` hook. Cap the rounds either way.

</details>

**4. A Kiro orchestrator runs headless and its reviewer sub-agent fails immediately. What's missing?**

<details><summary>Show answer</summary>

The reviewer isn't in `toolsSettings.subagent.trustedAgents`. Non-interactive sub-agents fail fast when they need approval.

</details>

**5. What is the difference between orchestrator-workers and parallelization?**

<details><summary>Show answer</summary>

In parallelization the subtasks are known up front (sectioning) or identical (voting). In orchestrator-workers a central LLM decides the subtasks dynamically, then synthesizes the results.

</details>

## ✅ What you've learned

- A custom agent bundles instructions, tools, a model and context into a reusable persona.
- Copilot uses `.agent.md` files with surface-specific frontmatter; Kiro uses JSON (or Markdown in V3/IDE) with `tools`, `permissions` and `resources`.
- Handoffs chain Copilot agents; `agent`/`agents:` and Kiro's `subagent` tool delegate to subagents with fresh context.
- Anthropic's patterns (prompt chaining, routing, parallelization, orchestrator-workers, evaluator-optimizer, autonomous agent) map onto features in both tools.
- Start with the simplest pattern and add complexity only when it measurably helps.

## 🔗 References

- [VS Code: custom agents](https://code.visualstudio.com/docs/copilot/customization/custom-agents): `.agent.md` locations, frontmatter, handoffs
- [VS Code: subagents](https://code.visualstudio.com/docs/copilot/agents/subagents): `runSubagent`, nesting depth, model order
- [GitHub Docs: custom agents configuration](https://docs.github.com/en/copilot/reference/custom-agents-configuration): GitHub.com fields and tool aliases
- [GitHub Docs: create custom agents for the cloud agent](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/customize-cloud-agent/create-custom-agents): org and enterprise agents
- [GitHub Docs: Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): CLI agent fields, built-in agents
- [GitHub Docs: Copilot CLI fleet](https://docs.github.com/en/copilot/concepts/agents/copilot-cli/fleet): parallel subagents with `/fleet`
- [Kiro: custom agents](https://kiro.dev/docs/custom-agents/): files, formats, creating and switching
- [Kiro: agent configuration reference](https://kiro.dev/docs/custom-agents/configuration-reference/): every JSON field
- [Kiro: sub-agents](https://kiro.dev/docs/custom-agents/subagents/): isolation, DAGs, review loops
- [Kiro: built-in agents](https://kiro.dev/docs/custom-agents/built-in/): Default, Spec, Plan and friends
- [Anthropic: Building effective agents](https://www.anthropic.com/engineering/building-effective-agents): workflows vs agents and the six patterns

## 🌟 The takeaway

> A small team of focused agents, each with just the tools it needs and a reviewer that can say "not yet", beats one clever agent marking its own homework.

---

[⬅️ Previous](05-instructions-vs-skills.md) · [🏠 Contents](../README.md) · [Next ➡️](07-hooks.md)
