# Chapter 10: Spec-driven development (Kiro)

> **Level:** 🟡 Intermediate · **Time:** ~50 min · **Applies to:** Kiro (IDE · CLI V3 · Web) · GitHub Copilot (plan-style workflow)
>
> **Prerequisites:** [Chapter 03](03-kiro-steering.md), [Chapter 06](06-custom-agents.md), [Chapter 07](07-hooks.md)
>
> **Stage:** 🟠 Advanced ([stage guide](../stages/advanced/README.md))

So far you've taught your agent *how* to work. This chapter is about agreeing *what* to build before a single line of C# changes. Kiro calls that a spec, and Copilot users can get most of the way there with a planner agent and plan mode.

## 🎯 What you will learn

- You will be able to explain why prompt-and-hope ("vibe coding") breaks down on real features.
- You will be able to create Kiro Feature, Bugfix and Quick specs, and choose between Requirements-First and Design-First.
- You will be able to write acceptance criteria in EARS notation and read a spec's correctness properties.
- You will be able to run spec tasks in the Kiro IDE and in Kiro CLI V3 with `/spec`.
- You will be able to plug steering, skills and hooks into a spec workflow.
- You will be able to run a comparable plan → implement → review flow in GitHub Copilot.

## 💡 Why it's important

Picture this. You type "add due dates to to-dos" and the agent happily edits six files. It picks `DateTime` instead of `DateTimeOffset`, forgets that completed items shouldn't count as overdue, and writes tests that call the real clock. Every choice was reasonable. None of them were *your* choices, and you only find out while reviewing a big diff.

With a spec, the same request first produces a short requirements document you can read in two minutes. You spot "completed to-dos are never overdue" missing, add it, approve, and only then does design and code happen. Mistakes get caught while they're still cheap sentences instead of expensive diffs.

## 📖 Content

### What it is

