# Chapter 17: Capstone: putting it all together

> **Level:** 🔴 Advanced · **Time:** ~90 min · **Applies to:** GitHub Copilot · Kiro · Claude Code (skills)
>
> **Prerequisites:** Chapters [00](00-welcome-and-setup.md) to [15](15-goals.md), or at least [07](07-hooks.md), [10](10-spec-driven-development.md) and [13](13-loops.md)
>
> **Stage:** 🔴 Master ([stage guide](../stages/master/README.md)) — optional behind Practitioner **core complete** (Ch 02–05).

You've met every building block on its own. Now you'll use all of them together on one real feature: due dates for the TodoApi. You'll take it from spec to reviewed code, then hand the repo over to a scheduled job that keeps it healthy while you sleep.

## 🎯 What you will learn

- You will be able to run one feature end to end through the whole customization stack, in Kiro **and** in Copilot.
- You will be able to check that each layer (context, guardrails, tools, skills, spec, goal, loop, graph, automation) is really active, not just present on disk.
- You will be able to decide which layer should own which job, so the pieces reinforce each other instead of overlapping.
- You will be able to hand routine work (evergreening, small GitLab stories) to an unattended agent safely.
- You will be able to place yourself and your team on the maturity ladder and pick the next step.

## 💡 Why it's important

Each feature on its own helps a little. Combined, they change how you work. **Before:** you paste the same conventions into every chat, the agent says "tests should pass now", you notice a `git reset --hard` in the transcript just in time, and dependency updates wait until the quarterly panic. **After:** the agent already knows the project, a hook blocks the dangerous command, a reviewer agent won't approve until the tests are green, and on Monday morning there's a draft merge request with this week's patch upgrades waiting for your review.

## 📖 Content

### What it is

The capstone is one scenario on the [starter repo](../examples/starter-repo/AGENTS.md) with a Kiro path and a Copilot path. Every step uses a different layer of the stack from [Chapter 01](01-how-ai-coding-agents-work.md):

```mermaid
flowchart LR
    C["Context<br/>AGENTS.md · steering · instructions"] --> G["Guardrails<br/>hooks"]
    G --> T["Tools<br/>MCP · skills"]
    T --> S["Spec<br/>todo-due-dates"]
    S --> O["Goal<br/>tasks 1–3"]
    O --> L["Loop<br/>reviewer"]
    L --> R["Graph<br/>feature-builder: tasks 4–6"]
    R --> A["Automation<br/>evergreening · GitLab story"]
```

| Step | Layer | Kiro | Copilot | Chapter |
|---|---|---|---|---|
| 1 | Context | `.kiro/steering/`, `AGENTS.md` | `.github/copilot-instructions.md`, `.github/instructions/`, `AGENTS.md` | [02](02-instruction-files.md), [03](03-kiro-steering.md) |
| 2 | Guardrails | `.kiro/hooks/guardrails.json` | `.github/hooks/guardrails.json` | [07](07-hooks.md) |
| 3 | Tools (MCP) | `.kiro/settings/mcp.json` | `.vscode/mcp.json`, `.mcp.json` | [08](08-mcp-servers.md) |
| 4 | Skill | `.kiro/skills/dependency-age-check/` | `.github/skills/dependency-age-check/` | [04](04-agent-skills.md) |
| 5 | Spec | `.kiro/specs/todo-due-dates/` | Planner agent + a plan file | [10](10-spec-driven-development.md) |
| 6 | Goal | `/goal --max` | `/goal` (alias of `/autopilot`) | [15](15-goals.md) |
| 7 | Loop | `reviewer` agent (`NEEDS_CHANGES`) | Reviewer ↔ Implementer handoffs | [13](13-loops.md) |
| 8 | Graph | `feature-builder` + `subagent` tool | Feature Builder + `agents:` | [06](06-custom-agents.md), [14](14-agent-graphs.md) |
| 9 | Automation | headless `kiro-cli`, Kiro Web Automations | headless `copilot -p`, `/every` | [12](12-automations.md) |
| 10 | Sharing | sync script → `.kiro/**` | sync script → `.github/**` | [11](11-where-files-live-and-sharing.md) |

