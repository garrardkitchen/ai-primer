# Chapter 15: Goals

> **Level:** 🔴 Advanced · **Time:** ~35 min · **Applies to:** Kiro CLI · GitHub Copilot CLI
>
> **Prerequisites:** [Chapter 10](10-spec-driven-development.md), [Chapter 13](13-loops.md)
>
> **Stage:** 🔴 Master ([stage guide](../stages/master/README.md)) — optional behind Practitioner **core complete** (Ch 02–05).

So far you've told the agent *what to do*. With a goal you tell it *what done looks like*, and it keeps planning, building and checking until it gets there or runs out of budget.

## 🎯 What you will learn

- You will be able to explain goal-driven autonomy: an outcome, verifiable acceptance criteria and a budget.
- You will be able to use Kiro CLI's `/goal` and Copilot CLI's `/goal` (autopilot), including their caps and how to steer or cancel them.
- You will be able to write goals that an agent can actually verify, using tests and scripts as the oracle.
- You will be able to turn a spec's acceptance criteria into a goal, and back it with hooks so the agent can't game it.
- You will be able to recognise when a goal is the wrong tool.

## 💡 Why it's important

Before: you ask for a feature, the agent writes some code, says "done", and you discover that two acceptance criteria are missing and the tests never ran. You prompt again, and again. After: you write the criteria once, as things a tool can check ("`dotnet test` passes, `GET /todos/overdue` returns oldest first, no test deleted"), set a budget, and walk away. The agent does the prompting-again for you, and the budget makes sure it stops if it's stuck.

## 📖 Content

### What it is

