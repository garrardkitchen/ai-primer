# Chapter 01: How AI coding agents work

> **Level:** 🟢 Beginner · **Time:** ~25 min · **Applies to:** GitHub Copilot · Kiro · Claude Code
>
> **Prerequisites:** [Chapter 00](00-welcome-and-setup.md)

Before you customize an agent, it helps to know what's going on inside one. This chapter gives you the mental model that makes every later chapter click: the loop, the context window, and the layers of customization you can add on top.

## 🎯 What you will learn

- You will be able to explain the difference between an LLM and an agent.
- You will be able to draw the agent loop and say what happens at each step.
- You will be able to list what gets loaded into an agent's context window, and when.
- You will be able to explain why adding more instructions can make an agent worse.
- You will be able to place every customization feature in the course on the "customization stack" and name its chapter.
- You will be able to say what an agent harness is and why it changes which files get read.

## 💡 Why it's important

Without a mental model, customizing an agent feels like superstition: you add another line to the instructions file and hope. Before: "I told it three times to run the tests, why does it keep forgetting?" After: "That rule sits in an always-on file that's already crowded, and a rule isn't a guarantee anyway. It belongs in a hook." Once you can picture what's in the agent's context and what it can do with it, you can predict its behaviour and pick the right tool for the job.

## 📖 Content

### What it is

#### LLM vs agent