A [spec](../appendices/b-glossary.md#spec) is a small set of Markdown files that captures a feature (or a bug fix) in three stages: **what** must be true, **how** it'll be built, and the **tasks** that get it done. Kiro generates each file, pauses so you can review and edit, and then works through the tasks.

Kiro offers several flavours:

| Type | Files | Flow | Use when |
|---|---|---|---|
| **Feature Spec, Requirements-First** | `requirements.md` → `design.md` → `tasks.md` | You approve each stage | You know the behaviour you want, not the design |
| **Feature Spec, Design-First** | `design.md` → `requirements.md` → `tasks.md` | You approve each stage | The architecture is the hard part (or already decided) |
| **Bugfix Spec** | `bugfix.md` → `design.md` → `tasks.md` | You approve each stage | Something is broken and you want a guaranteed no-regression fix |
| **Quick Spec** | All three at once | You answer clarifying questions up front, then there are no approval gates | Small, well-understood features |
| **Default** (formerly "Vibe") | None | Straight to code | Tiny changes and experiments |

In terms of the Anthropic patterns from [Chapter 06](06-custom-agents.md), a spec is a form of [prompt chaining](../appendices/b-glossary.md#prompt-chaining): each phase feeds the next, and your approval is the "gate" between them. (That mapping is the course's suggestion, not official Kiro wording.)

```mermaid
flowchart LR
    R[requirements.md<br/>WHAT] -->|you approve| D[design.md<br/>HOW]
    D -->|you approve| T[tasks.md<br/>STEPS]
    T -->|run tasks| C[Code + tests]
```

#### EARS: requirements a machine can check

Kiro writes acceptance criteria in [EARS](../appendices/b-glossary.md#ears) notation (Easy Approach to Requirements Syntax). The core shape is:

```text
WHEN [condition/event] THE SYSTEM SHALL [expected behavior]
```

Each criterion is one trigger and one observable result, so it maps neatly to one test. The course example also uses two close relatives: `IF … THEN THE SYSTEM SHALL …` for an unwanted situation, and a plain `THE SYSTEM SHALL …` for something that is always true.

| Vague | EARS |
|---|---|
| "Due dates should be validated." | `IF the dueDate is in the past THEN THE SYSTEM SHALL reject the request with 400 Bad Request and a validation error for dueDate.` |
| "Show overdue stuff." | `WHEN a user calls GET /todos/overdue THE SYSTEM SHALL return every to-do that is not complete and whose due date is earlier than the current time.` |

> 💡 **Tip:** If you can't imagine the test for a criterion, the criterion isn't finished. Rewrite it until the test is obvious.

#### Correctness properties and property-based tests (IDE only)

In the design phase, the Kiro IDE extracts **correctness properties** from your EARS requirements. A property is a rule that must hold for *any* input, such as "every overdue item is incomplete". The tasks can then include **property-based tests** (PBTs): tests that generate lots of random inputs and check the property each time. When one fails, *shrinking* reduces the failing input to a minimal counterexample, so you debug a two-item list instead of a 400-item one. PBT tasks are optional by default, and this feature is IDE only.

#### Analyze Requirements

Before design starts, **Analyze Requirements** checks your requirements for inconsistencies, ambiguities and gaps. It's available in the IDE and in the CLI (`/spec analyze_requirements [name]`). Run it every time; it's cheaper than finding a contradiction in code review.

### Where it lives

Specs are project-only. There's no global or user-level spec folder.

| Scope | Windows | macOS / Linux |
|---|---|---|
| Project (committed) | `.kiro\specs\<name>\` | `.kiro/specs/<name>/` |
| Global / user | — (not supported) | — (not supported) |

```text
.kiro/specs/todo-due-dates/
├── requirements.md   ← feature specs (a bugfix spec has bugfix.md instead)
├── design.md
└── tasks.md
```

Where you can create and run them:

| Surface | How to start | Notes |
|---|---|---|
| **Kiro IDE** | Kiro panel → **Specs +**, or the "Let's build" screen | Correctness properties and PBT are IDE only. Reference a spec in chat with `#spec:<name>` |
| **Kiro CLI (V3)** | `kiro-cli --v3`, then `/spec new <name>` (it asks Feature / Bug / Quick Spec) | `kiro-cli chat --mode spec` works with V3 only. `/spec` isn't available in cloud sessions |
| **Kiro Web** | Select repos → **Spec** | The agent implements the spec and opens a PR; you can download the artifacts |

The CLI V3 commands at a glance:

| Command | What it does |
|---|---|
| `/spec` | Spec menu |
| `/spec new <name>` | Create a spec (Feature, Bug or Quick) |
| `/spec <name>` | Resume a spec |
| `/spec view <name> [requirements\|design\|tasks]` | Show one of the files |
| `/spec analyze_requirements [name]` | Check requirements for gaps and contradictions |
| `/spec run <name>` | Run the tasks in a full-screen task view |
| `Ctrl+X` | Stage line comments at a checkpoint |

Kiro also ships built-in **Spec**, **Quick Spec** and **Bug Fix** agents, so you can pick a spec workflow from the agent picker as well.

### Using it in a single repo

Commit the whole `.kiro/specs/` folder. The files are plain Markdown, so they get reviewed in merge requests like code, and the next person (or agent) can see *why* the code looks the way it does.

A typical loop in the IDE:

1. Create the spec and describe the feature in a sentence or two.
2. Read `requirements.md`. Edit it directly: add missing criteria, delete gold-plating, mark things out of scope.
3. Run **Analyze Requirements** and resolve what it finds.
4. Approve, then review `design.md` the same way.
5. Approve, then review `tasks.md`. Check that every task lists the requirement numbers it covers.
6. Run one task at a time, or **Run all**.

When you **Run all**, Kiro builds a dependency graph of the tasks and runs them in **waves**: tasks inside a wave run concurrently, and the waves run one after another. You'll see each task's status change live (in progress, then completed). This is an implicit [DAG](../appendices/b-glossary.md#dag), which [Chapter 14](14-agent-graphs.md) looks at more closely.

```mermaid
flowchart LR
    subgraph W1[Wave 1]
      A[Task A]
      B[Task B]
    end
    subgraph W2[Wave 2]
      C[Task C<br/>needs A and B]
    end
    A --> C
    B --> C
```

The diagram is illustrative: Kiro works out the waves from the dependencies; you don't assign them by hand.

### Using it in a VS Code workspace

In a Kiro IDE multi-root workspace, each root keeps its own `.kiro/`. New specs go to the root Kiro picks, so check the folder after creating one and move it if needed. The CLI has no multi-root concept. It appears to resolve `.kiro/` from the directory you start it in, but the docs only confirm that for agents, so start it from the repo root to be safe. [Chapter 11](11-where-files-live-and-sharing.md) covers multi-root rules in full.

### Sharing it across repos

Specs describe one feature in one repo, so you don't share them the way you share steering or skills. What you *can* share is the machinery around them: steering that sets your house style for requirements, skills the tasks call, and hooks. See [Chapter 11](11-where-files-live-and-sharing.md).

### Worked examples

#### Example 1: walking through `todo-due-dates`

The starter repo ships a complete Requirements-First spec: [requirements.md](../examples/starter-repo/.kiro/specs/todo-due-dates/requirements.md), [design.md](../examples/starter-repo/.kiro/specs/todo-due-dates/design.md) and [tasks.md](../examples/starter-repo/.kiro/specs/todo-due-dates/tasks.md). Open them side by side as you read.

**Requirements.** The introduction states scope, including what's *out* of scope, and a glossary pins down the two words most likely to cause arguments:

```markdown
## Glossary

- **Due date**: an optional ISO 8601 UTC timestamp (`DateTimeOffset`) by which a to-do should be completed.
- **Overdue**: a to-do that is not complete and whose due date is earlier than the current time.
```

Then each requirement gets a user story and numbered EARS criteria:

```markdown
### Requirement 1: Set a due date

**User Story:** As a user, I want to set an optional due date when I create a to-do, so that I know when it needs to be done.

#### Acceptance Criteria

1. WHEN a user creates a to-do with a valid `dueDate` THE SYSTEM SHALL store it and return it in the response.
2. WHEN a user creates a to-do without a `dueDate` THE SYSTEM SHALL create the to-do with `dueDate` set to `null`.
3. IF the `dueDate` is in the past THEN THE SYSTEM SHALL reject the request with `400 Bad Request` and a validation error for `dueDate`.
```

Requirement 3 ("Completed to-dos are never overdue") is exactly the rule that tends to get lost without a spec.

**Design.** The key decision is testability: "now" comes from an injected `TimeProvider`, so tests use `FakeTimeProvider` instead of sleeping. The data model change is tiny and concrete:

```csharp
public sealed record Todo(int Id, string Title, bool IsComplete, DateTimeOffset? DueDate = null);
public sealed record NewTodo(string? Title, DateTimeOffset? DueDate = null);
```

Look at how the correctness properties point back at requirement numbers. That traceability is what lets you trust the tests:

```markdown
## Correctness Properties

1. For any set of to-dos, every item returned by `Overdue()` is incomplete and has `DueDate < now`. *(Req 2.1, 3.1)*
2. For any set of to-dos, `Overdue()` is sorted by `DueDate` ascending. *(Req 2.2)*
3. Completing a to-do never changes its `DueDate`. *(Req 3.2)*
```

**Tasks.** Each task is small, names real files, and ends with the requirements it satisfies. Notice task 2.3: the spec itself encodes the `AGENTS.md` boundary "ask first before adding NuGet packages".

```markdown
- [ ] 2. Inject the clock
  - [ ] 2.1 Register `TimeProvider.System` as a singleton in `Program.cs`
  - [ ] 2.2 Give `TodoStore` a `TimeProvider` constructor parameter
  - [ ] 2.3 Add `Microsoft.Extensions.TimeProvider.Testing` to the test project (ask first, then pin the version)
  - _Requirements: 2.1_

- [ ] 4. Add `GET /todos/overdue`
  - Implement `TodoStore.Overdue()` (incomplete, `DueDate < now`, ordered oldest first)
  - Map the endpoint before `GET /todos/{id:int}`
  - Write tests for 2.1, 2.2, 2.3 and 3.1 using `FakeTimeProvider.Advance(...)`
  - _Requirements: 2.1, 2.2, 2.3, 3.1_
```

To try it, open the starter repo in the Kiro IDE and run task 1, or in the CLI:

```bash
kiro-cli --v3
# then, inside the session:
/spec view todo-due-dates tasks
/spec run todo-due-dates
```

#### Example 2: a bugfix spec, written inline

Imagine the feature shipped, and someone reports that a to-do due *exactly now* shows up as overdue. The implementation used `<=` where the glossary says "earlier than". A Bugfix Spec replaces `requirements.md` with `bugfix.md`, which has three sections: **Current**, **Expected** and **Unchanged**. (This file isn't in the examples folder; it's here to show the shape.)

```markdown
# Bugfix: to-dos due exactly now are reported as overdue

## Current behavior
1. WHEN a to-do's due date equals the current time THEN the system returns it from `GET /todos/overdue`.

## Expected behavior
1. WHEN a to-do's due date equals the current time THEN the system SHALL NOT return it from `GET /todos/overdue`.

## Unchanged behavior
1. WHEN an incomplete to-do's due date is earlier than the current time THEN the system SHALL CONTINUE TO return it from `GET /todos/overdue`.
2. WHEN a to-do is complete THEN the system SHALL CONTINUE TO exclude it from `GET /todos/overdue`.
```

The **Unchanged** section is the secret weapon: it tells the agent what it must *not* break. Kiro's `design.md` for a bugfix covers the root cause, the fix, and properties that show the bug exists, that the fix works, and that nothing regressed. The tasks include property-based tests for those properties.

#### Example 3: plugging in steering, skills and hooks

A spec doesn't replace your other customizations; it runs on top of them.

- **[Steering](../appendices/b-glossary.md#steering)** applies while Kiro writes requirements, design and code. The starter repo's `tech.md` and `structure.md` are always included, and `testing.md` (fileMatch on test files) kicks in while tasks write tests. A steering file can also pull in a live file with `#[[file:...]]`, so the design sees your real `Program.cs`.
- **Skills** can be called from a task. For example, a final task might say "use the release-notes skill to draft notes for this feature".
- **[Hooks](../appendices/b-glossary.md#hook)**: the IDE has two spec-specific triggers. `PreTaskExec` fires when a task moves to *in progress* and can block it (exit code 2). `PostTaskExec` fires when a task is *completed*. Both are IDE only.

Here's a hook you could add yourself (an exercise, not a file in the repo) that makes the agent prove the tests pass after every spec task:

```json
{
  "version": "v1",
  "hooks": [
    {
      "name": "Tests after each spec task",
      "trigger": "PostTaskExec",
      "action": {
        "type": "agent",
        "prompt": "Run `dotnet test`. If anything fails, fix it before starting the next task."
      }
    }
  ]
}
```

> ⚠️ **Watch out:** Agent actions consume credits; command actions don't. On a 20-task spec, this hook runs 20 times. Keep the prompt short, or rely on the `Stop` hook the starter repo already has in [guardrails.json](../examples/starter-repo/.kiro/hooks/guardrails.json).

If you hand tasks to [subagents](../appendices/b-glossary.md#subagent), remember that each one has its own spec state and hook triggers, while steering, MCP and workspace files are shared.

#### Sidebar: spec-style development with GitHub Copilot

Copilot doesn't have a spec feature with EARS files and approval gates. You can still get the core benefit (agree on a plan before coding) by combining a planner [custom agent](../appendices/b-glossary.md#custom-agent), plan mode and [handoffs](../appendices/b-glossary.md#handoff).

The starter repo's [planner.agent.md](../examples/starter-repo/.github/agents/planner.agent.md) is read-only and hands off to the Implementer:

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
```

The [Implementer](../examples/starter-repo/.github/agents/implementer.agent.md) then hands off to the [Reviewer](../examples/starter-repo/.github/agents/reviewer.agent.md), which either approves or hands back to the Implementer. In VS Code, pick **Planner** in the agent picker, describe the feature, then click **Start implementation** when you're happy. Because `send: false`, you get to edit the prompt before it goes.

In the Copilot CLI, plan mode does the same job:

```bash
copilot --plan                     # plan first, interactively (Shift+Tab also cycles modes)
copilot --plan --mode autopilot    # plan, then build on autopilot once you accept the plan
```

The plan lives in the chat unless you save it. The Planner can't write files (no `edit` tool), so make saving the plan the Implementer's first step, for example: "Save the plan above to `docs/plans/todo-due-dates.md`, then start step 1." That file path is a course convention, not a Copilot feature.

> 💡 **Tip:** The spec files are just Markdown, so Copilot can read them too. On a mixed team, you can write the spec in Kiro and tell Copilot "Implement task 3 from `.kiro/specs/todo-due-dates/tasks.md`".

| | Kiro specs | Copilot plan-style workflow |
|---|---|---|
| Artifacts | `requirements.md`/`bugfix.md`, `design.md`, `tasks.md` in `.kiro/specs/<name>/` | Chat plan; save it to a file yourself |
| Requirement format | EARS, generated for you | Whatever you ask for (you can ask for EARS) |
| Approval gates | Built in between phases (except Quick Spec) | Handoff buttons with `send: false`; accepting the plan in CLI plan mode |
| Gap checking | Analyze Requirements | Ask the Reviewer or planner to critique the plan |
| Correctness / PBT | Properties extracted from requirements (IDE only) | Not built in |
| Task tracking | Live task status; Run all in waves | Implementer's `todo` tool |
| Parallel execution | Waves | CLI `/fleet` |
| Hooks per task | `PreTaskExec` / `PostTaskExec` (IDE) | No task-level events; use `agentStop` / `Stop` hooks |

### When to use it (and when not to)

| Use a spec when… | Skip it when… |
|---|---|
| The feature touches several files or layers | It's a one-line fix or a rename |
| There are business rules you could get wrong (like "completed is never overdue") | You're exploring or prototyping |
| Someone else will review or maintain it | The change is fully described by a failing test already |
| You want an autonomous run (a [goal](../appendices/b-glossary.md#goal) or automation) to have clear acceptance criteria | You'd spend longer reviewing the spec than the diff |

Quick Spec sits in the middle: it's a good default for small features where you still want tasks and traceability without three approval stops.

### Common pitfalls

- **Rubber-stamping the requirements.** The review gate is the whole point. If you approve without reading, you've paid for a spec and got vibe coding.
- **Criteria you can't test.** "Should be fast" has no test. "WHEN … THE SYSTEM SHALL respond within 200 ms" does.
- **Editing code but not the spec.** If you change behaviour during implementation, update `requirements.md` too, or the spec starts lying.
- **Expecting CLI V2 to have `/spec`.** The `/spec` commands and `--mode spec` need the V3 engine (`kiro-cli --v3`).
- **Expecting PBT everywhere.** Correctness properties and property-based tests are IDE only.
- **Huge specs.** One spec per feature. If `tasks.md` has 40 items, split the feature.
- **Forgetting "out of scope".** The due-dates spec explicitly says reminders are out of scope. Without that line, an eager agent may build them.

## 🛠️ Try it yourself

1. **Read and critique.** Open the three `todo-due-dates` files. Find the task that covers Requirement 3.2. *Expected:* task 5.
2. **Add a criterion.** Add `4. WHEN a user creates a to-do with a dueDate more than 5 years in the future THE SYSTEM SHALL reject the request with 400 Bad Request.` to Requirement 1. In the IDE (or `/spec analyze_requirements todo-due-dates` in `kiro-cli --v3`), run Analyze Requirements. *Expected:* no contradiction, but you'll need to regenerate or extend the design and tasks to cover 1.4.
3. **Run one task.** Run task 1 only. *Expected:* `Todo` and `NewTodo` gain `DueDate`, and `dotnet test` still shows 6 passing tests.
4. **Write the bugfix spec.** Create a Bugfix Spec for the "due exactly now" bug from Example 2 and compare Kiro's generated `bugfix.md` with the inline version above.
5. **Copilot path.** In VS Code, switch to the Planner agent and ask it to plan Requirement 2 only. Click **Start implementation**, and make the Implementer save the plan to `docs/plans/overdue.md` first. *Expected:* the plan file exists, then code changes follow, then the Reviewer runs.

## 🧠 Quiz

**1. Which file replaces `requirements.md` in a Kiro Bugfix Spec, and what are its three sections?**

<details><summary>Show answer</summary>

`bugfix.md`, with **Current**, **Expected** and **Unchanged** behaviour. The Unchanged section protects against regressions.

</details>

**2. You already know the architecture (it must use the existing `TodoStore` and an injected `TimeProvider`) but the behaviour details are fuzzy. Which spec variant fits best?**

<details><summary>Show answer</summary>

A **Design-First** Feature Spec: design → requirements → tasks. Requirements-First suits the opposite case, where the behaviour is clear and the design isn't.

</details>

**3. Rewrite "overdue items should be sorted" as an EARS criterion.**

<details><summary>Show answer</summary>

For example: `WHEN a user calls GET /todos/overdue THE SYSTEM SHALL order the to-dos by due date, oldest first.` One trigger, one checkable result.

</details>

**4. You want a check to run every time a spec task is completed in the Kiro IDE. Which hook trigger do you use, and does it work in the CLI?**

<details><summary>Show answer</summary>

`PostTaskExec`. It's IDE only (so is `PreTaskExec`, which can also block a task with exit code 2).

</details>

**5. A teammate uses only Copilot CLI. What's the closest equivalent to a Kiro spec's "approve before coding" gate?**

<details><summary>Show answer</summary>

Plan mode: `copilot --plan` (or `--plan --mode autopilot` to build after you accept the plan), ideally with a read-only Planner agent. Save the plan to a Markdown file so it survives the session.

</details>

## ✅ What you've learned

- Vibe coding hides decisions inside diffs; specs surface them as short documents you approve first.
- Kiro offers Feature (Requirements-First or Design-First), Bugfix and Quick specs, stored in `.kiro/specs/<name>/`.
- EARS criteria (`WHEN … THE SYSTEM SHALL …`) map one-to-one to tests, and the IDE turns them into correctness properties and optional PBTs.
- You can run spec tasks one by one or in waves, in the IDE or with `/spec` in Kiro CLI V3.
- Steering, skills and `PreTaskExec`/`PostTaskExec` hooks plug straight into the spec workflow.
- In Copilot, a Planner agent plus plan mode and handoffs gives you a similar plan → implement → review flow.

## 🔗 References

- [Kiro: Specs](https://kiro.dev/docs/specs/): spec types, folder layout, task execution and waves
- [Kiro: Feature specs](https://kiro.dev/docs/specs/feature-specs/): Requirements-First and Design-First workflows, EARS
- [Kiro: Bugfix specs](https://kiro.dev/docs/specs/bugfix-specs/): `bugfix.md` with Current, Expected and Unchanged
- [Kiro: Quick Spec](https://kiro.dev/docs/specs/quick-spec/): all three files without approval gates
- [Kiro: Correctness](https://kiro.dev/docs/specs/correctness/): correctness properties, property-based tests and shrinking
- [Kiro: Analyze requirements](https://kiro.dev/docs/specs/analyze-requirements/): checking requirements for gaps and contradictions
- [Kiro CLI V3 engine](https://kiro.dev/docs/cli/v3/): enabling the V3 engine that provides `/spec`
- [Kiro: Hook types](https://kiro.dev/docs/hooks/types/): `PreTaskExec` and `PostTaskExec` triggers
- [Kiro: Built-in agents](https://kiro.dev/docs/custom-agents/built-in/): Spec, Quick Spec, Bug Fix and Plan agents
- [VS Code: Custom agents](https://code.visualstudio.com/docs/copilot/customization/custom-agents): `.agent.md` files and handoffs
- [GitHub Docs: Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): `--plan`, `--mode` and `/fleet`
- [GitHub Docs: Autopilot](https://docs.github.com/en/copilot/concepts/agents/copilot-cli/autopilot): plan-then-autopilot runs
- [Anthropic: Building effective agents](https://www.anthropic.com/engineering/building-effective-agents): prompt chaining and gates

## 🌟 The takeaway

> Ten minutes arguing with a requirements file saves an afternoon arguing with a diff, and it's the first thing that makes an agent's work truly reviewable.

---

[⬅️ Previous](09-agent-protocols.md) · [🏠 Contents](../README.md) · [Next ➡️](11-where-files-live-and-sharing.md)