A [goal](../appendices/b-glossary.md#goal) is a loop ([Chapter 13](13-loops.md)) where the stop condition is written by you in plain language and checked by the agent. Anthropic's "Building effective agents" describes the underlying pattern as the **autonomous agent**: tools in a loop, grounded in feedback from the environment, with human checkpoints and stop conditions such as a maximum number of iterations.

```mermaid
flowchart LR
    G["/goal<br/>objective + criteria"] --> P[Plan]
    P --> I[Implement]
    I --> V{"Verify against<br/>the criteria"}
    V -- all met --> D["Mark complete"]
    V -- not yet --> B{"Budget left?"}
    B -- yes --> P
    B -- no --> S["Stop and report"]
```

A good goal has three parts:

| Part | Question | Example |
|---|---|---|
| Outcome | What should be true at the end? | "Due dates are implemented per the spec" |
| Acceptance criteria | How can a tool prove it? | "`dotnet test` passes; tests exist for requirements 1.1–3.2" |
| Budget | When do we give up? | `--max 8` (Kiro) or a credit cap (Copilot) |

#### Kiro and Copilot side by side

| | Kiro CLI `/goal` | Copilot CLI `/goal` |
|---|---|---|
| What it is | A goal loop: plan → implement → verify against criteria → iterate → mark complete | An alias of `/autopilot`, with a pinned goal panel |
| Start | `/goal <objective with acceptance criteria>` | `/goal [OBJECTIVE]` |
| Budget | `--max N` iterations (default **5**), e.g. `/goal --max 10 <objective>` | `--max-ai-credits N` caps spend and pauses; `--max-autopilot-continues N` caps continuations |
| Steer mid-loop | `Ctrl+S` queues a steering message | Not covered in the course's research |
| Stop / cancel | `/goal clear` (file changes remain) | `/goal on\|off`, `Ctrl+C` |
| Also stops when | Criteria are met, context is exhausted, or a failure pattern repeats | The task is complete, an error happens, or the cap is reached |
| Headless | Not confirmed for `--no-interactive` runs | `copilot --autopilot --allow-all-tools --max-autopilot-continues N -p "..."` (`--allow-all-tools` is required for non-interactive mode) |

> ⚠️ **Watch out:** For `--max-autopilot-continues`, the Copilot docs disagree on the default (5 in the concept page and CLI 1.0.64 help, unlimited in the command reference). Always set it. The exact placement of `--max-ai-credits` isn't spelled out in the research either, so check `/help` in your CLI version.

Copilot CLI can also plan first and then run autonomously: `--plan --mode autopilot` (or `COPILOT_PLAN_THEN_AUTOPILOT=1`), and `Shift+Tab` cycles between interactive, plan and autopilot modes. Claude Code isn't covered here, because the course's research doesn't include a goal command for it.

### Where it lives

Goals are session commands, not configuration files. What you *can* keep in files is the goal text and the checks behind it:

| What | Windows | macOS / Linux |
|---|---|---|
| The goal loop itself | Your Kiro CLI or Copilot CLI session | same |
| Reusable goal text (course suggestion) | `goals\*.md` in the repo, or a manual steering file `.kiro\steering\*.md` | `goals/*.md`, or `.kiro/steering/*.md` with `inclusion: manual` |
| Acceptance criteria | `.kiro\specs\<name>\requirements.md` | `.kiro/specs/<name>/requirements.md` |
| The oracle | Tests, scripts and hooks: `.kiro\hooks\`, `.github\hooks\` | `.kiro/hooks/`, `.github/hooks/` |

### Using it in a single repo

1. Put your "definition of done" in `AGENTS.md` (always included by Kiro, and read by Copilot CLI), so every goal inherits it.
2. Start every goal on a fresh branch. Kiro keeps file changes after `/goal clear`, and you want a cheap way back.
3. Keep the checks in the repo: tests, the [guard.cs](../examples/starter-repo/scripts/hooks/guard.cs) hook, and a Stop hook that requires green tests.

### Using it in a VS Code workspace

The goal commands in this chapter are CLI features. Open the integrated terminal in your workspace folder and start `kiro-cli` or `copilot` from the repo root, so the right `.kiro/` and `.github/` folders load (the Kiro CLI resolves `.kiro/` from the current directory and has no multi-root concept).

### Sharing it across repos

Share the *definition of done*, not the goals themselves: put it in a user-level steering file or instructions (`~/.kiro/steering/`, `~/.copilot/copilot-instructions.md`), or in the shared ai-config repo from [Chapter 11](11-where-files-live-and-sharing.md). Goals are specific to one task, so they rarely make sense to share.

### Worked examples

#### Writing a goal an agent can verify

| Vague | Verifiable |
|---|---|
| "Make the API better" | "Add `GET /todos/overdue` per requirement 2 in `.kiro/specs/todo-due-dates/requirements.md`" |
| "Fix the tests" | "`dotnet test` exits 0 and the number of tests does not go down" |
| "Update dependencies" | "The dependency-age-check report shows no Low or Medium rows; High items are written up in `UPGRADE_PLAN.md`" |
| "Clean it up" | "`dotnet format --verify-no-changes` exits 0" |
| (no scope) | "Only change files under `src/TodoApi/` and `tests/`" |

A template you can copy:

```markdown
Goal: <one sentence outcome>

Done when ALL of these are true:
1. <a check a command can prove, e.g. `dotnet test` exits 0>
2. <each acceptance criterion, with its ID>
3. No test was deleted, skipped or weakened.

Scope: only change <folders>. Don't add packages without asking.
If you get stuck on the same error twice, stop and explain what's blocking you.
```

#### Example 1: a goal from a spec

The `todo-due-dates` spec already has EARS acceptance criteria in [requirements.md](../examples/starter-repo/.kiro/specs/todo-due-dates/requirements.md), for example:

```markdown
1. WHEN a user calls `GET /todos/overdue` THE SYSTEM SHALL return every to-do that is not complete and whose due date is earlier than the current time.
2. THE SYSTEM SHALL order overdue to-dos by due date, oldest first.
3. WHEN no to-dos are overdue THE SYSTEM SHALL return `200 OK` with an empty array.
```

Those criteria *are* the goal. In Kiro CLI:

```text
/goal --max 8 Implement .kiro/specs/todo-due-dates/tasks.md.
Done when: `dotnet test` exits 0; there is at least one test per acceptance criterion
1.1–3.2 in requirements.md, named after its ID; `dotnet format --verify-no-changes` exits 0;
no existing test was deleted or skipped. Task 2.3 adds a package: stop and ask me first.
```

In Copilot CLI, the same text follows `/goal`, or runs unattended with a cap:

```bash
copilot --autopilot --allow-all-tools --deny-tool='shell(git push)' --max-autopilot-continues 10 \
  -p "$(cat goals/todo-due-dates.md)"
```

> 💡 **Tip:** Notice the "stop and ask me first" line. Task 2.3 in [tasks.md](../examples/starter-repo/.kiro/specs/todo-due-dates/tasks.md) says "ask first, then pin the version". A goal must respect human checkpoints like that, or the agent will happily add packages on its own.

#### Example 2: an evergreening goal

The `dependency-age-check` skill from [Chapter 04](04-agent-skills.md) gives you a ready-made oracle: its report, and `--fail-on`, which exits with code `3` when findings at or above a level exist.

```text
/goal --max 6 Raise every 🟡 Low and 🟠 Medium dependency to its latest version, one package at a time.
Done when: the dependency-age-check report shows no Low or Medium rows, `dotnet test` exits 0,
and every 🔴 High item has an assessment in UPGRADE_PLAN.md instead of an upgrade.
```

Why not simply "`--fail-on medium` exits 0"? Because `--fail-on` counts findings *at or above* the level, so any remaining High item would keep it failing, and the agent would be tempted to do a risky major upgrade just to satisfy the check. Criteria must describe what you actually want, not only what's easy to measure.

#### Example 3: backing a goal with hooks

The agent judges its own goal, so give it a referee it can't argue with:

| Guardrail | Kiro | Copilot | What it stops |
|---|---|---|---|
| Tests must pass before stopping | Stop hook printing `{"decision":"block",...}` | `agentStop` hook, same output | "Done!" with red tests |
| No destructive commands | [guardrails.json](../examples/starter-repo/.kiro/hooks/guardrails.json) → guard.cs (PreToolUse, exit 2) | [guardrails.json](../examples/starter-repo/.github/hooks/guardrails.json) → guard.cs (preToolUse) | `git reset --hard`, force pushes, `rm -rf` |
| Never delete tests | The rule in [implementer.json](../examples/starter-repo/.kiro/agents/implementer.json) (add it to `AGENTS.md` too) | The rule in [implementer.agent.md](../examples/starter-repo/.github/agents/implementer.agent.md) | Gaming the criteria |
| Human review | Draft MR ([Chapter 12](12-automations.md)) | Draft PR | Anything the checks missed |

The Stop hook from [Chapter 13](13-loops.md) (`require-tests.cs`) is exactly the right companion: the goal says what done means, and the hook makes sure "tests pass" can't be skipped.

### When to use it (and when not to)

| Use a goal when… | Don't, when… |
|---|---|
| You can list the acceptance criteria up front | You're still exploring what you want (use plan mode or a spec first) |
| A command can check most of them (tests, formatters, scanners) | Success is subjective ("make it look nicer") |
| The task takes several rounds of build-and-check | It's a one-line change |
| You've set a budget you're happy to spend | You can't afford to lose the credits if it gets stuck |

A good order is spec first ([Chapter 10](10-spec-driven-development.md)) to get the criteria, goal second to implement them, and review last.

### Common pitfalls

| Pitfall | What happens | Fix |
|---|---|---|
| Vague goal | The agent declares success on its own interpretation | Use checkable criteria with IDs |
| Unbounded budget | It loops on an unfixable error until the credits run out | Always set `--max` / `--max-autopilot-continues` / a credit cap |
| Gameable criteria | Tests go green because a test was deleted, skipped or its assertion loosened | Say "no test deleted, skipped or weakened", count tests, review the diff |
| Criteria that fight each other | "No Medium findings" but also "don't do major upgrades" | Make sure all criteria can be true at once |
| Hidden human checkpoints | The agent adds a package or changes an API that needed approval | Put "stop and ask" lines in the goal |
| Context exhaustion | Kiro stops the goal when the context is full | Split the goal, or use sub-agents ([Chapter 14](14-agent-graphs.md)) |
| Leftover changes | `/goal clear` keeps the files the agent changed | Work on a branch; `git switch` back if you give up |

## 🛠️ Try it yourself

1. In a copy of the starter repo, create a branch: `git switch -c goal/overdue`.
2. Write `goals/todo-due-dates.md` from the template above, using requirements 1–3 of the spec.
3. Run it with a small budget: `/goal --max 3 <your goal>` in Kiro CLI, or `copilot --autopilot --allow-all-tools --deny-tool='shell(git push)' --max-autopilot-continues 3 -p "$(cat goals/todo-due-dates.md)"`. **Expected:** the agent works through the tasks, runs `dotnet test` repeatedly, and either marks the goal complete or stops at the cap with a report of what's left.
4. Check the result yourself: `dotnet test`, then `git diff --stat main`. Did any test file shrink?
5. **Stretch:** add the `require-tests` Stop hook from [Chapter 13](13-loops.md), then deliberately write a goal with a conflicting criterion ("all tests pass" and "`Get_UnknownId_ReturnsNotFound` expects 200"). **Expected:** the agent can't satisfy both and stops at the cap or reports the conflict.

## 🧠 Quiz

**1. What's Kiro's default `/goal` iteration cap, and how do you raise it?**

<details><summary>Show answer</summary>

5 iterations. Raise it with `--max N`, for example `/goal --max 10 <objective>`.

</details>

**2. You cancel a Kiro goal with `/goal clear`. What happens to the files the agent already changed?**

<details><summary>Show answer</summary>

They stay. That's why you start a goal on a fresh branch.

</details>

**3. What is Copilot CLI's `/goal`, and which two caps can you put on it?**

<details><summary>Show answer</summary>

It's an alias of `/autopilot`. You can cap spend with `--max-ai-credits N` and continuations with `--max-autopilot-continues N` (set the latter explicitly, because the documented default conflicts).

</details>

**4. Your goal says "`dotnet test` passes". The agent reaches it by deleting a failing test. How do you prevent that next time?**

<details><summary>Show answer</summary>

Add a criterion such as "no test deleted, skipped or weakened" (and the test count must not go down), keep the rule in `AGENTS.md` and the implementer agent, and review the diff in a draft MR. A Stop hook helps with "tests must pass", but only criteria and review catch gaming.

</details>

**5. Which feature would you use to get the acceptance criteria for a goal, before you run it?**

<details><summary>Show answer</summary>

A spec ([Chapter 10](10-spec-driven-development.md)): its `requirements.md` holds EARS acceptance criteria with IDs, which become the goal's "done when" list.

</details>

## ✅ What you've learned

- A goal is an outcome, verifiable acceptance criteria and a budget, and the agent loops until the criteria hold or the budget runs out.
- Kiro CLI's `/goal` defaults to 5 iterations (`--max N`), can be steered with `Ctrl+S` and cancelled with `/goal clear`. Copilot CLI's `/goal` is autopilot with credit and continuation caps.
- Good goals use checks a tool can prove, set a scope, and include "stop and ask" checkpoints.
- Spec acceptance criteria make excellent goals, and hooks plus draft-MR review stop the agent from gaming them.
- Goals are the wrong tool when "done" is subjective or you're still working out what you want.

## 🔗 References

- [Kiro CLI /goal](https://kiro.dev/docs/cli/chat/goal/): syntax, `--max`, `/goal clear` and steering with `Ctrl+S`
- [Kiro CLI headless mode](https://kiro.dev/docs/cli/headless/): unattended runs
- [Kiro specs](https://kiro.dev/docs/specs/): EARS acceptance criteria
- [Kiro hook types](https://kiro.dev/docs/hooks/types/): `Stop` and `PreToolUse` hooks
- [Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): `/goal`, `/autopilot`, `--max-ai-credits`, modes
- [Copilot CLI autopilot](https://docs.github.com/en/copilot/concepts/agents/copilot-cli/autopilot): `--autopilot` and `--max-autopilot-continues`
- [Copilot hooks configuration](https://docs.github.com/en/copilot/reference/hooks-configuration): `agentStop` and `preToolUse`
- [Building effective agents (Anthropic)](https://www.anthropic.com/engineering/building-effective-agents): the autonomous agent pattern and stop conditions

## 🌟 The takeaway

> When you describe "done" precisely enough for a machine to check it, you stop being the agent's prompt-again button and start being its reviewer.

---

[⬅️ Previous](14-agent-graphs.md) · [🏠 Contents](../README.md) · [Next ➡️](16-agentic-design-patterns.md)