An [LLM](../appendices/b-glossary.md#llm) (large language model) turns text into more text. On its own it can't open your files, run `dotnet test` or look anything up. It only sees the text you give it.

An [agent](../appendices/b-glossary.md#agent) wraps an LLM in a program that gives it [tools](../appendices/b-glossary.md#tool) (read a file, edit a file, run a command, search the web) and runs it in a loop until the task is done. Anthropic calls the building block an [augmented LLM](../appendices/b-glossary.md#augmented-llm): an LLM plus retrieval, tools and memory.

| | LLM on its own | Coding agent |
|---|---|---|
| Input | the text you paste in | your prompt plus files, instructions and tool results it gathers itself |
| Can act? | no, it only answers | yes: reads, edits, runs commands |
| Steps | one reply | many steps in a loop |
| Knows your repo? | only what you paste | whatever it reads, plus the instructions you give it |
| Examples | a plain chat completion | Copilot agent mode, Copilot CLI, Kiro IDE and CLI, Claude Code |

Anthropic also separates **workflows**, where the steps are fixed in code, from **agents**, where the model decides its own next step. You'll meet both in chapters 06, 13 and 14.

#### The agent loop

Every coding agent runs some version of the same [agent loop](../appendices/b-glossary.md#agent-loop):

```mermaid
flowchart LR
    A["Your prompt"] --> B["Read context<br/>(instructions, files, history)"]
    B --> C["Plan the next step"]
    C --> D["Call a tool<br/>(read, edit, run, search)"]
    D --> E["Observe the result"]
    E --> F{"Done?"}
    F -- "no" --> B
    F -- "yes" --> G["Answer you"]
```

1. **Read context.** The agent starts with everything already in its context: the system prompt, your instructions, your message.
2. **Plan.** The model decides what to do next, for example "I need to see `Program.cs`".
3. **Call a tool.** It asks the harness to run a tool: read a file, edit it, run `dotnet test`.
4. **Observe.** The tool's output (file contents, test results, an error) is added to the context.
5. **Repeat or stop.** The loop continues until the model decides it's done, something fails, you interrupt it, or a cap is reached.

Both tools give the model similar built-in tools, with slightly different names:

| Job | Copilot tool alias | Kiro tool tag |
|---|---|---|
| Read files | `read` | `read` |
| Change files | `edit` | `write` |
| Run commands | `execute` | `shell` |
| Search the code | `search` | (no separate tag listed) |
| Fetch from the web | `web` | `web` |
| Delegate to another agent | `agent` | `subagent` |
| Keep a to-do list | `todo` | `todo_list` |

Extra tools come from [MCP servers](../appendices/b-glossary.md#mcp-server) (chapter 08), which connect the agent to things like documentation, issue trackers and databases.

#### Context window and tokens

Models read text as [tokens](../appendices/b-glossary.md#token): small chunks of text, often a word or part of a word. The [context window](../appendices/b-glossary.md#context-window) is the maximum number of tokens the model can consider at once. Everything the agent "knows" in this moment has to fit in it: your rules, the files it has read, every tool result so far, and the conversation.

Two consequences matter a lot:

- **Nothing is remembered between sessions** unless it's written down in a file that gets loaded again. That's exactly what instruction files, steering and skills are for.
- **Space is shared.** A 600-line instructions file leaves less room for the code the agent actually needs to read.

#### What gets loaded into context

| What | When it's loaded | Example in TodoApi | Chapter |
|---|---|---|---|
| System prompt | always, written by the tool (a custom agent adds its own) | Copilot's or Kiro's built-in prompt | 06 |
| Always-on instructions | every request | `.github/copilot-instructions.md`, `AGENTS.md`, Kiro `product.md` / `tech.md` / `structure.md` | 02, 03 |
| Path-specific instructions | when the agent works on matching files | `csharp.instructions.md` (`applyTo: '**/*.cs'`), Kiro `testing.md` (`fileMatch`) | 02, 03 |
| Skill metadata | at startup, for every skill | `name` and `description` of `release-notes` and `dependency-age-check` | 04 |
| On-demand content | when your request matches its description | a skill's `SKILL.md` body, `api-design.instructions.md`, Kiro `api-design.md` (`auto`) | 04, 05 |
| Tool definitions | at startup | built-in tools plus every MCP tool you enable | 08 |
| Conversation | as you chat | your messages and the agent's replies | - |
| Tool results | as the loop runs | the contents of `Program.cs`, the output of `dotnet test` | - |

#### Why "more instructions" can hurt

It's tempting to fix every bad answer by adding a rule. Here's why that backfires:

1. **Context cost.** Always-on text is paid for on *every* request, even when it's irrelevant. It competes with the code and tool results the agent needs.
2. **Conflicting rules.** VS Code combines all instruction sources and warns you not to depend on any file order or precedence. The Copilot CLI docs say that when a repo-wide and a path-specific instruction conflict, which one wins is non-deterministic.
3. **Rules aren't guarantees.** An instruction is a request to the model, and the model can still skip it. If something must happen every time, use a [hook](../appendices/b-glossary.md#hook) (chapter 07), which runs as code whether the model agrees or not.
4. **Too many tools.** Every MCP tool adds its definition to the context. VS Code caps a request at 128 tools, and Kiro offers Tool Search and Powers so tools load only when needed (chapter 08).

> 💡 **Tip:** Keep always-on files short and universal. Move anything that only applies sometimes into a path-specific instruction, an `auto` steering file or a skill.

#### Progressive disclosure

[Progressive disclosure](../appendices/b-glossary.md#progressive-disclosure) is how skills stay cheap. Instead of loading everything up front, the agent loads information in three levels:

```mermaid
flowchart LR
    L1["Level 1: metadata<br/>name + description<br/>~100 tokens, every skill, at startup"] -->|"request matches"| L2["Level 2: SKILL.md body<br/>recommended under 5,000 tokens"]
    L2 -->|"instructions point to it"| L3["Level 3: resources<br/>scripts/, references/, assets/<br/>only when used"]
```

Copilot, Claude Code and Kiro all follow the [Agent Skills](https://agentskills.io/specification) standard here. A file in the skill folder that `SKILL.md` never references is never loaded. Some instruction features borrow the same idea: a Copilot `.instructions.md` file with only a `description`, and a Kiro steering file with `inclusion: auto`, both load only when the request matches.

#### The customization stack

Every feature in this course adds one layer to what the agent sees or can do:

| Layer | What it gives the agent | GitHub Copilot | Kiro | Claude Code | Chapter |
|---|---|---|---|---|---|
| Always-on context | rules for every request | `copilot-instructions.md`, `AGENTS.md` | `always` steering, `AGENTS.md` | `CLAUDE.md` | [02](02-instruction-files.md), [03](03-kiro-steering.md) |
| On-demand context | knowledge loaded when relevant | skills, `applyTo` and description-only instructions | skills, `fileMatch` and `auto` steering | skills, `.claude/rules` | [04](04-agent-skills.md), [05](05-instructions-vs-skills.md) |
| Personas | a role with its own prompt, tools and model | `.agent.md` custom agents | `.kiro/agents/` custom agents | - | [06](06-custom-agents.md) |
| Deterministic automation | code that always runs at set moments | `.github/hooks/*.json` | `.kiro/hooks/*.json` | `.claude/settings.json` hooks | [07](07-hooks.md) |
| Tools | connections to outside systems | MCP (`.vscode/mcp.json`, `.mcp.json`) | MCP (`.kiro/settings/mcp.json`), Powers | MCP (`.mcp.json`) | [08](08-mcp-servers.md) |
| Protocols | agents talking to other agents (A2A) and editors driving agents (ACP) | `copilot --acp` | `kiro-cli acp` | - | [09](09-agent-protocols.md) |
| Structured process | a plan before code | Planner agent, plan mode | specs in `.kiro/specs/` | - | [10](10-spec-driven-development.md) |
| Autonomy | work without you watching | autopilot, `/fleet`, `/goal`, cloud agent | sub-agents, `/goal`, Web automations | - | [12](12-automations.md)–[15](15-goals.md) |
| Design patterns | named ways to combine all of the above (RAG, evaluator-optimizer, fan-out…) | all of the above | all of the above | - | [16](16-agentic-design-patterns.md) |

A "-" means this course doesn't cover it for that tool.

#### Harnesses: the program around the model

The [agent harness](../appendices/b-glossary.md#agent-harness) is the program that runs the loop. It builds the prompt, decides which files to load, offers the tools, asks you for permission, and runs your hooks. The same model behaves differently in different harnesses, because each one reads different files.

In VS Code, the **Session Target** control picks the harness:

| Session Target | Where it runs | Reads user-level files from | Worth knowing |
|---|---|---|---|
| Local | VS Code's extension host | VS Code profile storage | prompt files still work here, but Local "will be removed in a future release" |
| Copilot | the Agent Host process | `~/.copilot` | uses the same hook implementation as the Copilot CLI |
| Claude / Codex | the Agent Host process | `~/.claude` (for Claude) | Claude-format files |
| Cloud | the provider's cloud agent | the repository (plus org-level settings on GitHub) | ends in a pull request |

Kiro has several surfaces too:

| Kiro surface | Reads | Worth knowing |
|---|---|---|
| IDE | project `.kiro/` and global `~/.kiro/` | the full feature set, including spec correctness properties |
| CLI | project `.kiro/` (from the current folder) and `~/.kiro/` | the default engine is V2; `--v3` opts into the V3 engine |
| Web | project `.kiro/` from the repo only, never `~/.kiro/` | global steering isn't available |
| Mobile | steering and skills only | built-in agents only |

> ⚠️ **Watch out:** When a file "isn't loading", the first question is always *which harness am I in?* A file in `~/.copilot/instructions/` works for the Copilot harness but not for VS Code's Local harness, and Kiro Web never reads your global `~/.kiro/` folder.

### Where it lives

This chapter is about concepts, so there's nothing to install. As a first orientation, each tool has a project folder and a user folder:

| Scope | Windows | macOS / Linux |
|---|---|---|
| Copilot, project | `.github\` in the repo | `.github/` in the repo |
| Copilot, user (Agent Host and CLI) | `%USERPROFILE%\.copilot\` | `~/.copilot/` |
| Kiro, project | `.kiro\` in the repo | `.kiro/` in the repo |
| Kiro, user | `%USERPROFILE%\.kiro\` (inferred from `~`; the docs only say `~/.kiro`) | `~/.kiro/` (move it with `KIRO_HOME`) |
| Claude Code, project | `.claude\` and `CLAUDE.md` in the repo | `.claude/` and `CLAUDE.md` in the repo |
| Claude Code, user | `%USERPROFILE%\.claude\` | `~/.claude/` |
| Cross-tool | `AGENTS.md` in the repo | `AGENTS.md` in the repo |

Every feature chapter has its own detailed table, and chapter 11 brings them all together.

### Using it in a single repo

The most useful habit you can build is checking what's actually loaded instead of guessing:

| Tool | How to see what's loaded |
|---|---|
| Kiro CLI | `/context show` lists loaded steering, skills and other context; `/hooks` lists active hooks; `/mcp` shows MCP servers; `/config` (V3 only) shows a read-only summary with a Source column (`local`, `cloud`) |
| Kiro IDE | the Kiro panel lists steering, skills, hooks and specs |
| Copilot CLI | `/instructions` views and toggles instruction files; `/skills list` lists skills; `/mcp` lists servers |
| VS Code | `Chat: Open Customizations` opens the Agent Customizations editor; `Developer: Open Agent Debug Logs` shows diagnostics |

### Using it in a VS Code workspace

By default VS Code only discovers customization files inside the folders you have open. In a multi-root workspace each folder brings its own `.github/` files, and the Kiro IDE loads each root's `.kiro/` folder. The Kiro CLI has no multi-root concept: it looks for `.kiro/` from the folder you start it in. Chapter 11 covers the details.

### Sharing it across repos

Not covered here. See chapter 11, [Where files live and how to share them](11-where-files-live-and-sharing.md).

### Worked examples

#### Example 1: one request, traced through the loop

You open the practice repo and ask: *"Add a test that `DELETE /todos/{id}` returns 404 for an unknown id."* Here's roughly what happens (illustrative; the exact steps vary from run to run):

| Step | Copilot (VS Code, agent mode) | Kiro (IDE) |
|---|---|---|
| Context at start | system prompt, `copilot-instructions.md`, `AGENTS.md`, skill metadata | system prompt, `product.md`, `tech.md`, `structure.md`, `AGENTS.md`, skill metadata |
| Plan | "Find the endpoint and the existing tests" | same |
| Tool: read | reads `src/TodoApi/Program.cs`, sees `todos.MapDelete("/{id:int}", ...)` | same |
| Tool: read | reads `tests/TodoApi.Tests/TodoEndpointsTests.cs` | same |
| New context | `csharp.instructions.md` and `tests.instructions.md` match the files it's working on | `testing.md` (`fileMatch` on `tests/**/*.cs`) is added |
| Tool: edit | adds `Delete_UnknownId_ReturnsNotFound` | same |
| Tool: run | `dotnet test`, because `AGENTS.md` says so | same |
| Observe | 7 tests pass | same |
| Answer | summarises the change | same |

Notice how the rules arrived *just in time*: the test conventions only entered the context once the agent touched a test file.

#### Example 2: a rule vs a guarantee

`AGENTS.md` asks agents never to force-push. That's a request. The starter repo also has a `preToolUse` hook that runs [guard.cs](../examples/starter-repo/scripts/hooks/guard.cs) before every shell command. That's a guarantee, because the harness runs it whatever the model thinks. You can try the hook yourself, no agent needed, by piping in the JSON a harness would send (C# first):

```bash
cd scripts/hooks
echo '{"toolName":"bash","toolArgs":"{\"command\":\"rm -rf /\"}"}' | dotnet run --file guard.cs; echo "exit=$?"
```

```text
{"permissionDecision":"deny","permissionDecisionReason":"Blocked by guard hook: recursive force delete (rm -rf). ...", ...}
Blocked by guard hook: recursive force delete (rm -rf). If this is really needed, ask the user to run it themselves.
exit=2
```

The Python version, [guard.py](../examples/starter-repo/scripts/hooks/guard.py), gives the same answer:

```bash
echo '{"toolName":"bash","toolArgs":"{\"command\":\"rm -rf /\"}"}' | python3 guard.py; echo "exit=$?"
```

Exit code `2` means "block" in both Copilot's hook format and Kiro's. The script also prints a deny decision as JSON (`permissionDecision` for Copilot, `hookSpecificOutput` for VS Code's Local harness), so each harness gets an answer in the shape it reads. A harmless command such as `dotnet test` exits with `0` and is allowed. Chapter 07 explains every line.

#### Example 3: progressive disclosure in a real skill

The [dependency-age-check](../examples/skills/dependency-age-check/SKILL.md) skill shows all three levels. Level 1 is its frontmatter, which is all the agent sees until you ask about outdated packages:

```yaml
---
name: dependency-age-check
description: Find outdated NuGet, PyPI and npm dependencies and classify them as High (major behind), Medium (minor behind) or Low (patch behind), then plan the upgrades. Use when asked about outdated packages, evergreening, dependency updates, upgrade planning or "are we on the latest versions?".
---
```

Level 2 is the body, which loads when your request matches. Level 3 is a reference file that the body only pulls in when it's needed:

```markdown
For each **High** item, follow
[references/upgrade-assessment.md](references/upgrade-assessment.md), which explains how to
grade the impact, show before/after code, and propose an implementation order.

Only load that file when there is at least one High finding.
```

### When to use it (and when not to)

Use this mental model every time an agent surprises you. Ask three questions:

1. **What was in its context?** Check with `/context show`, `/instructions` or the Agent Customizations editor.
2. **Was it a rule or a guarantee?** If it must always happen, it's a hook, not an instruction.
3. **Which harness ran it?** Local, Agent Host, CLI, cloud and Kiro Web each read different files.

You don't need to think about tokens for small, one-off questions. It matters once your instruction files grow, or when you add many skills or MCP servers.

### Common pitfalls

| Pitfall | What actually happens | Better |
|---|---|---|
| Expecting the agent to remember yesterday's chat | each session starts fresh | write lasting rules into instruction or steering files |
| Editing instructions in the middle of a Copilot CLI session | the CLI picks up changes only in a new or resumed session | restart or resume the session |
| Assuming every harness reads the same files | Local, Agent Host, CLI and Web read different user-level folders | check the harness first |
| Trusting Kiro CLI inclusion modes blindly | the docs conflict: one page says the CLI loads all steering files regardless of mode | run `/context show` and see for yourself (chapter 03) |
| Using an instruction for a must-have rule | the model may skip it | use a hook (chapter 07) |
| Scripts that print huge output | harnesses truncate long tool output (roughly 10–30K characters) | print short, structured output |
| Assuming a subagent knows the conversation | VS Code subagents get no parent history; Kiro sub-agents have their own context window | pass what it needs in the delegation prompt |

## 🛠️ Try it yourself

1. In your `todo-api` copy, start `kiro-cli` and run `/context show`. **Expected:** you see the steering files from `.kiro/steering/` and `AGENTS.md`. Note whether `testing.md` is listed even though you haven't touched a test file (see the CLI caveat in chapter 03).
2. Start `copilot` in the same folder and run `/instructions`. **Expected:** `.github/copilot-instructions.md`, the files in `.github/instructions/` and `AGENTS.md` are listed.
3. In VS Code, run `Chat: Open Customizations`. **Expected:** the Agent Customizations editor shows the instructions, agents, skills and hooks it discovered in the repo.
4. Run the guard hook by hand as in Example 2, once with `rm -rf /` and once with `dotnet test`. **Expected:** exit codes `2` and `0`.
5. Ask either agent for the DELETE test from Example 1 and watch the tool calls go by. **Expected:** it reads `Program.cs` and the test file, adds a test and runs `dotnet test`, and 7 tests pass.

## 🧠 Quiz

**1. What turns an LLM into an agent?**

<details><summary>Show answer</summary>

Tools plus a loop. A harness lets the model call tools (read, edit, run, search), feeds the results back into its context, and repeats until the task is done.

</details>

**2. Name three things that take up space in the context window.**

<details><summary>Show answer</summary>

Any three of: the system prompt, always-on instructions or steering, skill metadata, tool definitions, the conversation, and tool results such as file contents and command output.

</details>

**3. Your team's `copilot-instructions.md` has grown to 600 lines and answers are getting worse. Why might that be?**

<details><summary>Show answer</summary>

Always-on text is loaded on every request, so it crowds out the code the agent needs. A long file also tends to contain conflicting rules, and the tools don't guarantee which one wins. Move the specific parts into path-specific instructions or skills.

</details>

**4. The agent must *never* run `git push --force`, no exceptions. Which layer of the stack do you use?**

<details><summary>Show answer</summary>

Deterministic automation: a hook (chapter 07), such as the starter repo's `guard.cs` `preToolUse` hook. An instruction is only a request; a hook runs as code every time.

</details>

**5. Your personal file in `~/.copilot/instructions/` works in the Copilot CLI, but VS Code ignores it. What's the first thing to check?**

<details><summary>Show answer</summary>

The harness. The Copilot harness (Agent Host) reads `~/.copilot`, but VS Code's Local harness uses VS Code profile storage instead. Check the Session Target.

</details>

## ✅ What you've learned

- An LLM only produces text; an agent adds tools and a loop.
- The agent loop is: read context → plan → call a tool → observe → repeat.
- The context window holds the system prompt, instructions, skill metadata, tool definitions, the conversation and tool results.
- More instructions cost context, can conflict, and are still not guarantees.
- The customization stack runs from always-on context up to autonomy, with a chapter for each layer.
- The harness decides which files get read, so always check which one you're in.

## 🔗 References

- [Building effective agents](https://www.anthropic.com/engineering/building-effective-agents): Anthropic on the augmented LLM, workflows vs agents, and agent patterns
- [Agent harnesses](https://code.visualstudio.com/docs/agents/concepts/agent-harnesses): VS Code's Local, Copilot, Claude, Codex and Cloud harnesses
- [VS Code customization overview](https://code.visualstudio.com/docs/copilot/customization/overview): discovery, the Agent Customizations editor and debug logs
- [VS Code custom instructions](https://code.visualstudio.com/docs/copilot/customization/custom-instructions): how instruction sources combine
- [VS Code agent tools](https://code.visualstudio.com/docs/copilot/agents/agent-tools): built-in tools and the per-request tool limit
- [Custom agents configuration (GitHub)](https://docs.github.com/en/copilot/reference/custom-agents-configuration): Copilot tool aliases such as `read`, `edit`, `execute`
- [Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): `/instructions`, `/skills`, `/mcp`
- [Agent Skills specification](https://agentskills.io/specification): progressive disclosure and the SKILL.md format
- [Kiro configuration](https://kiro.dev/docs/configuration/): scopes, paths and which surfaces read what
- [Kiro custom agents configuration reference](https://kiro.dev/docs/custom-agents/configuration-reference/): Kiro tool tags such as `read`, `write`, `shell`
- [Kiro steering](https://kiro.dev/docs/steering/): inclusion modes and the CLI caveat

## 🌟 The takeaway

> Once you can picture what's in the agent's context and what it's allowed to do, you stop hoping it behaves and start designing how it behaves.

---

[⬅️ Previous](00-welcome-and-setup.md) · [🏠 Contents](../README.md) · [Next ➡️](02-instruction-files.md)
