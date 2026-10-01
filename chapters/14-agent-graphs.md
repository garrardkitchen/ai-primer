# Chapter 14: Agent graphs

> **Level:** 🔴 Advanced · **Time:** ~50 min · **Applies to:** Kiro · GitHub Copilot · Microsoft Agent Framework (C#)
>
> **Prerequisites:** [Chapter 06](06-custom-agents.md), [Chapter 13](13-loops.md)
>
> **Stage:** 🔴 Master ([stage guide](../stages/master/README.md)) — optional behind Practitioner **core complete** (Ch 02–05).

A loop is one arrow pointing backwards. A graph is many agents and many arrows: three researchers working in parallel, an implementer waiting for all of them, and a reviewer that can send work back. In this chapter you'll draw those graphs, then run them in Kiro, in Copilot, and in plain C#.

## 🎯 What you will learn

- You will be able to describe an agent graph in terms of nodes, edges, conditional edges, fan-out/fan-in and cycles.
- You will be able to recognise the common topologies (pipeline, fan-out/fan-in, orchestrator-workers, DAG, cyclic graph with exits) and map them to Anthropic's agent patterns.
- You will be able to run a graph as Kiro sub-agents and as Copilot handoffs, subagents or `/fleet`.
- You will be able to read and extend a Microsoft Agent Framework workflow in C#, including the gotchas.
- You will be able to design a "research ×3 in parallel → implement → review loop" pipeline and run it in both tools.

## 💡 Why it's important

A single agent doing everything in one chat fills its [context window](../appendices/b-glossary.md#context-window) with search results, half-plans and old diffs, and then it starts forgetting the rules. A graph splits the work: each node gets a small, focused context and hands on only its result. Independent work runs in parallel, so it's faster, and a reviewer node checks the result before anyone sees it. The cost is complexity, so you'll also learn when *not* to draw a graph.

## 📖 Content

### What it is

An agent graph is a set of **nodes** (agents or steps) connected by **edges** (hand-offs that carry a message from one node to the next).

| Term | Meaning | Example in this course |
|---|---|---|
| Node | An agent or a deterministic step | Planner, Implementer, Reviewer, `dotnet test` |
| Edge | "When A finishes, pass its output to B" | Implementer → Reviewer |
| Conditional edge | An edge that's taken only when a condition holds | Reviewer → Writer only if not approved |
| [Fan-out / fan-in](../appendices/b-glossary.md#fan-out--fan-in) | One node starts several in parallel; a later node waits for all of them | 3 researchers → 1 implementer |
| Cycle | An edge back to an earlier node, which makes a loop | Reviewer → Implementer |
| [DAG](../appendices/b-glossary.md#dag) | Directed acyclic graph: edges only go forward, dependencies decide the order | Spec task waves |

#### Topologies

```mermaid
flowchart LR
    subgraph P["Pipeline"]
        direction LR
        p1[Plan] --> p2[Implement] --> p3[Review]
    end
    subgraph F["Fan-out / fan-in"]
        direction LR
        f0[Split] --> f1[Research A] & f2[Research B] & f3[Research C] --> f4[Merge]
    end
    subgraph C["Cycle with exit"]
        direction LR
        c1[Write] --> c2{Review}
        c2 -- needs changes --> c1
        c2 -- approved --> c3[Publish]
    end
```

| Topology | Anthropic pattern ([Chapter 06](06-custom-agents.md)) | Kiro | Copilot | Agent Framework (C#) |
|---|---|---|---|---|
| Sequential pipeline | [Prompt chaining](../appendices/b-glossary.md#prompt-chaining) | Sub-agent DAG; spec phases | Handoffs chain | `AddEdge(a, b)` |
| Fan-out / fan-in | [Parallelization](../appendices/b-glossary.md#parallelization) | Parallel sub-agents; spec task waves | `/fleet`; "use two subagents to…" | `AddFanOutEdge` + `AddFanInBarrierEdge` |
| Supervisor | [Orchestrator-workers](../appendices/b-glossary.md#orchestrator-workers) | feature-builder + `subagent` tool; Crew conductor | Feature Builder + `agents:` | An executor that decides what to send |
| Router | [Routing](../appendices/b-glossary.md#routing) | Sub-agent auto-selection by `description` | Coordinator with `agents:` allow-list | `AddSwitch` |
| Cycle with exit | [Evaluator-optimizer](../appendices/b-glossary.md#evaluator-optimizer) | Review loop (`trigger`, `max_iterations`) | Reviewer ↔ Implementer handoffs | Conditional `AddEdge<T>` |

The tool mappings are this course's suggestions, not vendor documentation. For the full catalogue of patterns, including the ones that aren't graphs (RAG, planning, reflection, human-in-the-loop), see [Chapter 16](16-agentic-design-patterns.md). Anthropic's own advice still applies: start with the simplest shape that works, and add nodes only when they measurably help.

### Where it lives

| Graph definition | Windows | macOS / Linux |
|---|---|---|
| Kiro orchestrator + workers | `.kiro\agents\*.json` (repo), `%USERPROFILE%\.kiro\agents\` (inferred) | `.kiro/agents/*.json`, `~/.kiro/agents/` |
| Copilot handoffs, orchestrators | `.github\agents\*.agent.md` (repo), `%USERPROFILE%\.copilot\agents\` (inferred) | `.github/agents/*.agent.md`, `~/.copilot/agents/` |
| Kiro spec task graph | `.kiro\specs\<name>\tasks.md` | `.kiro/specs/<name>/tasks.md` |
| Kiro Crew workflows | Crew's versioned workflow library (Python scripts) | same |
| Code-level graph | Your C# or Python code, e.g. [review-loop.cs](../examples/graphs/review-loop.cs) | same |

### Using it in a single repo

The starter repo ships a ready-made graph in both tools:

- Kiro: [feature-builder.json](../examples/starter-repo/.kiro/agents/feature-builder.json) orchestrates [planner.json](../examples/starter-repo/.kiro/agents/planner.json) and [reviewer.json](../examples/starter-repo/.kiro/agents/reviewer.json) (and may call `security-reviewer`), and implements the plan itself. [implementer.json](../examples/starter-repo/.kiro/agents/implementer.json) is there when you want to step through planner → implementer → reviewer by hand with `/agent swap`.
- Copilot: [feature-builder.agent.md](../examples/starter-repo/.github/agents/feature-builder.agent.md) orchestrates the Planner, Implementer and Reviewer agents, which are also linked by handoffs.

Commit them with the code, so the whole team (and the scheduled jobs from [Chapter 12](12-automations.md)) runs the same graph.

### Using it in a VS Code workspace

- VS Code subagents run through the `runSubagent` tool (`agent/runSubagent`; enable it in **Configure Tools**).
- A subagent can't start another subagent unless `chat.subagents.allowInvocationsFromSubagents` is on (default off). Nesting stops at depth **5**.
- The model is picked in this order: an explicit model in the call, then the agent's `model`, then the main chat model.
- In a Kiro multi-root workspace, each root's `.kiro/` is loaded, and a workspace agent wins over a global agent with the same name.

### Sharing it across repos

Graphs are just agent files, so they share like agents: user-level folders, the ai-config sync script, or org/enterprise agents on GitHub (see [Chapter 11](11-where-files-live-and-sharing.md)). Code-level graphs share like any other code: a NuGet package or a shared repo.

### Worked examples

#### Kiro: sub-agent graphs

Each Kiro sub-agent has its own context window and conversation. It shares steering, MCP servers, workspace files and permissions with the main agent, but its history, spec state and hook triggers are isolated.

| Feature | What the docs say |
|---|---|
| Run modes | Parallel, or a **DAG** with dependencies |
| Planning | The DAG is planned up front and can't be changed while it runs |
| Loops | Review loops with `target`, `trigger` (≥ 4 characters) and `max_iterations` (1–10); see [Chapter 13](13-loops.md) |
| Selection | Automatic (by `description`) or explicit: "Use the code-reviewer agent to analyze src/auth/" |
| Built-in sub-agents | **Context gathering** and **General purpose** |
| Orchestrator | Needs `subagent` (or `@builtin`) in `tools`; `toolsSettings.subagent.availableAgents` accepts globs |
| Unattended runs | List workers in `trustedAgents`; non-interactive sub-agents fail fast when they need approval |
| Monitoring (CLI) | `Ctrl+G` opens the execution monitor (`Ctrl+D`/`Ctrl+U` to move, `q` to exit) |
| Kiro Web | You can't pick a custom agent as the main agent, but agents in `.kiro/agents/` work as sub-agents |

> ⚠️ **Watch out:** The docs conflict on the CLI monitor. The V3 page says the sub-agent UI is simplified to a single-agent view with background sub-agents. If `Ctrl+G` does nothing, you're probably on V3.

Two other Kiro features are graphs in disguise:

- **Spec task waves.** "Run all" in a spec builds a dependency graph from `tasks.md` and runs it in **waves**: tasks in a wave run concurrently, and waves run in sequence. That's a DAG you get for free ([Chapter 10](10-spec-driven-development.md)).
- **Kiro Crew workflows.** A workflow is a Python script, usually written by the agent itself, that orchestrates many agents with the patterns **Fan-out**, **Pipeline** and **Judge-and-verify**. The built-in **conductor** decomposes a goal, starts a session per item, checks acceptance criteria and runs the next round. `session_send` passes messages between sessions, and `/workflow <name>` runs a saved one (enable the app with `kirocrew app enable workflows`).

> 💡 **Tip:** Kiro's agent tooling may also expose a staged pipeline shape (`stages` with `name`, `role`, `prompt_template`, `depends_on`, and an optional `repeat` with a `stopCondition`). That shape isn't in the public docs at the time of writing, so ask for the graph in plain language rather than depending on it.

#### Copilot: handoffs, subagents and fleets

Copilot gives you three ways to build a graph.

**1. Handoffs** (VS Code) turn agent files into a graph that you step through:

```mermaid
flowchart LR
    PL[Planner] -- "Start implementation" --> IM[Implementer]
    IM -- "Request review" --> RV[Reviewer]
    RV -- "Fix review findings" --> IM
```

Each arrow is a `handoffs:` entry with `label`, `agent`, `prompt` and `send`. See [planner.agent.md](../examples/starter-repo/.github/agents/planner.agent.md) for the first edge.

**2. An orchestrator with subagents** runs the graph for you. The `agents:` list is the allow-list of workers, and it needs `agent` in `tools`:

```yaml
---
name: Feature Builder
description: Orchestrates a feature end to end by delegating to the Planner, Implementer and Reviewer subagents.
tools: ['agent', 'read', 'search', 'todo']
agents: ['Planner', 'Implementer', 'Reviewer']
---
You coordinate; the subagents do the work. Each subagent starts with a fresh context, so give it everything it needs in the prompt.
```

VS Code subagents have no parent history, are stateless and can't ask the user questions. That's why the instructions say "give it everything it needs".

**3. `/fleet` in Copilot CLI** splits the work into parallel subagents for you (`/fleet [PROMPT]` or `--fleet`). You can name agents in the prompt with `@AGENT-NAME`. The CLI's subagent tool is called `task`, and it ships built-in agents: `explore`, `task`, `general-purpose`, `code-review`, `security-review`, `research` and `rubber-duck`.

> ⚠️ **Watch out:** In Copilot CLI, custom agents used as subagents get **no** repo instructions unless their frontmatter sets `include-custom-instructions: true` (the default is `false`). If a worker ignores your conventions, that's usually why.

| | Kiro | Copilot |
|---|---|---|
| Orchestrator tool | `subagent` | `agent` (`runSubagent` in VS Code, `task` in the CLI) |
| Worker allow-list | `toolsSettings.subagent.availableAgents` | `agents:` |
| Run without prompts | `trustedAgents` | Tool permissions (`--allow-tool`, `--allow-all-tools`) |
| Parallel work | Parallel sub-agents, spec waves | `/fleet` |
| Human-stepped graph | Ask each agent yourself | `handoffs:` |
| Worker context | Own window; shares steering, MCP, files | Fresh context; CLI workers need `include-custom-instructions: true` |
| Nesting | Not covered in the research | VS Code: off by default, max depth 5 |

#### Code level: Microsoft Agent Framework in C#

When you need a graph inside your own application, or one that is fully deterministic, use a workflow library. The **Microsoft Agent Framework** is the direct successor to Semantic Kernel and AutoGen, made by the same teams, with SDKs for .NET, Python and Go. Its workflow engine lives in the `Microsoft.Agents.AI.Workflows` NuGet package (1.22.0).

The model is simple:

- **Executors** are the nodes. Each has `[MessageHandler]` methods, and a handler's return value travels along the outgoing edges.
- **Edges** connect executors in a `WorkflowBuilder`, and `Build()` produces the workflow.
- The workflow runs in **supersteps** (the Pregel/BSP model): there's a barrier after each superstep, and checkpoints are taken at superstep boundaries.

[review-loop.cs](../examples/graphs/review-loop.cs) is a Writer → Reviewer → (loop back | Publisher) graph that runs offline, with plain C# standing in for LLM calls. The wiring is five lines:

```csharp
var workflow = new WorkflowBuilder(writer)
    .AddEdge(writer, reviewer)
    .AddEdge<Review>(reviewer, writer, condition: r => r is { Approved: false })
    .AddEdge<Review>(reviewer, publisher, condition: r => r is { Approved: true })
    .WithOutputFrom(publisher)
    .Build();

Run run = await InProcessExecution.RunAsync(workflow, "Write a tagline for TodoApi");
```

The reviewer is the evaluator. Note the exit built into the node itself:

```csharp
internal sealed partial class ReviewerExecutor(int maxRounds) : Executor("Reviewer")
{
    [MessageHandler]
    private ValueTask<Review> HandleAsync(Draft draft, IWorkflowContext context)
    {
        string? problem =
            draft.Text.Length > 60 ? $"too long ({draft.Text.Length} chars, max 60)" :
            !draft.Text.Contains("tested") ? "mention that the API is tested" :
            null;

        // A loop must always have an exit: stop after maxRounds even if the criteria aren't met.
        var approved = problem is null || draft.Round >= maxRounds;
        Console.WriteLine(approved ? "✅ Reviewer: APPROVED" : $"🔁 Reviewer: NEEDS_CHANGES, {problem}");
        return ValueTask.FromResult(new Review(approved, problem ?? "", draft));
    }
}
```

Run it with `dotnet run review-loop.cs` from `examples/graphs`:

```text
✍️  Writer   (round 1): TodoApi is an application programming interface for managing your list of things to do
🔁 Reviewer: NEEDS_CHANGES, too long (86 chars, max 60)
✍️  Writer   (round 2): TodoApi: manage tasks
🔁 Reviewer: NEEDS_CHANGES, mention that the API is tested
✍️  Writer   (round 3): TodoApi: get things done, one tested endpoint at a time
✅ Reviewer: APPROVED

🌟 Published: TodoApi: get things done, one tested endpoint at a time (after 3 round(s))
```

The other edge types, for when you grow the graph:

| Builder method | Topology |
|---|---|
| `AddEdge(a, b)` | Pipeline step |
| `AddEdge<T>(a, b, condition: x => ...)` | Conditional edge, cycles |
| `AddSwitch(src, sb => sb.AddCase(...).WithDefault(...))` | Router |
| `AddFanOutEdge(src, targets: [...], targetSelector: ...)` | Fan-out |
| `AddFanInBarrierEdge(sources: [...], target: agg)` | Fan-in: wait for all sources |
| `WithOutputFrom(...)` | Which executor produces the workflow output |

The framework also has ready-made orchestrations (sequential, concurrent, handoff, group chat and Magentic), and `AsAIAgent()` exposes a whole workflow as a single agent, so a graph can be a node in a bigger graph.

**Gotchas found while building the sample:**

1. Add the `Microsoft.Agents.AI.Workflows.Generators` package too. Without it, compilation fails with `does not implement inherited abstract member 'Executor.ConfigureProtocol(ProtocolBuilder)'`.
2. An executor that yields output itself needs `[YieldsOutput(typeof(string))]`, or you get "Cannot output object of type String. Expecting one of []."
3. Failures don't throw. They arrive as `ExecutorFailedEvent` or `WorkflowErrorEvent` in `run.NewEvents`, so the sample checks for them and returns exit code 1.
4. The docs' `func.BindExecutor("id")` example doesn't compile in 1.22.0; `f.BindAsExecutor("Upper")` on a `Func<string,string>` does.
5. Agent Framework doesn't load `.env` files automatically.
6. `#:property PublishAot=false` is set because file-based apps default to native AOT.

**Python:** the same framework installs with `pip install agent-framework`. **LangGraph** (from LangChain, for Python and JS) is the other well-known option: "a low-level orchestration framework and runtime for building, managing, and deploying long-running, stateful agents".

#### Putting it together: research ×3 → implement → review loop

Here's a graph for adding the due-date feature from the `todo-due-dates` spec:

```mermaid
flowchart LR
    Start([Feature request]) --> R1[Research: models<br/>Todos.cs]
    Start --> R2[Research: endpoints<br/>Program.cs]
    Start --> R3[Research: tests<br/>TodoEndpointsTests.cs]
    R1 & R2 & R3 --> IM[Implementer]
    IM --> RV{Reviewer}
    RV -- "NEEDS_CHANGES<br/>(max 3)" --> IM
    RV -- APPROVED --> Done([Summary for you])
```

The researchers only read, so they can safely run in parallel. Only one node writes. That rule avoids the worst graph bug: two agents editing the same file at the same time.

**Kiro prompt** (in a chat with the `feature-builder` agent):

```text
Implement the todo-due-dates spec (.kiro/specs/todo-due-dates) as a sub-agent DAG:
1. In parallel, run three planner sub-agents as researchers. Each only reads and returns a short summary:
   (a) src/TodoApi/Todos.cs models, (b) src/TodoApi/Program.cs endpoints, (c) the tests.
2. When all three are done, implement tasks.md yourself, running dotnet test after each task.
3. Then run the reviewer sub-agent. If its reply contains NEEDS_CHANGES, fix the findings and
   review again. At most 3 review rounds, then stop and tell me what is still open.
Show me the plan before you start.
```

The researchers are `planner` sub-agents because planner is read-only and already in feature-builder's `availableAgents` and `trustedAgents`. Whether that allow-list also restricts Kiro's built-in context-gathering sub-agent isn't documented, so this keeps the graph inside agents you know are allowed.

**Copilot equivalent.** In VS Code, pick the Feature Builder agent and ask:

```text
Use three Planner subagents in parallel to research src/TodoApi/Todos.cs, src/TodoApi/Program.cs and the tests,
each returning a short summary. Then give the combined summary and .kiro/specs/todo-due-dates/tasks.md
to the Implementer, then the Reviewer. Loop on CHANGES REQUESTED, at most 3 rounds.
```

Feature Builder's `agents:` list only allows Planner, Implementer and Reviewer, so the read-only Planner plays the researcher here too.

In Copilot CLI, `/fleet` does the fan-out for you: `/fleet Research Todos.cs, Program.cs and the tests in parallel, then implement .kiro/specs/todo-due-dates/tasks.md and ask @Reviewer to review it.`

### When to use it (and when not to)

| Draw a graph when… | Stay with one agent when… |
|---|---|
| Subtasks are independent and can run in parallel | Every step depends on the one before it |
| One agent's context would overflow with research | The task fits comfortably in one chat |
| You want a separate, stricter evaluator | A test or linter can be the evaluator (use a hook, [Chapter 13](13-loops.md)) |
| The flow is repeatable and worth encoding | It's a one-off |
| You need a deterministic flow inside an app (use Agent Framework) | You're exploring interactively |

Every extra node costs tokens (each sub-agent has its own context) and adds a place where information can get lost between nodes.

### Common pitfalls

| Pitfall | Why it happens | Fix |
|---|---|---|
| Worker ignores your conventions | Copilot CLI subagents get no repo instructions by default; Kiro custom agents may not inherit steering (the docs conflict) | `include-custom-instructions: true`; in Kiro add `"resources": ["file://.kiro/steering/**/*.md"]` as feature-builder does |
| Worker "forgot" what you discussed | Subagents start with a fresh context | Put everything the worker needs in its prompt |
| Unattended run stops at the first sub-agent | Non-interactive sub-agents fail fast when they need approval | Add them to `trustedAgents` |
| Two agents overwrote each other's edits | Parallel writers on the same files | Parallelise readers only, or give writers disjoint files |
| You can't add a step mid-run | Kiro plans the DAG up front and can't change it during execution | Stop, adjust the prompt, start again |
| The graph never ends | A cycle without a cap | Put the cap in the node (like `maxRounds`) *and* in the orchestrator's instructions |
| C# workflow "does nothing" | A failure arrived as an event, not an exception | Check `run.NewEvents` for `ExecutorFailedEvent` / `WorkflowErrorEvent` |
| Parallel runs of one file-based app fail | The same file-based app built concurrently can error | Run `dotnet build app.cs` once, then `dotnet run app.cs --no-build` |

## 🛠️ Try it yourself

1. Run the code-level graph: `cd examples/graphs && dotnet run review-loop.cs`. **Expected:** three Writer rounds, two `NEEDS_CHANGES`, then `🌟 Published: ... (after 3 round(s))`.
2. Change the graph: in `ReviewerExecutor`, add a third rule (for example "must not contain a colon"). **Expected:** more rounds, and at round 5 the `maxRounds` exit publishes the draft anyway.
3. Draw your own: pick a real task in your work and sketch its graph in Mermaid. Mark which nodes read and which write.
4. Run the "research ×3 → implement → review" prompt from above in Kiro or Copilot on a copy of the starter repo. **Expected:** three parallel research results, one implementation, at least one review round, and green `dotnet test`.

## 🧠 Quiz

**1. What's the difference between a DAG and a cyclic graph, and which Anthropic pattern needs a cycle?**

<details><summary>Show answer</summary>

A DAG's edges only go forward, so it always finishes; a cyclic graph has an edge back to an earlier node. Evaluator-optimizer needs a cycle (reviewer → implementer), so it also needs a cap.

</details>

**2. A Copilot CLI subagent keeps ignoring `.github/copilot-instructions.md`. What's the likely cause?**

<details><summary>Show answer</summary>

Custom agents used as subagents in Copilot CLI don't get repo instructions unless `include-custom-instructions: true` is set in their frontmatter (the default is `false`).

</details>

**3. Which Agent Framework builder methods give you a conditional loop, and which give you fan-out/fan-in?**

<details><summary>Show answer</summary>

`AddEdge<T>(a, b, condition: ...)` for conditional edges and loops; `AddFanOutEdge` and `AddFanInBarrierEdge` for fan-out and fan-in.

</details>

**4. You want three researchers to run in parallel before one implementer, unattended, in Kiro. Which two agent settings matter most?**

<details><summary>Show answer</summary>

`subagent` in the orchestrator's `tools`, and the workers listed in `toolsSettings.subagent.availableAgents` and `trustedAgents` (non-interactive sub-agents fail fast when they need approval).

</details>

**5. Your C# workflow ends without output and without an exception. Where do you look?**

<details><summary>Show answer</summary>

In `run.NewEvents`: failures arrive as `ExecutorFailedEvent` or `WorkflowErrorEvent`. Also check that the output executor has `[YieldsOutput]` and that the `.Generators` package is referenced.

</details>

## ✅ What you've learned

- An agent graph is nodes plus edges, with conditional edges, fan-out/fan-in and cycles as the building blocks.
- Pipelines, fan-out/fan-in, orchestrator-workers, routers and cycles with exits map to Anthropic's patterns and to concrete features in each tool.
- Kiro runs graphs as sub-agent DAGs with review loops and `trustedAgents`, plus spec waves and Crew workflows; Copilot uses handoffs, `agents:` orchestrators and `/fleet`.
- Microsoft Agent Framework builds the same graphs in C# with `WorkflowBuilder`, typed edges and supersteps, and has a few gotchas worth remembering.
- The research ×3 → implement → review pipeline works in both tools because only one node writes.

## 🔗 References

- [Kiro sub-agents](https://kiro.dev/docs/custom-agents/subagents/): isolation, parallel and DAG modes, review loops, `trustedAgents`
- [Kiro custom agent configuration reference](https://kiro.dev/docs/custom-agents/configuration-reference/): `tools`, `toolsSettings`, `resources`
- [Kiro Crew workflows](https://kiro.dev/docs/crew/features/workflows/): Fan-out, Pipeline, Judge-and-verify and the conductor
- [Kiro specs](https://kiro.dev/docs/specs/): task execution in waves
- [VS Code custom agents](https://code.visualstudio.com/docs/copilot/customization/custom-agents): `handoffs` and `agents:`
- [VS Code subagents](https://code.visualstudio.com/docs/copilot/agents/subagents): `runSubagent`, nesting and model selection
- [Copilot CLI fleet](https://docs.github.com/en/copilot/concepts/agents/copilot-cli/fleet): parallel subagents with `/fleet`
- [Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): agent frontmatter including `include-custom-instructions`
- [Microsoft Agent Framework overview](https://learn.microsoft.com/en-us/agent-framework/overview/): what the framework is
- [Agent Framework workflows](https://learn.microsoft.com/en-us/agent-framework/concepts/workflows/): executors, edges and supersteps
- [Agent Framework edges](https://learn.microsoft.com/en-us/agent-framework/concepts/workflows/edges): conditional, switch, fan-out and fan-in edges
- [LangGraph overview](https://docs.langchain.com/oss/python/langgraph/overview): the Python/JS alternative
- [Building effective agents (Anthropic)](https://www.anthropic.com/engineering/building-effective-agents): the patterns behind the topologies

## 🌟 The takeaway

> Draw the graph before you prompt it: when every node has one job and only one node writes, a team of agents becomes faster and more reliable than any single one.

---

[⬅️ Previous](13-loops.md) · [🏠 Contents](../README.md) · [Next ➡️](15-goals.md)
