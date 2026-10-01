# Appendix B: Glossary

Plain-English definitions of the terms used in the course, in alphabetical order. Each entry links to the chapter that covers the term in depth. Chapters link here the first time a term appears, using the lowercase, hyphenated term as the anchor (for example `b-glossary.md#context-window`).

### A2A

Agent2Agent protocol: an open standard (from Google, now a Linux Foundation project, spec v1.0) that lets agents built by different teams or vendors discover each other through an [Agent Card](#agent-card) and exchange messages and tasks over HTTP, while staying opaque. It complements [MCP](#mcp), which connects agents to tools. See [Chapter 09](../chapters/09-agent-protocols.md).


### ACP

Usually the **Agent Client Protocol**: [JSON-RPC](#json-rpc) over stdio between an editor (Zed, JetBrains, …) and a coding agent (`kiro-cli acp`, `copilot --acp`). Don't confuse it with IBM's **Agent Communication Protocol**, an agent-to-agent REST protocol that merged into [A2A](#a2a) in August 2025. See [Chapter 09](../chapters/09-agent-protocols.md).


### Agent

An [LLM](#llm) that can use [tools](#tool) (read files, run commands, call APIs) in a [loop](#agent-loop) until a task is done, instead of only answering once. GitHub Copilot, Kiro and Claude Code all run agents. See [Chapter 01](../chapters/01-how-ai-coding-agents-work.md).


### Agent Card

An A2A agent's public JSON description, served at `/.well-known/agent-card.json`: name, description, version, endpoint (`supportedInterfaces`), capabilities, skills and auth schemes. Clients read it before sending any message. See [Chapter 09](../chapters/09-agent-protocols.md).


### Agent harness

The program that runs the agent loop and decides which customizations get loaded. VS Code's Session Target picks one: `Local` (built into VS Code), `Copilot`, `Claude` or `Codex` (on the Agent Host), or `Cloud`. Support for instructions, prompt files and hooks differs per harness. See [Chapter 01](../chapters/01-how-ai-coding-agents-work.md) and [Chapter 02](../chapters/02-instruction-files.md).


### Agent loop

The cycle every agent runs: read the context, plan, call a tool, look at the result, and repeat until done. Loops, goals and graphs all wrap extra structure around it. See [Chapter 01](../chapters/01-how-ai-coding-agents-work.md) and [Chapter 13](../chapters/13-loops.md).


### Agent swarm

A loosely coupled set of agents that talk freely without a fixed graph. Contrast with a deliberate [DAG](#dag) or pipeline ([Chapter 14](../chapters/14-agent-graphs.md)): swarms are easy to start and hard to debug, cap or review. Prefer an explicit graph with exits, [guardrails](#guardrail) and [HITL](#human-in-the-loop). See [Chapter 16](../chapters/16-agentic-design-patterns.md).


### AGENTS.md

A plain Markdown file of instructions for *any* coding agent, placed at the repo root and optionally in subfolders (see agents.md). Copilot reads it (nested files need `chat.useNestedAgentsMdFiles` in VS Code, off by default), and Kiro always includes it, subfolders too. See [Chapter 02](../chapters/02-instruction-files.md) and [Chapter 03](../chapters/03-kiro-steering.md).


### applyTo

The frontmatter key in a Copilot `*.instructions.md` file that limits it to matching files, e.g. `applyTo: 'tests/**/*.cs'`. Separate several globs with commas; `**` means everything. Kiro's equivalent is [fileMatch](#filematch). See [Chapter 02](../chapters/02-instruction-files.md).


### Augmented LLM

Anthropic's name for the basic building block of agentic systems: an LLM plus retrieval, tools and memory, often connected through [MCP](#mcp). Every other agent pattern is built from it. See [Chapter 06](../chapters/06-custom-agents.md).


### Automation

An agent that runs without you, on a schedule or a trigger: for example a nightly security scan, weekly dependency updates, or implementing a labelled GitLab story. Good automations only open draft merge requests for a human to review. See [Chapter 12](../chapters/12-automations.md).


### Autonomous agent

The most open-ended of Anthropic's patterns: an LLM using tools in a loop, grounded in feedback from its environment, with stop conditions such as a maximum number of iterations. In this course, `/goal` and Copilot autopilot are the closest features. See [Chapter 06](../chapters/06-custom-agents.md) and [Chapter 15](../chapters/15-goals.md).


### Autopilot

A Copilot CLI mode (`--autopilot`) where the agent keeps working without asking until the task is complete, an error happens, you press `Ctrl+C` or it reaches `--max-autopilot-continues`. The docs disagree on that cap's default, so always set it. `/goal` is an alias of `/autopilot`. See [Chapter 13](../chapters/13-loops.md) and [Chapter 15](../chapters/15-goals.md).


### CLAUDE.md

Claude Code's instruction file (`CLAUDE.md`, `.claude/CLAUDE.md`, `CLAUDE.local.md`, `~/.claude/CLAUDE.md`). VS Code can read it too (setting `chat.useClaudeMdFile`), and so can Copilot CLI. See [Chapter 02](../chapters/02-instruction-files.md).


### Computer use

Also **browser use**: giving an agent a desktop or browser so it clicks, types and screenshots like a person. Powerful and risky (credentials, irreversible UI actions). **Out of scope** for this customisation primer — coding agents here use repo tools, the shell and MCP, not a general computer-use loop. See [Chapter F4](../chapters/F4-evals-safety-and-trust.md).


### Context engineering

Deliberately shaping what enters the [context window](#context-window): instructions, retrieved docs, tool results, memory and examples — and what stays out. Lean always-on rules, on-demand [skills](#skill), and retrieval beat dumping whole folders. See [Chapter F2](../chapters/F2-how-an-agent-differs-from-chat.md) and [Chapter 01](../chapters/01-how-ai-coding-agents-work.md).


### Context window

The maximum amount of text (measured in [tokens](#token)) the model can see at once: the system prompt, your instructions or steering, skill metadata, the conversation and tool results. Everything you add competes for this space, which is why lean instructions work better. See [Chapter 01](../chapters/01-how-ai-coding-agents-work.md).


### Cost and latency budget

Limits on spend (tokens, tool calls, model tier) and wall-clock time for an agent run. Caps such as `--max-autopilot-continues`, `/goal --max N`, and "stop after one failing test loop" are budgets. See [Chapter F4](../chapters/F4-evals-safety-and-trust.md) and [Chapter 15](../chapters/15-goals.md).


### Custom agent

A named persona with its own instructions, tool restrictions, model and context, such as a read-only reviewer. Copilot uses `.agent.md` files in `.github/agents/`; Kiro uses JSON or Markdown files in `.kiro/agents/`. See [Chapter 06](../chapters/06-custom-agents.md).


### DAG

Directed acyclic graph: steps connected by one-way arrows with no cycles, so each step runs after the steps it depends on. Kiro can run sub-agents as a DAG (planned up front, not changeable while it runs), and spec tasks run in dependency "waves". See [Chapter 14](../chapters/14-agent-graphs.md).


### EARS

A notation for writing testable requirements, such as `WHEN [event] THE SYSTEM SHALL [behaviour]`. Kiro specs write acceptance criteria this way. See [Chapter 10](../chapters/10-spec-driven-development.md).


### Embedding

A numeric vector that represents text by meaning. [Semantic search](#semantic-search) compares embeddings to find related chunks for [RAG](#rag). You rarely train embeddings in this course; Copilot's `#codebase` index and Kiro's `best` knowledge bases use them for you. See [Chapter 16](../chapters/16-agentic-design-patterns.md#2-rag-retrieval-augmented-generation).


### Eval

A repeatable check that an agent (or prompt) still behaves as you expect. Common forms: **golden prompts** (fixed asks with known-good answers or outcomes), **regression** (re-run after you change instructions, skills or hooks), and **hook checks** (deterministic scripts that must pass on every tool call). See [Chapter F3](../chapters/F3-good-prompting-and-evaluation.md) and [Chapter F4](../chapters/F4-evals-safety-and-trust.md).


### Evaluator-optimizer

An Anthropic pattern where one LLM generates a result and another evaluates it and gives feedback, round after round, until it passes. It fits when there are clear criteria and iteration measurably helps. In the starter repo, the reviewer agents play the evaluator and the implementer fixes their findings. See [Chapter 06](../chapters/06-custom-agents.md) and [Chapter 13](../chapters/13-loops.md).

<a id="fan-out-fan-in"></a>


### Fan-out / fan-in

Splitting work into parallel branches (fan-out) and then waiting for all of them and combining the results (fan-in). In Microsoft Agent Framework these are `AddFanOutEdge` and `AddFanInBarrierEdge`; in Kiro, parallel sub-agents. See [Chapter 14](../chapters/14-agent-graphs.md).


### File-based app

A single `.cs` file you run directly with `dotnet run --file app.cs` (.NET 10 SDK or later), no project file needed. `#:package` lines add NuGet packages. The course's hook and skill scripts are file-based apps. See [Chapter 04](../chapters/04-agent-skills.md).


### fileMatch

The Kiro steering inclusion mode that loads a file only when the agent works on matching files, set with `fileMatchPattern` (a string or an array of globs). Copilot's equivalent is [applyTo](#applyto). See [Chapter 03](../chapters/03-kiro-steering.md).


### Fine-tuning

Updating a model's weights on your data so it specialises. Related: **RLHF** (reinforcement learning from human feedback) used by providers to align base models. **Not day-to-day** in this primer — you customise agents with files, tools and checks, not by training. See [Chapter F1](../chapters/F1-what-ai-means-here.md) and [Chapter F4](../chapters/F4-evals-safety-and-trust.md).


### Frontmatter

The YAML block between two `---` lines at the top of a Markdown file, holding settings such as `name`, `description`, `applyTo` or `inclusion`. In Kiro steering it must be the very first content in the file. See [Chapter 02](../chapters/02-instruction-files.md) and [Chapter 03](../chapters/03-kiro-steering.md).


### Function calling

The API name for [tool use](#tool-use): the model emits a structured call (name + arguments), the harness runs it, and the result returns as text (or structured data) for the next step. Same idea as tools in coding agents. See [Chapter F2](../chapters/F2-how-an-agent-differs-from-chat.md).


### Goal

An outcome plus verifiable acceptance criteria that an agent keeps iterating towards until they're met or a budget runs out. Kiro CLI: `/goal --max N …` (default 5 iterations). Copilot CLI: `/goal` (alias of `/autopilot`). See [Chapter 15](../chapters/15-goals.md).


### Grounding

Tying a model's claims to something observed: file contents, command output, a cited doc, or text you pasted. The opposite of an unverified fluent guess. See [Chapter F2](../chapters/F2-how-an-agent-differs-from-chat.md) and [Chapter F3](../chapters/F3-good-prompting-and-evaluation.md).


### Group chat

A multi-agent pattern where several agents take turns in one shared conversation, steered by a manager, for example to debate a design. Microsoft notes the agents are usually read-only. [Maker-checker](#maker-checker) is a strict, turn-based special case. See [Chapter 16](../chapters/16-agentic-design-patterns.md#10-group-chat-debate).


### Guardrail

A deterministic check that runs on every action and blocks or fixes anything that breaks a rule, whatever the model "thinks". In this course that means [hooks](#hook) and permission rules. See [Chapter 07](../chapters/07-hooks.md) and [Chapter 16](../chapters/16-agentic-design-patterns.md#13-guardrails).


### Hallucination

Plausible-sounding text that is not backed by observations or trusted sources (invented APIs, fake citations, wrong paths). Agents reduce the risk when they use tools, but they can still skip a tool or misread output. See [Chapter F1](../chapters/F1-what-ai-means-here.md) and [Chapter F2](../chapters/F2-how-an-agent-differs-from-chat.md).


### Handoff

A button defined in a VS Code `.agent.md` file (`handoffs:` with `label`, `agent`, `prompt`, `send`) that passes the conversation to another agent, e.g. Planner → Implementer. GitHub.com ignores handoffs. See [Chapter 06](../chapters/06-custom-agents.md).


### Headless

Running an agent from a script with no interactive session, e.g. `kiro-cli chat --no-interactive …` or `copilot -p … --allow-all-tools`. Headless runs must never wait for input, so close stdin (`</dev/null`). See [Chapter 12](../chapters/12-automations.md).


### Hook

A command (or, in Kiro, an agent prompt) that runs automatically on an event, such as before a tool call or when the agent stops. The model doesn't decide whether a hook runs, which makes hooks the place for rules that must always hold. See [Chapter 07](../chapters/07-hooks.md).


### Human-in-the-loop

Explicit checkpoints where a person approves, edits or answers before the agent continues: spec approval gates, handoffs with `send: false`, `ask` permissions, draft pull requests. Often shortened to HITL; **approval gates** are the checkpoints themselves. See [Chapter F4](../chapters/F4-evals-safety-and-trust.md) and [Chapter 16](../chapters/16-agentic-design-patterns.md#12-human-in-the-loop).


### Inclusion mode

How a Kiro steering file gets into context: `always` (the default), `fileMatch`, `auto` (matched on `description`) or `manual` (`#name` or `/name`). Set with `inclusion:` in the front matter. See [Chapter 03](../chapters/03-kiro-steering.md).


### Instruction file

A Markdown file of rules Copilot adds to the context: `.github/copilot-instructions.md` (always on) or `.github/instructions/*.instructions.md` (targeted with `applyTo` or loaded on demand with `description`). Kiro's equivalent is [steering](#steering). See [Chapter 02](../chapters/02-instruction-files.md).


### JSON-RPC

A small standard for remote calls encoded as JSON: `{"jsonrpc":"2.0","id":1,"method":"…","params":{…}}` in, and a `result` or `error` with the same `id` back. Notifications are calls without an `id`. MCP, A2A (one of its bindings) and ACP all use JSON-RPC 2.0. See [Chapter 09](../chapters/09-agent-protocols.md).


### Knowledge base

An index of documents or code that an agent can search. Kiro agents declare one with a `knowledgeBase` resource (`best` = semantic, `fast` = keyword/BM25), and the experimental `/knowledge` command manages them in the CLI. It's one way to do [RAG](#rag). See [Chapter 16](../chapters/16-agentic-design-patterns.md#2-rag-retrieval-augmented-generation).


### LLM

Large language model: the AI model that reads text (as [tokens](#token)) and predicts what comes next. On its own it only answers; wrapped in an agent loop with tools, it becomes an [agent](#agent). See [Chapter F1](../chapters/F1-what-ai-means-here.md) and [Chapter 01](../chapters/01-how-ai-coding-agents-work.md).


### Loop

Repeating a step until a stop condition is met, with a cap as a backstop. Safe loops have a body, a check, feedback, a stop condition and a cap. See [Chapter 13](../chapters/13-loops.md).


### Maker-checker

Microsoft's name for the [evaluator-optimizer](#evaluator-optimizer) loop: a maker produces, a checker evaluates against clear criteria, and it repeats until it passes or hits an iteration cap with a fallback. Also called generator-verifier or critic loop. See [Chapter 16](../chapters/16-agentic-design-patterns.md#9-evaluator-optimizer-maker-checker).


### Matcher

A regex on a hook that decides which events fire it. Depending on the trigger it's tested against the tool name (e.g. `shell|execute_bash` in Kiro, `bash|powershell` in Copilot), a file path (e.g. `\.cs$`) or the prompt text. No matcher means "always". See [Chapter 07](../chapters/07-hooks.md).


### MCP

Model Context Protocol: an open protocol that lets agents talk to external servers offering tools, resources and prompts, over [stdio](#stdio) or HTTP. Copilot, VS Code and Kiro all act as MCP clients. See [Chapter 08](../chapters/08-mcp-servers.md).


### MCP server

A program or remote endpoint that exposes tools (and sometimes resources and prompts) to an agent over [MCP](#mcp), such as Microsoft Learn (`https://learn.microsoft.com/api/mcp`) or GitLab. Configured in `.vscode/mcp.json`, `.mcp.json` or `.kiro/settings/mcp.json`. See [Chapter 08](../chapters/08-mcp-servers.md).


### Memory

What an agent can recall across turns or sessions. **Session** memory is the conversation in the [context window](#context-window). **Repo** memory is files you commit (`AGENTS.md`, steering, ADRs). **Long-term** memory is anything that persists and is retrieved later (knowledge bases, optional product memory flags). Prefer writing lessons into reviewed repo files. See [Chapter 16](../chapters/16-agentic-design-patterns.md#14-memory) and [Chapter F2](../chapters/F2-how-an-agent-differs-from-chat.md).


### Native AOT

Ahead-of-time compilation of .NET code to a native executable. File-based apps default to `PublishAot=true`, which disables reflection-based `System.Text.Json` even under `dotnet run`; `dotnet publish app.cs` produces a fast-starting native exe, handy for hooks. See [Chapter 04](../chapters/04-agent-skills.md) and [Chapter 07](../chapters/07-hooks.md).


### Observability

Seeing what an agent did: tool traces, prompts, token use, failures and timings. Without traces you cannot debug loops or prove grounding. Product UIs expose step logs; for automations, capture CLI output and CI logs. See [Chapter F4](../chapters/F4-evals-safety-and-trust.md).


### Orchestrator-workers

An Anthropic pattern where a central LLM breaks a task into subtasks on the fly, delegates them to worker agents and combines the results. In the starter repo, the feature-builder agents work this way. See [Chapter 06](../chapters/06-custom-agents.md) and [Chapter 14](../chapters/14-agent-graphs.md).


### Parallelization

An Anthropic pattern that runs LLM calls side by side, either **sectioning** (independent subtasks) or **voting** (the same task several times for confidence). In this course: Copilot CLI `/fleet` and parallel Kiro sub-agents. See [Chapter 06](../chapters/06-custom-agents.md).


### Permissions

Rules that allow, deny or ask before a tool runs: allowlists of tools or commands, deny lists, and approval prompts. Related: a **sandbox** limits what the process can touch (filesystem, network). Hooks enforce some of this deterministically. See [Chapter F4](../chapters/F4-evals-safety-and-trust.md), [Chapter 07](../chapters/07-hooks.md) and [Chapter 16](../chapters/16-agentic-design-patterns.md#13-guardrails).

<a id="planner-critic"></a>
<a id="plannercritic"></a>


### Planner–critic

A plan-then-review pairing: one agent (or step) proposes a plan or change; another critiques it against criteria before or after execution. Closely related to [planning](#planning) plus [evaluator-optimizer](#evaluator-optimizer) / maker-checker. See [Chapter 16](../chapters/16-agentic-design-patterns.md).


### Planning

An agentic pattern: produce an explicit plan (steps, files, tests), get it approved, then execute it. Kiro's Plan agent and specs, and Copilot's plan mode and Planner agent, all implement it. See [Chapter 16](../chapters/16-agentic-design-patterns.md#5-planning-plan-then-execute).


### Power

A Kiro package that bundles MCP servers, skills and steering, and activates on keywords so its tools don't sit in context all the time. Stored in `~/.kiro/powers/`; the new format follows the Agent Plugins spec. See [Chapter 08](../chapters/08-mcp-servers.md).


### Progressive disclosure

Loading information in stages: at start-up only each skill's name and description (roughly 100 tokens), the full `SKILL.md` when the skill is activated, and scripts or references only when the instructions point to them. It keeps many skills cheap. See [Chapter 04](../chapters/04-agent-skills.md).


### Prompt chaining

An Anthropic pattern where a task runs as fixed sequential steps, each working on the previous step's output, optionally with programmatic "gates" in between. In this course: planner → implementer → reviewer handoffs, or Kiro's requirements → design → tasks. See [Chapter 06](../chapters/06-custom-agents.md).


### Prompt file

A reusable Copilot prompt (`.github/prompts/*.prompt.md`) that you run as `/name` in VS Code chat. Prompt files still work with the Local harness but are deprecated for the Agent Host, so migrate them to skills. See [Chapter 02](../chapters/02-instruction-files.md).


### Prompt injection

Malicious or accidental instructions hidden in untrusted content (web pages, tickets, pasted logs, MCP results) that try to override your rules ("ignore previous instructions…"). Treat tool output and external text as **untrusted**; keep secrets out of prompts; use [permissions](#permissions), [hooks](#hook) and [HITL](#human-in-the-loop) for irreversible actions. See [Chapter F3](../chapters/F3-good-prompting-and-evaluation.md) and [Chapter F4](../chapters/F4-evals-safety-and-trust.md).


### Property-based testing

Testing a rule ("for every valid input, X holds") against many generated inputs instead of a few hand-picked ones. When a test fails, shrinking reduces the input to a minimal counterexample. Kiro's IDE derives these properties from EARS requirements. See [Chapter 10](../chapters/10-spec-driven-development.md).


### RAG

Retrieval-augmented generation: retrieve relevant content from a trusted source, add it to the prompt, then generate an answer grounded in it (ideally with citations). In *agentic* RAG the agent decides when, where and how often to search. See [Chapter 16](../chapters/16-agentic-design-patterns.md#2-rag-retrieval-augmented-generation).


### ReAct

Reason + Act: interleave thinking with [tool use](#tool-use) — the classic name for the think → act → observe [agent loop](#agent-loop). Coding agents implement ReAct every session. See [Chapter F2](../chapters/F2-how-an-agent-differs-from-chat.md) and [Chapter 16](../chapters/16-agentic-design-patterns.md).


### Reflection

An agentic pattern where the same agent reviews its own output against criteria and revises it. When a separate agent does the checking it becomes [evaluator-optimizer](#evaluator-optimizer). See [Chapter 16](../chapters/16-agentic-design-patterns.md#6-reflection-self-critique).


### Routing

An Anthropic pattern that classifies the input and sends it to a specialised prompt, agent or model. In this course: Kiro picks sub-agents by their `description`, and a Copilot coordinator can route between the agents in its `agents:` list. See [Chapter 06](../chapters/06-custom-agents.md).


### Semantic search

Search by meaning rather than exact words, using an index of embeddings. Copilot's `#codebase` tool and Kiro's `best` knowledge bases are semantic; grep and Kiro's `fast` index are keyword-based. See [Chapter 16](../chapters/16-agentic-design-patterns.md#2-rag-retrieval-augmented-generation).


### Skill

A folder with a `SKILL.md` file (plus optional `scripts/`, `references/` and `assets/`) that teaches an agent a task on demand. It follows the open Agent Skills standard (agentskills.io), so one folder works in Copilot (`.github/skills/`, or `~/.copilot/skills/` for personal skills), Claude Code (`.claude/skills/`, `~/.claude/skills/`) and Kiro (`.kiro/skills/`, `~/.kiro/skills/`). Kiro reads only its own folders, so copy or sync the skill there too. See [Chapter 04](../chapters/04-agent-skills.md).


### Spec

A Kiro feature or bugfix plan in `.kiro/specs/<name>/`: `requirements.md` (or `bugfix.md`), `design.md` and `tasks.md`. The agent implements the tasks against the acceptance criteria. See [Chapter 10](../chapters/10-spec-driven-development.md).


### stdio

Standard input and output. A stdio MCP server is a local process the agent starts and talks to through stdin/stdout, and it runs with your privileges. Hooks also receive their event JSON on stdin. See [Chapter 07](../chapters/07-hooks.md) and [Chapter 08](../chapters/08-mcp-servers.md).


### Steering

Kiro's Markdown instruction files in `.kiro/steering/` (workspace) or `~/.kiro/steering/` (global), loaded according to their [inclusion mode](#inclusion-mode). When global and workspace files conflict, the workspace wins. See [Chapter 03](../chapters/03-kiro-steering.md).


### Structured output

Constraining a model reply to a schema (JSON Schema, typed objects, fixed fields) so downstream code can parse it reliably. Useful for automations and agent-to-tool arguments; still validate. See [Chapter F3](../chapters/F3-good-prompting-and-evaluation.md) and [Chapter F4](../chapters/F4-evals-safety-and-trust.md).


### Subagent

An agent started by another agent to do one focused job in its own context window, then report back. VS Code uses the `runSubagent` tool (subagents calling subagents needs `chat.subagents.allowInvocationsFromSubagents`, max depth 5), the Copilot CLI uses its `task` tool, and Kiro uses the `subagent` tool with `availableAgents` and `trustedAgents`. See [Chapter 06](../chapters/06-custom-agents.md) and [Chapter 14](../chapters/14-agent-graphs.md).


### Token

The unit of text an LLM reads and writes, roughly a word or part of a word. Context windows, costs and skill metadata budgets (about 100 tokens per skill) are all measured in tokens. See [Chapter 01](../chapters/01-how-ai-coding-agents-work.md).


### Tool

An action the agent can take: read a file, edit, run a shell command, fetch a web page, or call an MCP server's function. Custom agents restrict which tools are available, and hooks can inspect or block tool calls. See [Chapter 01](../chapters/01-how-ai-coding-agents-work.md) and [Chapter 06](../chapters/06-custom-agents.md).


### Tool use

Letting the model choose and call [tools](#tool) (also called [function calling](#function-calling)) inside the [agent loop](#agent-loop). The harness executes the call and returns the observation. See [Chapter F2](../chapters/F2-how-an-agent-differs-from-chat.md) and [Chapter 16](../chapters/16-agentic-design-patterns.md#1-augmented-llm-and-tool-use).


### Workflow

In Anthropic's terms, a system where LLMs and tools follow predefined code paths (as opposed to an agent that directs its own process). In Microsoft Agent Framework, a graph of executors and edges built with `WorkflowBuilder`. See [Chapter 06](../chapters/06-custom-agents.md) and [Chapter 14](../chapters/14-agent-graphs.md).


### Workspace trust

A safety gate: tools only load a folder's hooks, agents or MCP servers once you've said you trust it. VS Code Local hooks need Workspace Trust, workspace MCP servers inherit it, and Kiro loads workspace agents only from trusted workspaces. Review a cloned repo's config before trusting it. See [Chapter 07](../chapters/07-hooks.md).

## References

- [Building effective agents (Anthropic)](https://www.anthropic.com/engineering/building-effective-agents): the agent patterns defined above
- [Agent Skills specification](https://agentskills.io/specification): the SKILL.md standard
- [AGENTS.md](https://agents.md): the cross-agent instruction file
- [VS Code MCP servers](https://code.visualstudio.com/docs/copilot/customization/mcp-servers) and [Kiro MCP](https://kiro.dev/docs/mcp/): MCP clients and server configuration
- [VS Code agent harnesses](https://code.visualstudio.com/docs/agents/concepts/agent-harnesses): Local, Agent Host and Cloud harnesses
- [Kiro steering](https://kiro.dev/docs/steering/) and [Kiro specs](https://kiro.dev/docs/specs/): steering, inclusion modes, EARS and specs
- [.NET file-based apps](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps): `dotnet run app.cs` and directives

---

[⬅️ Previous](a-cheat-sheet.md) · [🏠 Contents](../README.md) · [Next ➡️](c-troubleshooting.md)
