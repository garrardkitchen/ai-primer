# Chapter 13: Loops

> **Level:** 🔴 Advanced · **Time:** ~40 min · **Applies to:** GitHub Copilot · Kiro · Claude Code (concepts)
>
> **Prerequisites:** [Chapter 06](06-custom-agents.md), [Chapter 07](07-hooks.md)
>
> **Stage:** 🔴 Master ([stage guide](../stages/master/README.md)) — optional behind Practitioner **core complete** (Ch 02–05).

Every agent already runs in a loop: think, call a tool, look at the result, repeat. In this chapter you take control of that loop. You decide what "done" means, who checks it, and when the loop must give up.

## 🎯 What you will learn

- You will be able to name the main loop types: the inner agent loop, reviewer (evaluator-optimizer) loops, stop-hook loops, re-run loops, timer/monitor loops and autopilot continuation.
- You will be able to build a reviewer loop in both Kiro (sub-agents) and Copilot (handoffs and an orchestrator agent).
- You will be able to write a Stop hook, for both tools, that refuses to let the agent finish until `dotnet test` passes.
- You will be able to design stop conditions and caps so a loop always ends, and ends cheaply.
- You will be able to spot the classic failure patterns: oscillation, gaming the check, and runaway cost.

## 💡 Why it's important

Without a deliberate loop, the agent decides it's done when it *feels* done. You've probably seen it: "All tests should pass now!" when nobody ran them. With a deliberate loop, "done" is a fact that a tool checks: tests are green, the reviewer said `APPROVED`, the scanner is clean. The agent keeps going until that's true, and a cap stops it before it burns an afternoon of credits going round in circles.

## 📖 Content

### What it is

