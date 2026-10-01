# Chapter 16: Agentic design patterns

> **Level:** 🔴 Advanced · **Time:** ~60 min · **Applies to:** GitHub Copilot · Kiro · Microsoft Agent Framework (C#)
>
> **Prerequisites:** [Chapter 06](06-custom-agents.md), [Chapter 08](08-mcp-servers.md), [Chapter 13](13-loops.md), [Chapter 14](14-agent-graphs.md), [Chapter 15](15-goals.md)
>
> **Stage:** 🔴 Master ([stage guide](../stages/master/README.md)) — optional behind Practitioner **core complete** (Ch 02–05).

You've met most of these patterns already, scattered across the course: a reviewer loop in one chapter, a fan-out in another, retrieval hidden inside MCP. This chapter lays them all out on one table. Each pattern gets a name, a picture, when to use it, how to build it in Copilot and Kiro, and links back to the sections where you built it.

## 🎯 What you will learn

- You will be able to name the core agentic design patterns and recognise their aliases across Anthropic, Andrew Ng and Microsoft (for example, evaluator-optimizer = maker-checker = reflection loop).
- You will be able to explain **RAG (retrieval-augmented generation)**, the difference between classic and *agentic* RAG, and build a retrieval agent in both Copilot and Kiro.
- You will be able to pick a pattern from a problem description, using a decision table.
- You will be able to map every pattern to concrete Copilot and Kiro features and to the example files in this repo.
- You will be able to combine patterns safely: always with an exit, a guardrail and a human checkpoint.

## 💡 Why it's important

Without shared names, every design conversation starts from scratch: "can we have one agent check the other one, but only three times, and then ask me?" With patterns, that's just "[evaluator-optimizer](../appendices/b-glossary.md#evaluator-optimizer) with a cap of 3 and a [human-in-the-loop](../appendices/b-glossary.md#human-in-the-loop) fallback". Everyone knows the shape, the risks and how to build it.

Patterns also stop you over-building. Most problems need one well-prompted agent with good retrieval, not an [agent swarm](../appendices/b-glossary.md#agent-swarm). Prefer a **deliberate graph** (pipeline or [DAG](../appendices/b-glossary.md#dag) with exits, [guardrails](../appendices/b-glossary.md#guardrail) and [HITL](../appendices/b-glossary.md#human-in-the-loop)) over loosely chatting agents. Knowing the catalogue lets you pick the *smallest* pattern that solves the problem, and recognise when you actually need the bigger one.

## 📖 Content

### What it is

An **agentic design pattern** is a reusable shape for arranging models, tools, context and people to solve a class of problem. Three sources gave us most of the vocabulary:

| Source | What it contributes |
|---|---|
| Anthropic, [Building effective agents](https://www.anthropic.com/engineering/building-effective-agents) | *Workflows* (predefined paths) vs *agents* (the model directs itself); the augmented LLM plus six patterns ([Chapter 06](06-custom-agents.md#anthropics-agent-patterns)) |
| Andrew Ng, [Agentic design patterns](https://www.deeplearning.ai/the-batch/agentic-design-patterns-part-2-reflection/) (DeepLearning.AI) | Four patterns: **reflection**, **tool use**, **planning** and **multi-agent collaboration** |
| Microsoft, [AI agent orchestration patterns](https://learn.microsoft.com/en-us/azure/architecture/ai-ml/guide/ai-agent-design-patterns) | Multi-agent orchestrations: **sequential**, **concurrent**, **group chat** (including **maker-checker**), **handoff** and **magentic**, plus guidance on human participation |

The same idea often has several names. Here's a translation table:

| This course calls it | Also known as |
|---|---|
| Prompt chaining | Sequential orchestration, pipeline |
| Routing | Handoff orchestration, triage, dispatch, delegation |
| Parallelization (sectioning) | Fan-out / fan-in, concurrent orchestration, scatter-gather |
| Parallelization (voting) | Ensemble, multi-agent debate (a form of group chat) |
| Orchestrator-workers | Supervisor; magentic orchestration when the manager also keeps a plan and progress ledger |
| Evaluator-optimizer | Maker-checker, generator-verifier, critic loop, reflection loop, planner–critic (with planning) |
| Tool use / agent loop | Function calling, ReAct (reason + act) |
| Autonomous agent | Goal loop, autopilot |

Microsoft's orchestration guide lists these aliases itself: for example, it says maker-checker loops "are also known as evaluator-optimizer, generator-verifier, critic loops, or reflection loops", and that handoff is also known as routing, triage, transfer, dispatch or delegation.

#### The pattern map

```mermaid
flowchart TB
    subgraph B["Building blocks"]
        AL[Augmented LLM] --- TU[Tool use] --- RAG[RAG] --- MEM[Memory]
    end
    subgraph S["Single-agent workflows"]
        PC[Prompt chaining] --- RT[Routing] --- PL[Planning] --- RF[Reflection]
    end
    subgraph M["Multi-agent"]
        FO[Fan-out / fan-in] --- OW[Orchestrator-workers] --- EO[Evaluator-optimizer] --- GC[Group chat]
    end
    subgraph A["Autonomy"]
        AA[Autonomous agent / goal loop]
    end
    subgraph C["Control (wrap every pattern)"]
        HITL[Human-in-the-loop] --- GR[Guardrails]
    end
    B --> S --> M --> A
    C -.-> S
    C -.-> M
    C -.-> A
```

Read it bottom-up: every pattern is built from the building blocks, and every pattern should be wrapped in the controls.

> 💡 **Tip:** the Copilot and Kiro mappings in this chapter are **this course's suggestions**. Anthropic, Andrew Ng and Microsoft describe the patterns; GitHub and Kiro document the features. Matching one to the other is our job.

### Where it lives

Patterns aren't files, but every pattern in this chapter is built from files you already have:

| Pattern | Copilot files | Kiro files | Code level |
|---|---|---|---|
| RAG | [docs-researcher.agent.md](../examples/starter-repo/.github/agents/docs-researcher.agent.md), [.vscode/mcp.json](../examples/starter-repo/.vscode/mcp.json) | [docs-researcher.json](../examples/starter-repo/.kiro/agents/docs-researcher.json), [.kiro/settings/mcp.json](../examples/starter-repo/.kiro/settings/mcp.json) | — |
| Prompt chaining / planning | [planner](../examples/starter-repo/.github/agents/planner.agent.md) → [implementer](../examples/starter-repo/.github/agents/implementer.agent.md) handoffs | [.kiro/specs/todo-due-dates/](../examples/starter-repo/.kiro/specs/todo-due-dates/requirements.md) | `AddEdge(a, b)` |
| Orchestrator-workers | [feature-builder.agent.md](../examples/starter-repo/.github/agents/feature-builder.agent.md) | [feature-builder.json](../examples/starter-repo/.kiro/agents/feature-builder.json) | — |
| Evaluator-optimizer | [reviewer.agent.md](../examples/starter-repo/.github/agents/reviewer.agent.md) | [reviewer.json](../examples/starter-repo/.kiro/agents/reviewer.json) | [review-loop.cs](../examples/graphs/review-loop.cs) |
| Guardrails | [.github/hooks/guardrails.json](../examples/starter-repo/.github/hooks/guardrails.json) | [.kiro/hooks/guardrails.json](../examples/starter-repo/.kiro/hooks/guardrails.json) | — |
| Human-in-the-loop | handoffs with `send: false` | spec approval gates | — |
| Autonomous agent | [implement-story.cs](../examples/automations/implement-story.cs) with `--agent copilot` | [implement-story.cs](../examples/automations/implement-story.cs) with `--agent kiro` | — |

Knowledge bases built by Kiro's `/knowledge` command live outside the repo, in your user data folder:

| OS | Kiro CLI knowledge bases |
|---|---|
| Windows | `%LOCALAPPDATA%\kiro-cli\knowledge_bases\` |
| macOS | `~/Library/Application Support/kiro-cli/knowledge_bases/` |
| Linux | `~/.local/share/kiro-cli/knowledge_bases/` |

Copilot's semantic index for `#codebase` is managed for you: for GitHub-hosted repos GitHub builds it remotely, and for other folders VS Code builds it locally. There's no folder to manage.

### The pattern catalogue

Every card uses the same layout: **the problem**, **how it works**, **use it when / avoid it when**, **Copilot**, **Kiro**, and **in this course** (links back to where you built it).

#### 1. Augmented LLM and tool use

**Problem:** a bare model only knows its training data and can't act.
**How it works:** give the model [tools](../appendices/b-glossary.md#tool) (read, edit, run, search, MCP) and let it call them in the [agent loop](../appendices/b-glossary.md#agent-loop). Andrew Ng calls this **[tool use](../appendices/b-glossary.md#tool-use)**; APIs often say **[function calling](../appendices/b-glossary.md#function-calling)**; the interleaved reason-and-act style is **[ReAct](../appendices/b-glossary.md#react)**. Anthropic calls the result the **augmented LLM**.

- **Use it when:** always. Every other pattern is built on it.
- **Avoid:** hundreds of tools. Each tool description costs context, and VS Code caps a request at 128 tools.
- **Copilot:** built-in tools plus MCP servers; restrict with `tools:` in an agent.
- **Kiro:** built-in tools plus MCP servers; restrict with `tools`, `allowedTools` and `permissions`.
- **In this course:** [the agent loop](01-how-ai-coding-agents-work.md#the-agent-loop), [the augmented LLM](06-custom-agents.md#0-the-augmented-llm-building-block), [MCP servers](08-mcp-servers.md#what-it-is), [keeping tool counts sane](08-mcp-servers.md#keeping-tool-counts-sane).

#### 2. RAG (retrieval-augmented generation)

**Problem:** the model doesn't know *your* architecture decisions, *today's* .NET docs, or the code it hasn't opened, so it guesses.
**How it works:** [RAG](../appendices/b-glossary.md#rag) means that before (or while) generating, you **retrieve** relevant content from a source you trust, **augment** the prompt with it, then **generate** an answer grounded in that content. The term comes from a [2020 research paper](https://arxiv.org/abs/2005.11401). Microsoft's [Azure AI Search overview](https://learn.microsoft.com/en-us/azure/search/retrieval-augmented-generation-overview) describes RAG as a pattern that grounds LLM responses in your own content. Under the hood, [semantic search](../appendices/b-glossary.md#semantic-search) often uses [embeddings](../appendices/b-glossary.md#embedding) (vectors of meaning); Copilot and Kiro build those indexes for you — you do not train them in this course.

```mermaid
flowchart LR
    Q[Question] --> R[Retrieve<br/>search docs, code, web] --> A[Augment<br/>add the best chunks to the prompt] --> G[Generate<br/>answer + citations]
```

**Classic vs agentic RAG.** In classic RAG, a fixed pipeline always runs one search and then calls the model. In **agentic RAG**, the agent itself decides *whether* to search, *which* source to use, and *how many* searches it needs, going back for more when the first results aren't enough. Microsoft's [agentic RAG guide](https://learn.microsoft.com/en-us/azure/architecture/ai-ml/guide/rag/rag-agentic) draws exactly this line. Coding agents are agentic RAG out of the box: they grep, search semantically, read files and query MCP servers until they have enough context.

**Where retrieval already hides in this course.** RAG is a spectrum of *how much* you load and *when*:

| How content reaches the model | Example | Chapter |
|---|---|---|
| Always loaded | `copilot-instructions.md`, `inclusion: always` steering | [02](02-instruction-files.md), [03](03-kiro-steering.md#the-four-inclusion-modes) |
| Loaded when relevant (whole document) | skills, `auto` steering, description-only instructions | [04](04-agent-skills.md#progressive-disclosure), [05](05-instructions-vs-skills.md#the-decision-flowchart) |
| Live file pulled into context | `#[[file:src/TodoApi/Program.cs]]` in steering | [03](03-kiro-steering.md#live-file-references) |
| **Searched and chunked (RAG proper)** | `#codebase` semantic search, Kiro knowledge bases, Microsoft Learn MCP | this chapter, [08](08-mcp-servers.md) |

**Copilot:**
- **[Semantic](../appendices/b-glossary.md#semantic-search) code search:** the `#codebase` tool finds code by meaning rather than exact keywords. It needs a workspace index, which Copilot builds and maintains automatically (run **Build Codebase semantic index** from the Command Palette to force it). Agents use it by themselves when it helps; you only type `#codebase` to force it.
- **Other repos:** `#githubRepo` searches a GitHub repository semantically, and `#githubTextSearch` searches a repo or org for text.
- **External docs:** MCP servers such as Microsoft Learn (`https://learn.microsoft.com/api/mcp`).
- **Keep it clean:** `.gitignore`, `files.exclude` and `search.exclude` keep build output out of search results. Noise costs context.

**Kiro:**
- **[Knowledge-base](../appendices/b-glossary.md#knowledge-base) resources in an agent:** a `resources` entry with `"type": "knowledgeBase"` points at a folder to index. Fields: `type`, `source` (a `file://` path), `name` (required); `description`, `indexType` (`best`, the default, or `fast`) and `autoUpdate` (re-index when the agent spawns, default `false`). This is part of the IDE 1.0 / CLI 3.0 config format, and the starter repo's agent also passes `kiro-cli agent validate` on CLI 2.24.1.
- **The `/knowledge` command (CLI, experimental):** switch it on with `kiro-cli settings chat.enableKnowledge true`, then `/knowledge add --name project-docs --path ./docs --index-type Best`. **Fast** is lexical (BM25): quick and keyword-based, good for logs, configs and big codebases. **Best** is semantic (the `all-minilm-l6-v2` model): slower to index, but it understands meaning, which makes it good for documentation. Each agent keeps its own isolated knowledge base.
- **External docs:** the same MCP servers, in `.kiro/settings/mcp.json`.
- **In the IDE:** `#codebase` indexes all workspace roots ([Chapter 11](11-where-files-live-and-sharing.md#using-it-in-a-vs-code-workspace)).

- **Use it when:** answers depend on facts that change, are private, or are too big to load up front (docs, ADRs, runbooks, large codebases).
- **Avoid it when:** the knowledge is small and always relevant. Put it in steering or instructions. Also avoid dumping whole folders into the index: retrieved noise crowds out the good chunks.
- **In this course:** [MCP servers](08-mcp-servers.md#configuring-it-tool-by-tool), [live file references](03-kiro-steering.md#live-file-references), and the worked example below.

> ⚠️ **Watch out:** retrieval isn't truth. A stale ADR retrieved with confidence is still wrong. Keep sources current (`autoUpdate: true`, re-index after big changes), and make the agent **cite its sources** so a human can check them.

#### 3. Prompt chaining (sequential)

**Problem:** a task has fixed stages, and each needs the previous stage's output.
**How it works:** step 1 → (optional gate) → step 2 → step 3. A gate is a check between steps (a test run, a human approval).

- **Use it when:** the stages are known in advance: plan → implement → review, or requirements → design → tasks.
- **Avoid it when:** the steps depend on what you discover. Use orchestrator-workers instead.
- **Copilot:** a `handoffs` chain Planner → Implementer → Reviewer.
- **Kiro:** spec phases, a sub-agent DAG, or `/agent swap` between planner, implementer and reviewer.
- **In this course:** [prompt chaining](06-custom-agents.md#1-prompt-chaining), [spec-driven development](10-spec-driven-development.md#what-it-is), [topologies](14-agent-graphs.md#topologies).

#### 4. Routing (handoff)

**Problem:** requests come in different kinds (bug, docs question, security review) and one prompt can't handle them all well.
**How it works:** classify the request, then send it to a specialised agent or model.

- **Use it when:** the categories are distinct and each benefits from a different prompt, tool set or model.
- **Avoid it when:** the categories overlap heavily. You'll misroute and bounce between agents.
- **Copilot:** a coordinator with an `agents:` allow-list; a `model` per agent.
- **Kiro:** sub-agents are picked automatically by their `description`, so write descriptions that say *when* to use each one; a `model` per agent.
- **In this course:** [routing](06-custom-agents.md#2-routing). The `docs-researcher` agents in this chapter are a natural routing target for "why?" and "which API?" questions.

#### 5. Planning (plan-then-execute)

**Problem:** jumping straight into edits on a big task produces thrash and rework.
**How it works:** first produce an explicit plan (steps, files, tests), get it approved, then execute it step by step. Andrew Ng lists **[planning](../appendices/b-glossary.md#planning)** as one of his four patterns. Microsoft's magentic orchestration adds a manager that keeps the plan and a progress ledger up to date as it goes. When a separate reviewer critiques the plan or the result before you accept it, call the pairing **[planner–critic](../appendices/b-glossary.md#planner-critic)** (planning plus [evaluator-optimizer](../appendices/b-glossary.md#evaluator-optimizer)).

- **Use it when:** the change touches several files, or you want a human to agree on the approach first.
- **Avoid it when:** it's a one-line fix. A plan costs more than the change.
- **Copilot:** plan mode (`copilot --plan`, or `--plan --mode autopilot` to plan and then run); the [Planner](../examples/starter-repo/.github/agents/planner.agent.md) custom agent.
- **Kiro:** the built-in read-only Plan agent (`Shift+Tab` or `/plan`); specs, where `tasks.md` *is* the plan; the [planner](../examples/starter-repo/.kiro/agents/planner.json) custom agent.
- **In this course:** [the spec walkthrough](10-spec-driven-development.md#example-1-walking-through-todo-due-dates), [spec-style development with Copilot](10-spec-driven-development.md#sidebar-spec-style-development-with-github-copilot).

#### 6. Reflection (self-critique)

**Problem:** first drafts have mistakes the model could spot if it looked again.
**How it works:** in [reflection](../appendices/b-glossary.md#reflection), the *same* agent reviews its own output against criteria and revises it. Andrew Ng's first pattern. When a *second*, separate agent does the checking, it becomes evaluator-optimizer (pattern 9).

- **Use it when:** you want a cheap quality boost: "before you finish, re-read the diff against AGENTS.md and fix anything that breaks a rule".
- **Avoid it when:** the stakes are high. A model grading its own homework misses its own blind spots, so use a separate reviewer, or better, a test.
- **Copilot / Kiro:** a line in the agent prompt or instructions; a Kiro `Stop` hook agent action that asks it to check (the starter repo's "Run tests before finishing" hook is this pattern).
- **In this course:** [the Kiro hook format](07-hooks.md#the-kiro-format).

#### 7. Parallelization: fan-out / fan-in and voting

**Problem:** independent pieces of work run one after another, or one opinion isn't enough.
**How it works:** two flavours. **Sectioning (fan-out / fan-in):** split the work into independent parts, run them at the same time, then merge. **Voting:** run the *same* task several times (or with several agents) and compare or combine the answers.

```mermaid
flowchart LR
    T[Task] --> A[Worker A] & B[Worker B] & C[Worker C] --> M[Merge / vote]
```

- **Use it when:** subtasks really are independent (research three libraries, review three packages), or you want confidence (two reviewers must agree on a security finding).
- **Avoid it when:** workers need each other's results. Also watch the cost: *N* workers cost roughly *N* times as much.
- **Copilot:** CLI `/fleet` (an orchestrator splits the work across parallel subagents); "use two subagents to review…" in VS Code.
- **Kiro:** parallel sub-agents and DAG pipelines; spec "Run all" executes tasks in waves (tasks in a wave run at the same time); Kiro Crew's Fan-out workflow.
- **Code level:** Agent Framework's `AddFanOutEdge` and `AddFanInBarrierEdge`, or the concurrent orchestration.
- **In this course:** [parallelization](06-custom-agents.md#3-parallelization), [Kiro sub-agent graphs](14-agent-graphs.md#kiro-sub-agent-graphs), [Copilot fleets](14-agent-graphs.md#copilot-handoffs-subagents-and-fleets), [research ×3 → implement → review](14-agent-graphs.md#putting-it-together-research-3--implement--review-loop).

#### 8. Orchestrator-workers (supervisor, magentic)

**Problem:** you can't know the subtasks until you've looked at the problem (a multi-file change, an incident).
**How it works:** an orchestrator decides the subtasks *at run time*, delegates them to workers, and combines the results. Microsoft's **magentic** variant gives the manager a task-and-progress ledger and lets it add or drop workers as the picture becomes clearer.

- **Use it when:** the work is open-ended but decomposable.
- **Avoid it when:** a fixed chain would do. Orchestrators add cost and are harder to debug.
- **Copilot:** [Feature Builder](../examples/starter-repo/.github/agents/feature-builder.agent.md) (`agents:` allow-list plus the `agent` tool), `/fleet`.
- **Kiro:** [feature-builder.json](../examples/starter-repo/.kiro/agents/feature-builder.json) (the `subagent` tool plus `availableAgents` / `trustedAgents`); Kiro Crew's conductor.
- **In this course:** [orchestrator-workers](06-custom-agents.md#4-orchestrator-workers), [agent graphs](14-agent-graphs.md#topologies).

#### 9. Evaluator-optimizer (maker-checker)

**Problem:** quality matters, and you can write down what "good" means.
**How it works:** a generator (maker) produces a draft; an evaluator (checker) checks it against clear criteria and sends back feedback; repeat until it passes **or a cap is hit**.

```mermaid
flowchart LR
    G[Maker] -->|draft| E{Checker}
    E -->|feedback| G
    E -->|passes| Out([Accept])
    E -->|cap reached| H([Escalate to a human])
```

Microsoft's guidance adds two rules worth copying: the checker needs **clear acceptance criteria** so its pass/fail decisions are consistent, and you need an **iteration cap with a fallback** (escalate to a human, or return the best result with a warning).

- **Use it when:** you have criteria a checker can apply: tests, a checklist, a style guide, a length limit.
- **Avoid it when:** the criteria are vague ("make it better"). The loop will wander or oscillate.
- **Copilot:** the Reviewer → Implementer handoff; Feature Builder's 3-round review loop; a `Stop`/`agentStop` hook returning `decision: "block"` (capped at 8 consecutive blocks).
- **Kiro:** a sub-agent review loop (`trigger` text such as `NEEDS_CHANGES`, `max_iterations` 1–10); a `Stop` hook with `decision: block`.
- **Code level:** a conditional back-edge in Agent Framework, exactly what [review-loop.cs](../examples/graphs/review-loop.cs) does:

```csharp
var workflow = new WorkflowBuilder(writer)
    .AddEdge(writer, reviewer)
    .AddEdge<Review>(reviewer, writer, condition: r => r is { Approved: false })   // loop back
    .AddEdge<Review>(reviewer, publisher, condition: r => r is { Approved: true }) // exit
    .WithOutputFrom(publisher)
    .Build();
```

- **In this course:** [evaluator-optimizer](06-custom-agents.md#5-evaluator-optimizer), [the reviewer loop in Kiro](13-loops.md#example-1-the-reviewer-loop-in-kiro) and [in Copilot](13-loops.md#example-2-the-reviewer-loop-in-copilot), [a Stop hook that blocks until tests pass](13-loops.md#example-3-a-stop-hook-that-blocks-until-tests-pass), [Agent Framework in C#](14-agent-graphs.md#code-level-microsoft-agent-framework-in-c).

#### 10. Group chat (debate)

**Problem:** you want several perspectives to argue a decision out, such as an architect, a security reviewer and a tester.
**How it works:** in a [group chat](../appendices/b-glossary.md#group-chat), agents take turns in one shared conversation, steered by a manager. Microsoft notes that the agents are typically read-only here, and that the shared thread makes the discussion transparent and auditable. [Maker-checker](../appendices/b-glossary.md#maker-checker) is a strict, turn-based special case.

- **Use it when:** you want a debate or brainstorm, with a human watching or joining in.
- **Avoid it when:** the task needs edits. Keep group-chat agents read-only, and hand the decision to one implementer.
- **Copilot / Kiro:** neither has a dedicated "group chat" feature. The closest you can get is asking an orchestrator to consult several read-only reviewer subagents and summarise where they disagree.
- **Code level:** Agent Framework has group-chat and magentic orchestrations built in.

> 💡 **Tip:** when the agents in a multi-agent pattern belong to *different teams or vendors*, the pattern doesn't change, but the wiring does: the workers sit behind [A2A](09-agent-protocols.md) endpoints instead of being local sub-agents.

#### 11. Autonomous agent (goal loop)

**Problem:** an open-ended outcome whose path you can't script.
**How it works:** give the agent a goal, verifiable acceptance criteria and a budget; it loops (act → observe → check) until the criteria pass or the budget runs out.

- **Use it when:** you can *verify* success automatically (tests pass, build green, report written).
- **Avoid it when:** success is a matter of taste, or the actions can't be undone.
- **Copilot:** autopilot and `/goal` (an alias for `/autopilot`, with `--max-ai-credits`); always set `--max-autopilot-continues`.
- **Kiro:** `/goal` (default 5 iterations, `--max N` to change it); automations on Kiro Web.
- **In this course:** [autonomous agent](06-custom-agents.md#6-autonomous-agent), [writing a goal an agent can verify](15-goals.md#writing-a-goal-an-agent-can-verify), [backing a goal with hooks](15-goals.md#example-3-backing-a-goal-with-hooks), [automations](12-automations.md#job-3-implement-a-gitlab-user-story-end-to-end).

#### 12. Human-in-the-loop

**Problem:** some decisions are too important, too ambiguous or too irreversible for an agent alone.
**How it works:** put explicit checkpoints where a person approves, edits or answers before the agent continues. Microsoft's guide suggests deciding which points *need* input, whether it's optional or mandatory, and scoping approval to **sensitive tool calls** so low-risk work flows freely.

- **Use it when:** always, at the boundaries: before merging, before destructive commands, when requirements are unclear.
- **Copilot:** handoffs with `send: false` (the next prompt is pre-filled, and you review it before sending); a `preToolUse` hook returning `permissionDecision: "ask"` (the cloud agent treats `ask` as deny); draft pull requests.
- **Kiro:** spec approval gates between requirements, design and tasks (Quick Spec skips them); `permissions` rules with `effect: ask`; draft MRs from automations.
- **Asking instead of guessing:** the [implement-story prompt](../examples/automations/prompts/implement-story.md) tells the agent to write `AI_QUESTIONS.md` and stop, and the script posts the questions to the issue.
- **In this course:** [the guardrails checklist](12-automations.md#guardrails-checklist), [Job 3](12-automations.md#job-3-implement-a-gitlab-user-story-end-to-end).

#### 13. Guardrails

**Problem:** a prompt rule is a *request*; some rules must be *guaranteed*.
**How it works:** a [guardrail](../appendices/b-glossary.md#guardrail) is deterministic code that checks every action (before or after it runs) and blocks or fixes what breaks the rules. The model can't talk its way past it.

- **Use it when:** anything destructive, security-sensitive or mandatory (formatting, tests, secrets).
- **Copilot:** hooks in `.github/hooks/*.json` (`preToolUse` deny, exit code 2 = deny), `--deny-tool` in the CLI.
- **Kiro:** hooks in `.kiro/hooks/*.json` (exit code 2 blocks `PreToolUse`), `permissions` with `effect: deny`.
- **In this course:** [guard.cs](../examples/starter-repo/scripts/hooks/guard.cs) / [guard.py](../examples/starter-repo/scripts/hooks/guard.py), [the Copilot hook format](07-hooks.md#the-copilot-format-cli-cloud-agent-agent-host), [hook security](07-hooks.md#security-hooks-run-on-your-machine).

#### 14. Memory

**Problem:** every session starts from zero, so the agent relearns the same lessons.
**How it works:** *short-term* memory is the conversation in the [context window](../appendices/b-glossary.md#context-window). *Long-term* memory is anything that persists and gets retrieved later.

- **Copilot:** instruction files and `AGENTS.md` are team memory you edit on purpose. The CLI has an `--enable-memory` flag for prompt mode (off by default).
- **Kiro:** steering and `AGENTS.md`; `/knowledge` bases persist across sessions and CLI restarts; Kiro Crew is described as a persistent, self-learning agent runtime.
- **Rule of thumb:** when you correct an agent twice for the same thing, write the lesson into steering or instructions. That's memory you control and can review in a pull request.

### Choosing a pattern

Start at the top and stop at the first "yes". This follows Anthropic's first principle: use the simplest thing that works.

| If your problem is… | Start with | Add if needed |
|---|---|---|
| "It doesn't know our stuff" | **RAG** (docs + MCP) | Memory (write lessons into steering) |
| "Always the same steps" | **Prompt chaining** | A gate (tests or approval) between steps |
| "Different kinds of request" | **Routing** | A model per route |
| "Big change, risky to wing it" | **Planning** | Human approval of the plan |
| "Quality must meet a checklist" | **Evaluator-optimizer** | A cap and a human fallback |
| "Independent chunks, want speed" | **Fan-out / fan-in** | Voting for confidence |
| "Can't know the subtasks up front" | **Orchestrator-workers** | Magentic-style plan ledger |
| "Open-ended, but verifiable" | **Autonomous agent (goal)** | Guardrail hooks + budget |
| "Must never happen" | **Guardrails** (hooks, permissions) | Always |

### Composing patterns

Real systems combine patterns. The evergreening job from [Chapter 12](12-automations.md#job-2-weekly-evergreening) is a good example:

```mermaid
flowchart LR
    S([Schedule]) --> RAG1["RAG: dependency-age-check skill<br/>+ registry lookups"]
    RAG1 --> PL[Planning: patch/minor only;<br/>UPGRADE_PLAN.md for majors]
    PL --> EO{"Evaluator: dotnet test<br/>after each upgrade"}
    EO -->|fails| RV[Revert that upgrade]
    RV --> PL
    EO -->|passes| GR["Guardrail: AI_VERIFY<br/>before push"]
    GR --> H([Human: review the draft MR])
```

The capstone ([Chapter 17](17-capstone.md)) stacks almost every pattern: RAG (Microsoft Learn MCP), planning (the spec), prompt chaining (tasks), evaluator-optimizer (the reviewer), fan-out (the graph), an autonomous goal, guardrail hooks and human review.

> ⚠️ **Watch out:** every loop needs an exit, every autonomous step needs a guardrail, and every system needs a human checkpoint before anything irreversible. Patterns without those three are how agents run up bills, or run `rm -rf`.

### Using it in a single repo

Commit the pattern "parts" (agents, hooks, skills, specs, MCP config) so everyone gets the same behaviour. The starter repo does this: for example, the planner/implementer/reviewer chain and the guard hooks work the same for anyone who clones it. Keep indexes out of Git: Copilot manages its semantic index for you, and Kiro's `/knowledge` bases live in your user data folder (see [Where it lives](#where-it-lives)).

### Using it in a VS Code workspace

Patterns work the same in a multi-root workspace; retrieval is where roots matter. Kiro's IDE `#codebase` indexes all roots, while Kiro `knowledgeBase` resources index only the `source` path you give them. Point each at the right root. Copilot's semantic index covers the workspace you have open. See [Chapter 11](11-where-files-live-and-sharing.md#using-it-in-a-vs-code-workspace).

### Sharing it across repos

A pattern you like becomes shareable once it's files: sync the agents, hooks and skills with the [sync script](../examples/sharing/sync-ai-config.cs) ([Chapter 11](11-where-files-live-and-sharing.md#example-1-syncing-a-shared-ai-config-repo)). For RAG, share the *configuration* (the agent file and the MCP config), not the index. Each machine builds its own.

### Worked examples

#### Example 1: a RAG "docs researcher" in both tools

The starter repo now has a small `docs/` folder: two architecture decision records ([0001](../examples/starter-repo/docs/adr/0001-in-memory-store.md), [0002](../examples/starter-repo/docs/adr/0002-minimal-apis.md)) and an [API guide](../examples/starter-repo/docs/api-guide.md). A docs-researcher agent answers "why?" questions from them, and "which .NET API?" questions from Microsoft Learn, always with citations.

**Kiro** ([docs-researcher.json](../examples/starter-repo/.kiro/agents/docs-researcher.json)): the knowledge base is declared in the agent, so it's indexed automatically when the agent starts.

```json
{
  "name": "docs-researcher",
  "tools": ["read", "knowledge", "@microsoft-learn"],
  "allowedTools": ["read", "knowledge", "@microsoft-learn"],
  "includeMcpJson": true,
  "resources": [
    "file://AGENTS.md",
    {
      "type": "knowledgeBase",
      "source": "file://./docs",
      "name": "ProjectDocs",
      "description": "Architecture decision records and the API guide for TodoApi",
      "indexType": "best",
      "autoUpdate": true
    }
  ]
}
```

(The `description` and `prompt` fields are left out here. The prompt tells it to search, cite every source, and say "I don't know" rather than guess.)

**Copilot** ([docs-researcher.agent.md](../examples/starter-repo/.github/agents/docs-researcher.agent.md)): retrieval comes from the built-in search tools (including semantic `#codebase`) and the Microsoft Learn MCP server from `.vscode/mcp.json`.

```markdown
---
name: Docs Researcher
description: Answers questions about this project and .NET by searching the project docs, the code and Microsoft Learn, then citing sources. Read-only.
tools: ['read', 'search', 'microsoft-learn/*']
---
```

Try the same question in both tools: *"Why don't we use EF Core, and what would we change if we needed persistence?"* A good answer cites `docs/adr/0001-in-memory-store.md` and mentions the `ITodoStore` interface the ADR suggests. It shouldn't invent a database the repo doesn't have.

| | Copilot | Kiro |
|---|---|---|
| Retrieval over the repo | Built-in search tools, semantic `#codebase` index (managed for you) | `knowledgeBase` resource (`best` = semantic, `fast` = BM25), `/knowledge` (experimental) |
| Retrieval over docs | Microsoft Learn MCP (`microsoft-learn/*` in `tools`) | Microsoft Learn MCP (`@microsoft-learn` in `tools`, `includeMcpJson`) |
| Keeping it fresh | Index updates automatically | `autoUpdate: true` re-indexes on spawn; `/knowledge update` |
| Read-only | `tools` has no `edit`/`execute` | `tools` has no `write`/`shell` |

#### Example 2: maker-checker with a human fallback

Take the reviewer loop you built in [Chapter 13](13-loops.md#example-1-the-reviewer-loop-in-kiro) and apply Microsoft's rule of "a cap *and* a fallback". The Feature Builder agents already do it in their prompts: *"Stop after 3 review rounds and ask the user for help."* That one sentence turns an open loop into three patterns working together: evaluator-optimizer (the loop), a cap (the exit) and human-in-the-loop (the fallback).

#### Example 3: spotting patterns in the wild

Name the patterns in each system (answers in the quiz style):

1. A scheduled job reads the oldest `ai-ready` issue, plans, implements, runs `dotnet test` and opens a draft MR. <details><summary>Show answer</summary>Autonomous agent + planning + evaluator (tests) + guardrail (verify before push) + human-in-the-loop (draft MR). This is [implement-story.cs](../examples/automations/implement-story.cs).</details>
2. Three sub-agents research three libraries at the same time; one agent picks the winner. <details><summary>Show answer</summary>Fan-out / fan-in (sectioning), then a single decision step.</details>
3. An agent answers "why is X built like this?" by searching ADRs and citing them. <details><summary>Show answer</summary>RAG (agentic, because the agent decides where and how often to search).</details>

### When to use it (and when not to)

Use patterns as a **vocabulary and a checklist**: name the shape, then check for its exit, its guardrail and its human checkpoint. Don't use them as a shopping list. Anthropic's advice is to start with the simplest solution (often a single well-prompted, well-retrieved agent) and add a pattern only when it measurably improves the result.

### Common pitfalls

| Pitfall | What happens | Fix |
|---|---|---|
| Pattern soup | Five agents where one would do; slow, costly, hard to debug | Start with one agent + RAG; add patterns one at a time |
| RAG noise | Build output and logs get retrieved and crowd out real answers | `.gitignore`, `files.exclude`, `search.exclude`; index only `docs/` |
| Stale knowledge | Confident answers from outdated docs | `autoUpdate: true`, re-index, date your ADRs, require citations |
| Loop without an exit | Oscillation, runaway cost | Cap every loop and define the fallback |
| Self-review only | The model misses its own blind spots | A separate checker, or better, a test |
| Voting everything | *N*× the cost for easy tasks | Vote only where a wrong answer is expensive |
| Mixed-up checker tokens | The loop never ends because it waits for the wrong word | Copilot's reviewer says `CHANGES REQUESTED`, Kiro's says `NEEDS_CHANGES`; keep each orchestrator in sync with its own reviewer |
| No human checkpoint | An agent merges or deletes something irreversible | Draft PRs/MRs, `ask` permissions, approval gates |

## 🛠️ Try it yourself

1. **Build the Kiro docs researcher.** In your copy of the starter repo, run `kiro-cli agent validate --path .kiro/agents/docs-researcher.json`, then `kiro-cli chat --agent docs-researcher`. Ask: *"Why don't we use MVC controllers?"* **Expected:** an answer that cites `docs/adr/0002-minimal-apis.md`.
2. **Build the Copilot version.** In VS Code, pick the **Docs Researcher** agent and ask the same question. Then ask *"Which .NET API should I use to fake the clock in tests?"* **Expected:** it uses Microsoft Learn and names `TimeProvider` / `FakeTimeProvider` with a learn.microsoft.com link.
3. **Break the retrieval.** Add a third ADR that contradicts ADR 0002 and ask again. **Expected:** a good agent points out the conflict instead of silently choosing one. That's why citations matter.
4. **Compose.** Ask your orchestrator (Feature Builder or feature-builder) to consult the docs researcher before planning a change. You've just combined routing, RAG, planning and evaluator-optimizer.

## 🧠 Quiz

**1. What's the difference between classic RAG and agentic RAG?**

<details><summary>Show answer</summary>

Classic RAG runs a fixed pipeline: one search, then generate. In agentic RAG the agent decides whether to search, which source to use and how many searches it needs. Coding agents that grep, search semantically and query MCP servers until they have enough context are agentic RAG.

</details>

**2. Evaluator-optimizer, maker-checker, reflection loop: same thing or different?**

<details><summary>Show answer</summary>

The same shape: a maker produces, a checker evaluates against criteria and sends feedback, and it repeats until it passes or hits a cap. Microsoft's orchestration guide lists these names as aliases. Strictly, "reflection" with a single agent reviewing itself is the lighter, same-agent version.

</details>

**3. Your team keeps asking the agent the same questions about why the code is built a certain way, and the answers are often invented. Which pattern and which features?**

<details><summary>Show answer</summary>

RAG. Write the decisions down as ADRs in `docs/`, then give a docs-researcher agent retrieval over them: a Kiro `knowledgeBase` resource (or `/knowledge`), or Copilot's search tools and semantic `#codebase` index. Require citations.

</details>

**4. What two things does Microsoft say every maker-checker loop needs?**

<details><summary>Show answer</summary>

Clear acceptance criteria (so the checker's pass/fail decisions are consistent) and an iteration cap with a defined fallback, such as escalating to a human or returning the best result with a warning.

</details>

**5. You need to review 12 NuGet packages for breaking changes as fast as possible. Which pattern, and what's the main cost to watch?**

<details><summary>Show answer</summary>

Fan-out / fan-in (parallelization by sectioning): one worker per package or group, then merge the findings. Copilot: `/fleet`; Kiro: parallel sub-agents. The cost is roughly *N* times a single run, so group packages rather than spawning 12 workers if budget matters.

</details>

## ✅ What you've learned

- The core agentic patterns and their aliases across Anthropic, Andrew Ng and Microsoft.
- RAG: retrieve, augment, generate. Coding agents are agentic RAG, and you can add sources with Kiro knowledge bases, Copilot's semantic index and MCP servers.
- How to pick a pattern with a "start simple" decision table.
- Where each pattern lives in Copilot, Kiro and Agent Framework, and in this repo's examples.
- How to compose patterns safely: every loop gets an exit, every autonomous step gets a guardrail, and every system gets a human checkpoint.

## 🔗 References

- [Building effective agents (Anthropic)](https://www.anthropic.com/engineering/building-effective-agents): workflows vs agents, the augmented LLM and six patterns
- [AI agent orchestration patterns (Microsoft Azure Architecture Center)](https://learn.microsoft.com/en-us/azure/architecture/ai-ml/guide/ai-agent-design-patterns): sequential, concurrent, group chat, maker-checker, handoff, magentic, human participation
- [Agentic Design Patterns Part 2: Reflection (DeepLearning.AI)](https://www.deeplearning.ai/the-batch/agentic-design-patterns-part-2-reflection/): Andrew Ng's four patterns: reflection, tool use, planning, multi-agent collaboration
- [Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks (arXiv)](https://arxiv.org/abs/2005.11401): the paper that coined RAG
- [RAG and generative AI (Azure AI Search)](https://learn.microsoft.com/en-us/azure/search/retrieval-augmented-generation-overview): what RAG is and why it's harder than it looks
- [Develop an agentic RAG solution (Azure Architecture Center)](https://learn.microsoft.com/en-us/azure/architecture/ai-ml/guide/rag/rag-agentic): classic vs agentic RAG
- [How Copilot understands your workspace (VS Code)](https://code.visualstudio.com/docs/copilot/reference/workspace-context): `#codebase` semantic search, the workspace index, exclusions
- [Kiro agent configuration reference](https://kiro.dev/docs/custom-agents/configuration-reference/): `knowledgeBase` resources and their fields
- [Kiro knowledge management](https://kiro.dev/docs/cli/experimental/knowledge-management/): the experimental `/knowledge` command, Fast vs Best indexes, storage locations
- [Kiro sub-agents](https://kiro.dev/docs/custom-agents/subagents/): parallel and DAG sub-agents, review loops
- [Custom agents in VS Code](https://code.visualstudio.com/docs/copilot/customization/custom-agents): `tools`, `agents:` and `handoffs`
- [Microsoft Agent Framework workflows](https://learn.microsoft.com/en-us/agent-framework/workflows/): executors, edges and the built-in orchestrations

## 🌟 The takeaway

> Patterns turn "let's try some agents" into engineering: name the shape, ground it in real knowledge, give it an exit, a guardrail and a human, and you'll build agent systems you can trust instead of ones you have to babysit.

---

[⬅️ Previous](15-goals.md) · [🏠 Contents](../README.md) · [Next ➡️](17-capstone.md)