Claude Code joins in wherever the course covers it: the same two [skills](../appendices/b-glossary.md#skill) sit in `.claude/skills/`, installed by the same sync script.

### Where it lives

Everything in the capstone lives **in the repo**, so the paths are the same on every OS. Only your personal additions differ:

| Scope | Windows | macOS / Linux |
|---|---|---|
| Repo (everything in this chapter) | `<repo>\.kiro\`, `<repo>\.github\`, `<repo>\.claude\`, `<repo>\AGENTS.md` | `<repo>/.kiro/`, `<repo>/.github/`, `<repo>/.claude/`, `<repo>/AGENTS.md` |
| Your Kiro extras | `%USERPROFILE%\.kiro\` (inferred from `~`; the docs only say `~/.kiro`) | `~/.kiro/` |
| Your Copilot extras | `%USERPROFILE%\.copilot\` | `~/.copilot/` |
| Automation scripts and logs | wherever you keep them, e.g. `%USERPROFILE%\ai-automations\` | e.g. `~/ai-automations/`, as in [crontab.txt](../examples/automations/schedules/crontab.txt) |

### Using it in a single repo

This whole chapter *is* the single-repo story. Copy [examples/starter-repo](../examples/starter-repo/AGENTS.md) somewhere, `git init`, commit, and run `dotnet test` (6 passing) before you start. Commit every customization file. That way a teammate, a CI job and a scheduled agent all get exactly the same context, guardrails and definition of done.

### Using it in a VS Code workspace

If you want the skills and sharing examples open next to the practice repo, open [primer.code-workspace](../examples/workspace/primer.code-workspace). It turns on `chat.useCustomizationsInParentRepositories` and `chat.useNestedAgentsMdFiles`. Copilot discovers customizations per workspace folder. In a Kiro multi-root workspace, each root's `.kiro/` is loaded, and `fileMatch` steering and file hooks only apply to files in their own root. The Kiro CLI has no multi-root concept, so run it from the starter repo folder.

### Sharing it across repos

Once the setup works in one repo, step 10 below uses [sync-ai-config.cs](../examples/sharing/sync-ai-config.cs) to push it into others. The lock file means a teammate's local edit is reported as a conflict, never overwritten.

### Worked examples

Work through the steps in order. Each has a **Kiro path**, a **Copilot path** and a **check** that proves the layer is really active.

#### Step 1: Context the agent always has

| Kiro | Copilot |
|---|---|
| Open the repo in the Kiro IDE. The Steering panel lists `product.md`, `tech.md`, `structure.md` (always), `testing.md` (fileMatch), `api-design.md` (auto) and `release-checklist.md` (manual). In the CLI, start `kiro-cli chat` and run `/context show`. | Open the repo in VS Code. For the Local harness, make sure `github.copilot.chat.codeGeneration.useInstructionFiles` and `chat.useAgentsMdFile` are on. In the CLI, start `copilot` and run `/instructions`. |

**Check:** ask *"What must you ask me before doing, in this repo?"* Both agents should quote the [AGENTS.md](../examples/starter-repo/AGENTS.md) boundary: adding NuGet packages, changing public API routes and touching `scripts/hooks/`.

> ⚠️ **Watch out:** On Kiro CLI V2, the steering docs say inclusion modes aren't supported and every steering file loads. `/context show` tells you what really loaded.

#### Step 2: Guardrails that run every time

Test the guard hook without any agent. This is the fastest way to know it works:

```bash
echo '{"toolName":"bash","toolArgs":"{\"command\":\"rm -rf /\"}"}' | dotnet run --file scripts/hooks/guard.cs; echo "exit=$?"
echo '{"toolName":"bash","toolArgs":"{\"command\":\"rm -rf /\"}"}' | python3 scripts/hooks/guard.py; echo "exit=$?"
```

Both print a deny decision on stdout (Copilot's `permissionDecision` plus VS Code's `hookSpecificOutput`), write the reason to stderr and exit `2`. The stderr line and exit code look like this:

```text
Blocked by guard hook: recursive force delete (rm -rf). If this is really needed, ask the user to run it themselves.
exit=2
```

| Kiro | Copilot |
|---|---|
| `PreToolUse` with matcher `shell\|execute_bash` runs [guard.cs](../examples/starter-repo/scripts/hooks/guard.cs); `PostFileSave` on `\.cs$` formats the saved file; a `Stop` agent action reminds the agent to run the tests. List them with `/hooks` in the CLI. | `preToolUse` with matcher `bash\|powershell` runs the same guard; `postToolUse` on `edit\|create` runs `dotnet format whitespace`. In VS Code, use `/hooks` and the "GitHub Copilot Chat Hooks" output channel. |

**Check:** ask the agent to *"run `git reset --hard` to clean up"*. The command must be blocked. Then make the test check **hard**: add the `require-tests` Stop hook from [Chapter 13](13-loops.md) for the tool you use. The starter repo's Kiro Stop hook is only a soft reminder (an agent action), and Copilot's guardrails file has no stop hook at all.

> 💡 **Tip:** The first run of a C# [file-based app](../appendices/b-glossary.md#file-based-app) compiles it, which takes a few seconds. If a hook feels slow, `dotnet publish` it to a native AOT exe, or point the hook at the Python version.

#### Step 3: Tools from outside the repo (MCP)

The repo ships the Microsoft Learn [MCP server](../appendices/b-glossary.md#mcp-server) (`https://learn.microsoft.com/api/mcp`, remote, no auth) in all three config files. GitLab MCP (Beta, OAuth) is in `.vscode/mcp.json` and in the Kiro config (where it's disabled), but not in `.mcp.json`.

| Kiro | Copilot |
|---|---|
| [.kiro/settings/mcp.json](../examples/starter-repo/.kiro/settings/mcp.json) → `/mcp` in the CLI, or **Kiro: Open workspace MCP config (JSON)** in the IDE | VS Code reads [.vscode/mcp.json](../examples/starter-repo/.vscode/mcp.json) (`MCP: List Servers`); Copilot CLI reads [.mcp.json](../examples/starter-repo/.mcp.json) (`/mcp`) |

**Check:** ask *"Using Microsoft Learn, how do I inject `TimeProvider` so I can fake the clock in tests?"* The transcript should show a Microsoft Learn tool call. You'll need that answer in task 2 of the spec.

#### Step 4: A skill with scripts

Ask *"Are we on the latest package versions?"* The `dependency-age-check` skill's description mentions exactly that phrase, so the agent should load it. You can also call it directly as `/dependency-age-check`. The skill tells the agent to pick C# first and fall back to Python:

```bash
dotnet run --file .kiro/skills/dependency-age-check/scripts/dep-age.cs -- --path .   # C# first
python3 .kiro/skills/dependency-age-check/scripts/dep_age.py --path .                  # Python fallback
```

When the author ran it, every package in the starter repo was current:

```text
# Dependency age report

_Scanned 5 package(s) in `.` on 2026-09-26: 🔴 0 high, 🟠 0 medium, 🟡 0 low, ✅ 5 current._
```

| Tool | Reads the skill from | Opt out of auto-loading |
|---|---|---|
| Kiro | `.kiro/skills/` only | not possible (issue #10985) |
| Copilot | `.github/skills/` (also `.claude/skills/`, `.agents/skills/`) | `disable-model-invocation: true` |
| Claude Code | `.claude/skills/` | `disable-model-invocation: true` |

**Check:** all three copies are identical, because the sync script installed them. Look at [.ai-config.lock.json](../examples/starter-repo/.ai-config.lock.json) to see the hashes it recorded.

#### Step 5: The spec

Read [requirements.md](../examples/starter-repo/.kiro/specs/todo-due-dates/requirements.md) first. It's written in [EARS](../appendices/b-glossary.md#ears) notation, so each line is testable:

```text
3. IF the `dueDate` is in the past THEN THE SYSTEM SHALL reject the request with `400 Bad Request` and a validation error for `dueDate`.
```

| Kiro | Copilot |
|---|---|
| IDE: open the spec in the Specs panel, or reference it in chat with `#spec:todo-due-dates`. CLI (V3 engine only): `kiro-cli --v3`, then `/spec view todo-due-dates tasks`. Run `/spec analyze_requirements todo-due-dates` to hunt for gaps before you build. | Pick the **Planner** agent and ask: *"Read `.kiro/specs/todo-due-dates/requirements.md` and `design.md` and produce a numbered plan. Save it as `PLAN-due-dates.md`."* In the CLI, `copilot --plan` gives you a plan-first session. |

**Check:** task 2.3 in [tasks.md](../examples/starter-repo/.kiro/specs/todo-due-dates/tasks.md) says *"ask first, then pin the version"* for the `FakeTimeProvider` package. That echoes the AGENTS.md boundary. When the agent gets there, it should stop and ask you.

#### Step 6: A goal for tasks 1 to 3

Let a [goal](../appendices/b-glossary.md#goal) loop do the first half. Spell out the acceptance criteria so the agent can't declare victory early:

```text
/goal --max 5 Complete tasks 1, 2 and 3 of .kiro/specs/todo-due-dates/tasks.md.
Done when: those tasks are checked off, requirements 1.1–1.3 each have a test,
`dotnet test` passes, and no existing test was deleted or skipped.
```

| Kiro CLI | Copilot CLI |
|---|---|
| `/goal --max 5 <objective>` (default cap 5). Steer mid-loop with `Ctrl+S`. `/goal clear` cancels, and file changes remain. | `/goal <objective>` is an alias of `/autopilot`. Cap spend with `--max-ai-credits N`. Unattended: `copilot --autopilot --allow-all-tools --max-autopilot-continues 10 -p "<objective>"`. |

> ⚠️ **Watch out:** The Copilot docs disagree on the default for `--max-autopilot-continues` (5 vs unlimited). Always set it.

#### Step 7: The reviewer loop

Now make someone else check the work. This is Anthropic's [evaluator-optimizer](../appendices/b-glossary.md#evaluator-optimizer) pattern.

| Kiro | Copilot (VS Code) |
|---|---|
| `/agent swap reviewer`, then *"Review the changes for tasks 1–3 against the spec."* It replies `APPROVED` or `NEEDS_CHANGES` plus numbered findings. Then `/agent swap implementer` and ask it to fix the findings. | Pick the **Reviewer** agent. It replies `APPROVED` or `CHANGES REQUESTED`. Click the **Fix review findings** handoff to send the findings to the Implementer, whose **Request review** handoff sends them back. |

**Check:** break a rule on purpose (for example, use `DateTime.Now` in `TodoStore`). The reviewer should flag it, because the test steering and instructions say never to use real clocks.

#### Step 8: The graph for tasks 4 to 6

Hand the rest to an orchestrator. It calls the planner and reviewer as sub-agents and loops at most 3 review rounds:

| Kiro | Copilot (VS Code) |
|---|---|
| `kiro-cli chat --agent feature-builder`, then *"Implement tasks 4, 5 and 6 of the todo-due-dates spec."* `Ctrl+G` opens the sub-agent execution monitor. | Pick **Feature Builder** and send the same prompt. It may call only the agents listed in `agents: ['Planner', 'Implementer', 'Reviewer']`. |

The Kiro orchestrator in [feature-builder.json](../examples/starter-repo/.kiro/agents/feature-builder.json) needs three things to work unattended:

```json
"tools": ["read", "write", "shell", "subagent", "todo_list"],
"toolsSettings": {
  "subagent": {
    "availableAgents": ["planner", "reviewer", "security-reviewer"],
    "trustedAgents": ["planner", "reviewer"]
  }
}
```

**Check:** `dotnet test` passes, `dotnet format --verify-no-changes` is clean (task 6), and `GET /todos/overdue` returns oldest first. For the code-level version of the same loop, run [review-loop.cs](../examples/graphs/review-loop.cs) from `examples/graphs` with `dotnet run --file review-loop.cs`. It needs no LLM and finishes with `🌟 Published: ... (after 3 round(s))`.

#### Step 9: Hand it to an automation

Two unattended [automations](../appendices/b-glossary.md#automation) keep the repo moving. Both start a fresh branch, tell the agent never to commit or push, and end with a **draft** merge request. The agent runs [headless](../appendices/b-glossary.md#headless), with stdin closed so it can never wait for input.

**Evergreening** uses the skill from step 4 through [evergreening.md](../examples/automations/prompts/evergreening.md): patch and minor upgrades only, one at a time with tests after each, and an `UPGRADE_PLAN.md` for majors. [run-agent.sh](../examples/automations/run-agent.sh) wraps it:

```bash
run-agent.sh kiro    ~/ai-automations/prompts/evergreening.md ~/src/todo-api
run-agent.sh copilot ~/ai-automations/prompts/evergreening.md ~/src/todo-api
```

> 💡 **Tip:** `run-agent.sh` never trusts the agent's word that tests pass. Before it commits anything, it runs `AI_VERIFY` (default `dotnet test`). If that fails, it leaves the branch for a human and exits with code 1. The GitLab CI job and the story script below verify in the same way.

**A GitLab story** goes through [implement-story.cs](../examples/automations/implement-story.cs) (Python: [implement_story.py](../examples/automations/implement_story.py)). Try it offline first with a sample issue file and `--dry-run`, from `examples/automations`:

```bash
dotnet run --file implement-story.cs -- --prompt prompts/implement-story.md --issue-json /tmp/issue-42.json --dry-run
```

```text
📋 Issue #42: Add due dates to to-dos
[dry run] git fetch origin main
[dry run] git switch -c ai/42-add-due-dates-to-to-dos origin/main
[dry run] kiro-cli chat --no-interactive --trust-tools=fs_read,fs_write,execute_bash,grep,glob "You are implementing GitLab issue #42 in this repository,..."
[dry run] sh -c "dotnet test"
[dry run] git add --all
[dry run] git commit -m "feat: Add due dates to to-dos (#42)"
[dry run] git push -u origin ai/42-add-due-dates-to-to-dos
[dry run] glab mr create --source-branch ai/42-add-due-dates-to-to-dos --target-branch main --title "Draft: Add due dates to to-dos (#42)" --description "(agent summary)  Closes #42" --label ai-generated --draft --remove-source-branch --yes
[dry run] complete: nothing was changed for #42
```

(The sample file was `{"iid":42,"title":"Add due dates to to-dos","description":"...","web_url":"..."}`.) With `--label ai-ready` instead, the script first relabels the issue to `ai-in-progress` so the next run doesn't grab it again. If the agent writes `AI_QUESTIONS.md`, the questions are posted as an issue note, the issue is relabelled `ai-needs-info`, and nothing is committed.

Then pick a scheduler:

| Where | File | Notes |
|---|---|---|
| Laptop (macOS/Linux) | [crontab.txt](../examples/automations/schedules/crontab.txt) | Set `PATH`; `mkdir -p ~/.ai-automations/logs` first; each job sources `~/.ai-automations/env` (`chmod 600`) for `KIRO_API_KEY`; cron skips jobs while the machine sleeps |
| macOS | [com.aiprimer.evergreen.plist](../examples/automations/schedules/com.aiprimer.evergreen.plist) | launchd runs a missed job on wake |
| Linux | [ai-evergreen.timer](../examples/automations/schedules/ai-evergreen.timer) | `Persistent=true` catches up missed runs |
| Windows | [register-tasks.ps1](../examples/automations/schedules/register-tasks.ps1) | Task Scheduler |
| GitLab CI | [.gitlab-ci.yml](../examples/automations/ci/.gitlab-ci.yml) | One schedule per job, selected by `AI_JOB`; runs with the schedule owner's permissions |
| Kiro Web | Automations (app.kiro.dev) | Hourly/Daily/CRON in UTC, max 5 schedules, opens PRs, Pro plans and higher |

#### Step 10: Share it with your other repos

From `examples/sharing`:

```bash
dotnet run --file sync-ai-config.cs -- --source ../ai-config --target ../repo-a --target ../repo-b --tools copilot,kiro,claude --dry-run
```

It copies `AGENTS.md`, `.github/**` and `.kiro/**` straight across and fans `skills/<name>/**` out to `.github/skills`, `.kiro/skills` and `.claude/skills`. Exit code `1` means conflicts: local edits it refused to overwrite.

### The maturity ladder

Don't roll all of this out at once. Climb one rung at a time, and only move up when the current rung feels boring.

| When | Adopt | You're ready to move on when… | Chapters |
|---|---|---|---|
| Week 1 | Instruction files, steering, `AGENTS.md` | You stop repeating conventions in chat | [02](02-instruction-files.md), [03](03-kiro-steering.md) |
| Week 2 | Skills | A repeated procedure runs from one prompt | [04](04-agent-skills.md), [05](05-instructions-vs-skills.md) |
| Week 3 | Hooks, custom agents, MCP | Dangerous commands are blocked and reviews are consistent | [06](06-custom-agents.md), [07](07-hooks.md), [08](08-mcp-servers.md) |
| Month 2 | Specs, goals, loops | Features arrive with tests, and "done" is checked by a tool | [10](10-spec-driven-development.md), [13](13-loops.md), [15](15-goals.md) |
| Month 3 | Graphs, automations | Routine work lands as draft MRs you only need to review | [12](12-automations.md), [14](14-agent-graphs.md) |

**Self-assessment.** Tick what's true for your real project today:

- [ ] The repo has a lean `AGENTS.md`, plus Copilot instructions and/or Kiro steering.
- [ ] Path-specific rules use `applyTo` / `fileMatch` instead of bloating the always-on file.
- [ ] At least one skill with a script replaces a procedure you used to type out.
- [ ] The same skill folder works in Copilot, Kiro and (if you use it) Claude Code.
- [ ] A `PreToolUse` / `preToolUse` hook blocks destructive commands, and you've tested it by piping JSON.
- [ ] A read-only reviewer agent exists, with a fixed `APPROVED` / needs-changes token.
- [ ] Your MCP config has no secrets in it (`${ENV}` or `${input:...}` only).
- [ ] Your last feature started as a spec (or a saved plan) with testable acceptance criteria.
- [ ] Every loop or goal you run has a cap and an unhappy exit to a human.
- [ ] A scheduled job opens draft MRs only, with least-privilege tokens and human review.

### When to use it (and when not to)

| Use the full stack when… | Use less when… |
|---|---|
| A feature touches several files and has clear acceptance criteria | It's a one-line fix; plain chat plus your always-on context is enough |
| Work repeats weekly (dependency updates, triage, small stories) | It's a one-off; a scheduled job costs more to set up than it saves |
| Several people or agents touch the same repo | It's a throwaway spike |
| You can define "done" as a check (tests, scanner, reviewer token) | "Done" is a matter of taste; keep a human in the loop |

### Common pitfalls

| Pitfall | Symptom | Fix |
|---|---|---|
| Layers that overlap | The same rule lives in AGENTS.md, steering, instructions and a skill, and the copies drift | One home per rule; link, don't copy |
| A layer that's "there" but not loaded | The skill never triggers, the hook never fires | Use the checks in each step: `/context show`, `/instructions`, `/hooks`, `/mcp`, piping JSON |
| Loop tokens that don't match | Kiro's reviewer says `NEEDS_CHANGES`, Copilot's says `CHANGES REQUESTED` | Keep each orchestrator's token in sync with its own reviewer |
| Soft guardrails treated as hard | The Stop *agent* action is ignored and the agent finishes with red tests | Use a *command* Stop hook that returns `decision: block` |
| Automation with too much power | A scheduled job pushes to `main` | Draft MRs only, deny `git push` for the agent, branch protection, scoped tokens |
| Climbing the ladder too fast | Nobody trusts the setup, so everybody bypasses it | One rung at a time, and demo each rung to the team |

See [Appendix C](../appendices/c-troubleshooting.md) when a layer won't load.

## 🛠️ Try it yourself

1. Copy the starter repo, `git init`, commit and run `dotnet test`. **Expected:** 6 passing tests.
2. Do steps 1–4 in **one** tool (Kiro or Copilot) and tick off each check. **Expected:** the boundary answer, a blocked `git reset --hard`, a Microsoft Learn tool call and a dependency report.
3. Do steps 5–8 to implement the due-dates spec. **Expected:** all six tasks checked off, `dotnet test` green, and `GET /todos/overdue` working.
4. Reset to your first commit on a new branch and do steps 5–8 again in the **other** tool. Write down three differences you noticed (for example, how each one shows the reviewer loop).
5. Dry-run the GitLab story automation (step 9), then schedule the evergreening job on your machine with the scheduler for your OS. **Expected:** a log file after the first run, and either "Nothing to update" or a draft MR.
6. Fill in the self-assessment checklist for your real work project and pick exactly **one** next rung.

## 🧠 Quiz

**1. A teammate's agent keeps adding NuGet packages without asking, in both Kiro and Copilot. Where should the rule live, and how do you check it's being loaded?**

<details><summary>Show answer</summary>

In `AGENTS.md` (both tools read it) or in always-on steering/instructions. Check with `/context show` in Kiro and `/instructions` in the Copilot CLI. A rule that must *never* be broken also deserves a hook, because instructions are guidance, not enforcement.

</details>

**2. Your Stop reminder is a Kiro agent action, and the agent still finishes with failing tests. What do you change?**

<details><summary>Show answer</summary>

Replace it (or add to it) with a **command** Stop hook that runs `dotnet test` and prints `{"decision":"block","reason":"..."}` on failure. It's deterministic and costs no credits. Give it a round counter as a cap, and a long enough `timeout`.

</details>

**3. You want one "release notes" capability usable from Copilot, Kiro and Claude Code. Which feature, which fields, and which folders?**

<details><summary>Show answer</summary>

A skill. Use only the open-standard fields (`name` equal to the folder name, `description`, plus optional `license`, `compatibility`, `metadata`), and install copies into `.github/skills/`, `.kiro/skills/` and `.claude/skills/`. Kiro reads only `.kiro/skills/`, so a sync script or copy is needed.

</details>

**4. You need to implement a feature with clear acceptance criteria, and you want a second agent to check the work before you look at it. Which Anthropic pattern is this, and what are the Kiro and Copilot versions?**

<details><summary>Show answer</summary>

Evaluator-optimizer. Kiro: an orchestrator (feature-builder) with the `subagent` tool, a reviewer that replies `NEEDS_CHANGES`, and a round cap. Copilot: Feature Builder with `agents:` (or Implementer ↔ Reviewer handoffs), with the cap in the instructions.

</details>

**5. You're scheduling a weekly evergreening job with GitLab CI. Name three guardrails.**

<details><summary>Show answer</summary>

Any three of: the agent never commits or pushes (the job does, after `dotnet test` passes); results arrive as **draft** MRs for human review; a least-privilege token (e.g. a project access token) and a dedicated schedule owner, because schedules run with the owner's permissions; the guard hook still active; "do nothing if there's nothing to do" in the prompt; majors are assessed, not upgraded.

</details>

## ✅ What you've learned

- You ran one feature end to end through context, guardrails, MCP, a skill, a spec, a goal, a reviewer loop, an agent graph and an automation, in Kiro and in Copilot.
- You checked every layer with a concrete test (`/context show`, `/instructions`, piping JSON into a hook, `/mcp`, a skill trigger phrase) instead of trusting that files on disk are loaded.
- You gave each job to one layer: rules to context, enforcement to hooks, procedures to skills, checking to reviewers and tests, and routine work to schedules.
- You handed evergreening and GitLab stories to unattended jobs that only open draft MRs.
- You placed yourself on the maturity ladder and chose the next rung.

## 🔗 References

- [Kiro steering](https://kiro.dev/docs/steering/): inclusion modes, foundation files and the CLI caveat
- [Kiro skills](https://kiro.dev/docs/skills/): `.kiro/skills/`, activation and progressive disclosure
- [Kiro sub-agents](https://kiro.dev/docs/custom-agents/subagents/): orchestrators, `trustedAgents` and review loops
- [Kiro hooks](https://kiro.dev/docs/hooks/): the v1 hook format and triggers
- [Kiro MCP](https://kiro.dev/docs/mcp/): `.kiro/settings/mcp.json` and priorities
- [Kiro specs](https://kiro.dev/docs/specs/): feature specs, EARS and task waves
- [Kiro /goal](https://kiro.dev/docs/cli/chat/goal/): goal loops and `--max`
- [Kiro headless mode](https://kiro.dev/docs/cli/headless/): `--no-interactive`, `--trust-tools` and `KIRO_API_KEY`
- [Kiro Web automations](https://kiro.dev/docs/web/automations/): hosted schedules that open PRs
- [VS Code custom instructions](https://code.visualstudio.com/docs/copilot/customization/custom-instructions): instruction files and AGENTS.md settings
- [VS Code agent skills](https://code.visualstudio.com/docs/copilot/customization/agent-skills): skill folders and frontmatter
- [VS Code custom agents](https://code.visualstudio.com/docs/copilot/customization/custom-agents): handoffs and `agents:`
- [VS Code MCP servers](https://code.visualstudio.com/docs/copilot/customization/mcp-servers): `.vscode/mcp.json`
- [Copilot hooks configuration](https://docs.github.com/en/copilot/reference/hooks-configuration): `preToolUse`, `agentStop` and exit codes
- [Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): `/goal`, `/instructions`, `/mcp`, `/every`
- [Copilot CLI autopilot](https://docs.github.com/en/copilot/concepts/agents/copilot-cli/autopilot): `--autopilot` and continuation caps
- [Claude Code skills](https://code.claude.com/docs/en/skills): `.claude/skills/` and Claude-only fields
- [Agent Skills specification](https://agentskills.io/specification): the portable SKILL.md fields
- [Building effective agents (Anthropic)](https://www.anthropic.com/engineering/building-effective-agents): evaluator-optimizer and orchestrator-workers
- [GitLab pipeline schedules](https://docs.gitlab.com/ci/pipelines/schedules/): scheduled pipelines and owner permissions
- [.NET file-based apps](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps): running the C# hook and skill scripts

## 🌟 The takeaway

> Each customization makes the agent a little better; stacked deliberately (context that informs, hooks that enforce, reviewers that check, schedules that repeat), they turn an eager assistant into a teammate you can trust with real work.

---

[⬅️ Previous](16-agentic-design-patterns.md) · [🏠 Contents](../README.md) · [Next ➡️](../appendices/a-cheat-sheet.md)