A [loop](../appendices/b-glossary.md#loop) repeats a step until a **stop condition** is met. The [agent loop](../appendices/b-glossary.md#agent-loop) from [Chapter 01](01-how-ai-coding-agents-work.md) is the innermost one. Everything in this chapter wraps another loop around it.

```mermaid
flowchart LR
    B["Body<br/>agent does work"] --> C{"Check<br/>tests · reviewer · scanner"}
    C -- "met" --> D["Done"]
    C -- "not met" --> K{"Cap reached?"}
    K -- no --> F["Feedback<br/>goes into the next round"] --> B
    K -- yes --> H["Stop and ask a human"]
```

Every safe loop has the same five parts:

| Part | Question it answers | Example |
|---|---|---|
| Body | What work repeats? | Implement, fix findings |
| Check (the oracle) | How do we *know* it's done? | `dotnet test` exit code, `APPROVED` from a reviewer |
| Feedback | What does the next round learn? | Failing test output, numbered review findings |
| Stop condition | When do we stop happily? | Check passes |
| Cap (backstop) | When do we stop unhappily? | 3 rounds, 10 continues, N credits |

#### The loop types

| Loop | Who repeats | Built-in cap | Covered in |
|---|---|---|---|
| Inner agent loop | The agent, per request | Context window | [Chapter 01](01-how-ai-coding-agents-work.md) |
| Reviewer loop ([evaluator-optimizer](../appendices/b-glossary.md#evaluator-optimizer)) | Implementer ↔ reviewer | Kiro: `max_iterations` 1–10 | This chapter |
| Stop-hook loop | A hook refuses to let the agent finish | Copilot: 8 consecutive blocks; Kiro: none documented | This chapter |
| Re-run loop | A script re-runs the same prompt | Whatever your script says | This chapter |
| Timer / monitor loop | A timer or watcher wakes the agent | Your schedule | This chapter, [Chapter 12](12-automations.md) |
| Autopilot continuation | Copilot CLI keeps going by itself | `--max-autopilot-continues` | This chapter |
| Goal loop | The agent iterates until criteria are met | Kiro `/goal --max`, Copilot `--max-ai-credits` | [Chapter 15](15-goals.md) |
| Code-level loop | A workflow graph edge points backwards | Your code | [Chapter 14](14-agent-graphs.md) |

Anthropic's "Building effective agents" calls the reviewer loop **evaluator-optimizer**: one model generates, another evaluates and gives feedback, round after round. It fits "when clear criteria exist and iteration measurably helps". If you can't write the criteria down, a loop won't save you.

### Where it lives

| Loop mechanism | Windows | macOS / Linux |
|---|---|---|
| Kiro reviewer/orchestrator agents | `.kiro\agents\*.json` (repo), `%USERPROFILE%\.kiro\agents\` (inferred) | `.kiro/agents/*.json`, `~/.kiro/agents/` |
| Kiro Stop hooks | `.kiro\hooks\*.json`, `%USERPROFILE%\.kiro\hooks\` (inferred) | `.kiro/hooks/*.json`, `~/.kiro/hooks/` |
| Copilot handoffs and orchestrators | `.github\agents\*.agent.md`, `%USERPROFILE%\.copilot\agents\` (inferred) | `.github/agents/*.agent.md`, `~/.copilot/agents/` |
| Copilot `agentStop` hooks | `.github\hooks\*.json`, `%USERPROFILE%\.copilot\hooks\` | `.github/hooks/*.json`, `~/.copilot/hooks/` |
| Autopilot and `/goal` settings | Copilot CLI flags per run | same |
| Re-run and code-level loops | Your scripts (e.g. [review-loop.cs](../examples/graphs/review-loop.cs)) | same |

### Using it in a single repo

Commit the loop definitions with the code: the reviewer agents in `.kiro/agents/` and `.github/agents/`, and the Stop hooks in `.kiro/hooks/` and `.github/hooks/`. Then everyone (and every scheduled job from [Chapter 12](12-automations.md)) gets the same definition of "done". The starter repo already has the reviewer pair and a soft Stop hook; you'll add a hard one below.

### Using it in a VS Code workspace

- Handoffs show up in chat with their `label`, and you choose when to take the next step. That makes a handoff chain a human-in-the-loop loop.
- VS Code Local harness hooks need Workspace Trust and `chat.useHooks` (on by default). Copilot-format hook files (numeric `version`, camelCase events) are mapped, but the payloads still use the Local schema, so test a Stop hook in the harness you actually use.
- In a Kiro multi-root workspace, each root's `.kiro/` is loaded. The documented "same root only" rule is for file triggers.

### Sharing it across repos

Put a loop you want everywhere, like "never finish with red tests", at user level: `~/.kiro/hooks/` or `~/.copilot/hooks/`. Share reviewer agents through the ai-config sync approach or org-level agents in [Chapter 11](11-where-files-live-and-sharing.md).

### Worked examples

#### Example 1: the reviewer loop in Kiro

The starter repo's [feature-builder.json](../examples/starter-repo/.kiro/agents/feature-builder.json) is an orchestrator. Its prompt spells out the loop and the cap:

```json
"prompt": "... 3) Ask the reviewer sub-agent to review the change. 4) If it replies NEEDS_CHANGES, fix the findings and ask for another review. Stop after 3 review rounds and ask the user for help.",
"tools": ["read", "write", "shell", "subagent", "todo_list"],
"toolsSettings": {
  "subagent": {
    "availableAgents": ["planner", "reviewer", "security-reviewer"],
    "trustedAgents": ["planner", "reviewer"]
  }
}
```

The [reviewer.json](../examples/starter-repo/.kiro/agents/reviewer.json) evaluator must answer with a fixed token: `APPROVED` or `NEEDS_CHANGES` followed by numbered findings. A fixed token is what makes the loop machine-checkable. Notice that feature-builder implements the plan itself; the separate [implementer.json](../examples/starter-repo/.kiro/agents/implementer.json) is there for the human-in-the-loop version, where you switch between `implementer` and `reviewer` yourself with `/agent swap`.

Kiro's sub-agent docs also describe **review loops** as part of a sub-agent pipeline, with three fields:

| Field | Meaning | Rule |
|---|---|---|
| `target` | The stage to re-run | A stage can't target itself; two stages can't loop to each other (A→B→A) |
| `trigger` | Output text that starts another round | At least 4 characters, e.g. `NEEDS_CHANGES` |
| `max_iterations` | The cap | 1–10 |

The docs don't show a file format for these fields, so describe the loop in your prompt and check the plan Kiro shows you (in the CLI, `Ctrl+G` opens the sub-agent execution monitor):

```text
Use the feature-builder agent. Run the reviewer after each implementation round.
If the reviewer's reply contains NEEDS_CHANGES, run another implementation round
with its findings. At most 3 rounds, then stop and summarise what is still open.
```

> ⚠️ **Watch out:** Sub-agents that need approval fail fast in non-interactive runs. List them in `trustedAgents`, as feature-builder does for `planner` and `reviewer`.

#### Example 2: the reviewer loop in Copilot

In VS Code, handoffs wire the loop directly into the agent files. The [implementer](../examples/starter-repo/.github/agents/implementer.agent.md) has a "Request review" handoff to the Reviewer (with `send: true`), and the [reviewer](../examples/starter-repo/.github/agents/reviewer.agent.md) has one back (with `send: false`; [Chapter 06](06-custom-agents.md) explains the field):

```yaml
# reviewer.agent.md
tools: ['read', 'search', 'execute']
handoffs:
  - label: Fix review findings
    agent: Implementer
    prompt: Address every finding in the review above, then run the tests.
    send: false
```

Each round needs you to pick the handoff, so you are the cap. To remove that step, use the [Feature Builder](../examples/starter-repo/.github/agents/feature-builder.agent.md) orchestrator, which calls the others as [subagents](../appendices/b-glossary.md#subagent) and caps the loop in its instructions:

```markdown
4. If the Reviewer replies `CHANGES REQUESTED`, send the findings back to the Implementer, then review again.
   Stop after **3** review rounds and ask the user for help instead of looping forever.
```

| | Kiro | Copilot (VS Code) |
|---|---|---|
| Evaluator | `reviewer` sub-agent | `Reviewer` agent |
| Loop token | `NEEDS_CHANGES` | `CHANGES REQUESTED` |
| Human-in-the-loop version | `/agent swap` between `implementer` and `reviewer` each round | Handoffs between the agents |
| Automated version | feature-builder + `subagent` tool | Feature Builder + `agents:` allow-list |
| Cap | `max_iterations` (1–10) and the prompt | The orchestrator's instructions |

> 💡 **Tip:** The two tools use different tokens in the starter repo. If you copy a reviewer between tools, update the orchestrator's token too, or the loop never triggers.

#### Example 3: a Stop hook that blocks until tests pass

The starter repo's Kiro [guardrails.json](../examples/starter-repo/.kiro/hooks/guardrails.json) has a *soft* Stop hook: an agent action that asks the agent to run the tests. It costs credits and the agent can still finish with red tests. A *hard* version runs `dotnet test` itself and blocks.

Both tools accept the same stdout to block a stop:

```json
{"decision":"block","reason":"`dotnet test` is failing. Fix the failures, then finish."}
```

The `reason` becomes the next prompt. Copilot ends the loop after **8** consecutive blocks. Kiro doesn't document a cap, so the script below counts rounds itself.

**Exercise script, C#** (save as `scripts/hooks/require-tests.cs`; it's not shipped in the examples):

```csharp
#!/usr/bin/env -S dotnet --
// require-tests.cs: Stop hook. Blocks finishing until `dotnet test` passes (max 3 blocks per session).
using System.Diagnostics;
using System.Text.Json;

var input = Console.In.ReadToEnd();
using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(input) ? "{}" : input);
var root = doc.RootElement;
// Kiro sends session_id, Copilot sends sessionId.
var session = root.TryGetProperty("session_id", out var k) ? k.GetString()
            : root.TryGetProperty("sessionId", out var c) ? c.GetString() : "default";
var counter = Path.Combine(Path.GetTempPath(), $"require-tests-{session}.count");
var round = File.Exists(counter) ? int.Parse(File.ReadAllText(counter)) + 1 : 1;
if (round > 3) { File.Delete(counter); return 0; }       // backstop: let it stop, a human takes over

using var test = Process.Start(new ProcessStartInfo("dotnet", "test") { RedirectStandardOutput = true })!;
var output = test.StandardOutput.ReadToEnd();
test.WaitForExit();
if (test.ExitCode == 0) { File.Delete(counter); return 0; }  // green: allow the stop

File.WriteAllText(counter, round.ToString());
using var w = new Utf8JsonWriter(Console.OpenStandardOutput());  // AOT-safe, no reflection
w.WriteStartObject();
w.WriteString("decision", "block");
w.WriteString("reason", $"`dotnet test` is failing (block {round} of 3). Fix it, don't delete tests:\n{output[^Math.Min(1500, output.Length)..]}");
w.WriteEndObject();
return 0;
```

**Python** (`scripts/hooks/require_tests.py`), same behaviour:

```python
#!/usr/bin/env python3
import json, os, subprocess, sys, tempfile

data = json.loads(sys.stdin.read() or "{}")
session = data.get("session_id") or data.get("sessionId") or "default"
counter = os.path.join(tempfile.gettempdir(), f"require-tests-{session}.count")
round_ = int(open(counter).read()) + 1 if os.path.exists(counter) else 1
if round_ > 3:
    os.remove(counter); sys.exit(0)
test = subprocess.run(["dotnet", "test"], capture_output=True, text=True, stdin=subprocess.DEVNULL)
if test.returncode == 0:
    if os.path.exists(counter): os.remove(counter)
    sys.exit(0)
open(counter, "w").write(str(round_))
print(json.dumps({"decision": "block",
                  "reason": f"`dotnet test` is failing (block {round_} of 3). Fix it, don't delete tests:\n{test.stdout[-1500:]}"}))
```

**Wire it up in both tools.** Kiro (`.kiro/hooks/require-tests.json`):

```json
{
  "version": "v1",
  "hooks": [{
    "name": "Block finishing until tests pass",
    "trigger": "Stop",
    "action": { "type": "command", "command": "dotnet run --file scripts/hooks/require-tests.cs" },
    "timeout": 300
  }]
}
```

Copilot (`.github/hooks/require-tests.json`):

```json
{
  "version": 1,
  "hooks": {
    "agentStop": [{
      "type": "command",
      "bash": "dotnet run --file scripts/hooks/require-tests.cs",
      "powershell": "dotnet run --file scripts/hooks/require-tests.cs",
      "cwd": ".",
      "timeoutSec": 300
    }]
  }
}
```

Note the timeouts: Kiro defaults to 60 seconds and Copilot to 30, and `dotnet test` plus the first compile of a file-based app can take longer. In Copilot a timeout is fail-open, so a too-short timeout quietly disables your loop. For speed, `dotnet publish` the script to a native AOT exe, or point the hook at the Python version.

#### Example 4: the re-run loop

Sometimes the simplest loop is a script that runs the same headless prompt again until a check passes. People often nickname this a "Ralph" loop. Each round starts with a fresh context, and the files on disk carry the progress forward.

```csharp
// rerun.cs (sketch): re-run a headless Kiro prompt until the tests pass, max 5 rounds.
using System.Diagnostics;

var prompt = File.ReadAllText("prompts/fix-tests.md");
for (var round = 1; round <= 5; round++)
{
    Run("kiro-cli", "chat", "--no-interactive", "--trust-tools=fs_read,fs_write,execute_bash", prompt);
    if (Run("dotnet", "test") == 0) { Console.WriteLine($"✅ green after {round} round(s)"); return 0; }
}
Console.Error.WriteLine("❌ still red after 5 rounds; leaving it for a human");
return 1;

static int Run(string file, params string[] args)
{
    var psi = new ProcessStartInfo(file) { RedirectStandardInput = true };
    foreach (var a in args) psi.ArgumentList.Add(a);          // no shell, no quoting bugs
    using var p = Process.Start(psi)!;
    p.StandardInput.Close();                                  // never wait for keyboard input
    p.WaitForExit();
    return p.ExitCode;
}
```

```python
# rerun.py (sketch): the same loop in Python
import subprocess, sys
prompt = open("prompts/fix-tests.md").read()
for round_ in range(1, 6):
    subprocess.run(["kiro-cli", "chat", "--no-interactive", "--trust-tools=fs_read,fs_write,execute_bash", prompt], stdin=subprocess.DEVNULL)
    if subprocess.run(["dotnet", "test"], stdin=subprocess.DEVNULL).returncode == 0:
        print(f"✅ green after {round_} round(s)"); sys.exit(0)
sys.exit("❌ still red after 5 rounds; leaving it for a human")
```

For Copilot, swap the agent line for `copilot -p <prompt> --allow-all-tools --no-ask-user -s`.

#### Example 5: autopilot continuation and timer loops

Copilot CLI's **autopilot** mode keeps working without asking until the task is complete, an error happens, you press `Ctrl+C`, or it hits the cap:

```bash
copilot --autopilot --allow-all-tools --deny-tool='shell(git push)' --max-autopilot-continues 10 -p "Make dotnet test pass"
```

> ⚠️ **Watch out:** The docs disagree on the default for `--max-autopilot-continues`: the concept page and CLI 1.0.64 help say 5, the command reference says unlimited. Always set it explicitly. The docs' own example uses `--yolo` (all tools, paths and URLs); prefer `--allow-all-tools` plus deny rules.

**Timer and monitor loops** wake an agent on a schedule or an event:

| Tool | Tool or command | What it does |
|---|---|---|
| Kiro Crew | `monitor_start` | Sets up a timer loop |
| Kiro Crew | `monitor_watch` | Watches a PR (gh, glab, az or Bitbucket) and wakes only when something changes |
| Kiro Crew | `monitor_inspect`, `monitor_stop` | Inspect and end loops |
| Copilot CLI | `/every 1h PROMPT`, `/after 30m PROMPT` | Repeat or delay a prompt (experimental) |
| Copilot CLI | `/pr auto` | Drive a PR until it's green |

For timers that must survive a reboot, use a real scheduler ([Chapter 12](12-automations.md)).

### When to use it (and when not to)

| Use a loop when… | Skip it when… |
|---|---|
| A tool can check the result (tests, linters, scanners) | "Done" is a matter of taste |
| Feedback is specific (failing test, numbered findings) | The only feedback would be "try again" |
| One more round usually helps | The first answer is usually right; a loop just adds cost |
| You can set a sensible cap | You can't afford to be wrong about the cap |

Start with a human-in-the-loop version (handoff buttons, asking the reviewer yourself). Automate it once you've seen a few rounds behave.

### Common pitfalls

| Failure pattern | What it looks like | Fix |
|---|---|---|
| **Gaming the check** | Tests go green because the agent deleted or skipped them | Say "never delete or skip a failing test" (the implementer agent does), review diffs, and protect test folders with a hook |
| **Oscillation** | Round 3 undoes round 2's fix; findings flip-flop | Pass the full finding history forward, make the evaluator's criteria explicit, and cap low (3 rounds) |
| **No exit** | The loop runs until the credits run out | Always have a cap *and* an unhappy exit that hands over to a human |
| **Fail-open timeouts** | A slow Copilot hook times out and the loop silently stops working | Raise `timeoutSec`/`timeout`, or precompile the script |
| **Token mismatch** | The reviewer says `CHANGES REQUESTED` but the loop waits for `NEEDS_CHANGES` | Use one token per tool, and document it in both agents |
| **Vague evaluator** | "Looks mostly fine, maybe tweak naming" never converges | Give the evaluator a checklist and a fixed reply format |
| **Unfixable failure** | The network is down, so tests fail forever | Let the script distinguish "tests failed" from "couldn't run", and stop on the second |
| **Nothing to do** | A loop runs rounds on an already-green repo | Check first; exit immediately if the condition already holds |

## 🛠️ Try it yourself

1. In your copy of the starter repo, create `scripts/hooks/require-tests.cs` (or the Python version) and the hook file for the tool you use, from Example 3.
2. Test the hook by piping JSON, without an agent: `echo '{"session_id":"t1"}' | dotnet run --file scripts/hooks/require-tests.cs`. **Expected:** no output while the tests pass.
3. Break a test on purpose (change an expected value in `tests/TodoApi.Tests/TodoEndpointsTests.cs`) and run step 2 again. **Expected:** a `{"decision":"block",...}` line with the failing test output. Run it three more times: the first two block again, and the last one (the fourth call in total) prints nothing, because the cap lets the agent stop.
4. Revert your change, start a chat, and ask the agent: "In `Get_UnknownId_ReturnsNotFound`, change the expected status code to 200 OK." **Expected:** the agent makes the change and tries to finish, your hook blocks it with the failing test output, and the agent reverts the change or explains the conflict instead of finishing with red tests.
5. **Stretch:** ask Kiro's feature-builder (or Copilot's Feature Builder) to add a small feature and watch the reviewer rounds. How many did it take?

## 🧠 Quiz

**1. What are the five parts of a safe loop?**

<details><summary>Show answer</summary>

Body, check (the oracle), feedback, stop condition and a cap. The cap is the backstop that ends the loop even when the check never passes.

</details>

**2. What must a Stop hook print to keep the agent working, in both Kiro and Copilot? What happens to the `reason`?**

<details><summary>Show answer</summary>

`{"decision":"block","reason":"..."}`. The reason is sent to the agent as the next prompt, so make it specific (for example, the failing test output).

</details>

**3. What's the range of `max_iterations` for a Kiro sub-agent review loop, and which loop shapes are not allowed?**

<details><summary>Show answer</summary>

1–10. A stage can't loop to itself, and two stages can't loop to each other (A→B→A).

</details>

**4. Your Copilot Stop hook runs `dotnet test` but the agent sometimes finishes with red tests anyway. The hook has `timeoutSec: 30`. What's going on?**

<details><summary>Show answer</summary>

The hook times out, and in Copilot a timeout is fail-open, so the stop is allowed. Raise `timeoutSec` or precompile the script.

</details>

**5. You want Copilot CLI to keep working unattended on a task but never run more than ten continuations. Which flags, and why set the number explicitly?**

<details><summary>Show answer</summary>

`--autopilot --max-autopilot-continues 10` (plus tool permissions such as `--allow-all-tools` and `--deny-tool`). The docs disagree on the default (5 vs unlimited), so an explicit value is the only safe choice.

</details>

## ✅ What you've learned

- The main loop types are inner, reviewer (evaluator-optimizer), stop-hook, re-run, timer/monitor, autopilot, goal and code-level loops, and each wraps the agent loop.
- A reviewer loop works in Kiro with an orchestrator, a `subagent` tool, `trustedAgents` and a fixed `NEEDS_CHANGES` token; in Copilot with handoffs or a Feature Builder orchestrator.
- A command Stop hook printing `{"decision":"block"}` makes "tests pass" a hard requirement in both tools, with your own round counter as the cap.
- Every loop needs a machine-checkable stop condition, specific feedback, a cap and an unhappy exit to a human.
- Gaming the check, oscillation, fail-open timeouts and token mismatches are the classic loop failures, and each has a simple fix.

## 🔗 References

- [Kiro sub-agents](https://kiro.dev/docs/custom-agents/subagents/): isolation, DAGs, review loops, `trustedAgents`
- [Kiro hook types](https://kiro.dev/docs/hooks/types/): the `Stop` trigger and `decision: block`
- [Kiro hook actions](https://kiro.dev/docs/hooks/actions/): command vs agent actions and timeouts
- [Copilot hooks configuration](https://docs.github.com/en/copilot/reference/hooks-configuration): `agentStop`, the 8-block runaway guard, fail-open timeouts
- [VS Code hooks](https://code.visualstudio.com/docs/copilot/customization/hooks): Local harness hooks, `chat.useHooks`, Workspace Trust
- [VS Code custom agents](https://code.visualstudio.com/docs/copilot/customization/custom-agents): `handoffs` and `agents:`
- [Copilot CLI autopilot](https://docs.github.com/en/copilot/concepts/agents/copilot-cli/autopilot): `--autopilot` and `--max-autopilot-continues`
- [Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): `/every`, `/after`, `/pr auto`
- [Kiro Crew](https://kiro.dev/docs/crew/): monitor loops
- [Building effective agents (Anthropic)](https://www.anthropic.com/engineering/building-effective-agents): the evaluator-optimizer pattern

## 🌟 The takeaway

> A loop turns "I think I'm done" into "the tests say I'm done", and a cap makes sure it's you, not your credit balance, who decides when to give up.

---

[⬅️ Previous](12-automations.md) · [🏠 Contents](../README.md) · [Next ➡️](14-agent-graphs.md)
