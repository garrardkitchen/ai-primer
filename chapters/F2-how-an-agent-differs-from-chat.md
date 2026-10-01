# Chapter F2: How an agent differs from Chat

> **Level:** 🟢 Beginner · **Time:** ~45 min · **Applies to:** GitHub Copilot · Kiro · Claude Code
>
> **Prerequisites:** [Chapter F1](F1-what-ai-means-here.md)
>
> **Stage:** ⚪ Foundations ([stage guide](../stages/foundations/README.md))

Chat gives you one completion. A **coding agent** can read your repo, run commands, and loop until the task is done. This chapter is the bridge into [Chapter 01](01-how-ai-coding-agents-work.md) — same ideas, without the harness encyclopaedia.

## 🎯 What you will learn

- You will be able to contrast a Chat completion with a coding agent.
- You will be able to name tools / tool use (function calling) and sketch the think → act → observe ([ReAct](../appendices/b-glossary.md#react)) loop.
- You will be able to explain what a context window holds and what [context engineering](../appendices/b-glossary.md#context-engineering) means at a high level.
- You will be able to contrast grounding with hallucination.
- You will be able to recognise memory, permissions and computer-use (out of scope) vocabulary for later chapters.

## 💡 Why it's important

Before: you paste whole files into Chat, get a patch that does not compile, and paste again. After: you let an agent **observe** the repo and tests, and you judge the work by tool results — not by how neat the prose looks. That is the skill this whole primer builds on.

## 📖 Content

### What it is

#### Chat vs agent

| | Chat-style LLM | Coding agent |
|---|---|---|
| Input | whatever you paste or type | your prompt **plus** files and tool results it gathers |
| Actions | none (text only) | [tools](../appendices/b-glossary.md#tool): read, edit, run, search, … |
| Steps | usually one reply | many steps in a [loop](../appendices/b-glossary.md#agent-loop) |
| Knows your repo? | only what you pasted | whatever it reads this session |
| Examples | browser Chat, "ask" without tools | Copilot agent mode / CLI, Kiro IDE / CLI, Claude Code |

An [LLM](../appendices/b-glossary.md#llm) still sits in the middle. The agent is the **program around it**: tools + loop + (later) your instructions and hooks.

#### Tools

A tool is a capability the harness exposes to the model, for example:

- read or edit a file
- run a shell command (`dotnet test`)
- search the workspace or the web
- call an MCP server (later — [Chapter 08](08-mcp-servers.md))

The model does not magically see disk. It **requests** a tool; the harness runs it; the result is pasted back into the prompt as text.


#### Agentic vocabulary

Names you will hear constantly — keep them thin for now; the glossary holds the longer definitions.

| Term | In one line | More |
|---|---|---|
| **[Tool use](../appendices/b-glossary.md#tool-use)** / **[function calling](../appendices/b-glossary.md#function-calling)** | Model requests an action; harness runs it; result returns as text | This chapter; [Ch 16](16-agentic-design-patterns.md#1-augmented-llm-and-tool-use) |
| **[ReAct](../appendices/b-glossary.md#react)** | Reason + Act: the classic name for think → act → observe | Same loop as above |
| **[Context engineering](../appendices/b-glossary.md#context-engineering)** | Deliberately choosing what enters the context window (and what stays out) | [Ch 01](01-how-ai-coding-agents-work.md) |
| **[Memory](../appendices/b-glossary.md#memory)** | Session = this chat; repo = files you commit; long-term = retrieved later | [Ch 16](16-agentic-design-patterns.md#14-memory) |
| **[Permissions](../appendices/b-glossary.md#permissions)** / allowlists | Allow, deny or ask before a tool runs | [F4](F4-evals-safety-and-trust.md), [Ch 07](07-hooks.md) |
| **[Computer use](../appendices/b-glossary.md#computer-use)** | Driving a GUI/browser like a person — **out of scope** here | [F4](F4-evals-safety-and-trust.md) |

#### The loop: think → act → observe

```mermaid
flowchart LR
    T["Think<br/>(plan next step)"] --> A["Act<br/>(call a tool)"]
    A --> O["Observe<br/>(tool result)"]
    O --> D{"Done?"}
    D -- "no" --> T
    D -- "yes" --> R["Reply to you"]
```

Same story as Chapter 01's full agent loop, trimmed to three verbs:

1. **Think** — decide the next step from current context.
2. **Act** — call a tool.
3. **Observe** — read the tool output (file contents, test log, error).

Repeat until the model stops, you interrupt, or a limit is hit. Chapter 01 expands this and maps Copilot / Kiro tool names.

#### Context window

The [context window](../appendices/b-glossary.md#context-window) is the token budget for *everything* the model can see on this turn: system text, your rules, the conversation, and every tool result so far.

Two practical consequences (detail in Chapter 01):

- Sessions do not keep a secret long-term memory unless something is **written to a file** that loads again.
- Huge pastes and huge always-on files crowd out the code the agent needs.

#### Grounding vs hallucination

| Term | Meaning here |
|---|---|
| **Grounding** | the reply is tied to something observed: a file the agent read, a test log, a doc page, your pasted snippet |
| **Hallucination** | plausible text that is not backed by those observations (invented APIs, fake citations, wrong file paths) |

Agents reduce hallucination risk **when they use tools** — but they can still skip a tool or misread output. Your job is to prefer answers that cite observations ("`dotnet test`: 6 passed") over vibes.

> 💡 **Tip:** Ask "What did you read or run?" If the agent cannot point to a tool result, treat the claim as unverified ([Chapter F3](F3-good-prompting-and-evaluation.md)).

#### Bridge to Chapter 01

Chapter 01 keeps this mental model and adds the **customization stack** (instructions, skills, hooks, MCP, …) and a light harness note. Skip dense Session Target / OS path tables on first read — they live in [Chapter 11](11-where-files-live-and-sharing.md).

### Where it lives

| Piece | Where |
|---|---|
| Chat UI | browser or IDE chat without repo tools |
| Agent | IDE agent mode, agent CLI, or Claude Code in a folder |
| Project cues | `AGENTS.md`, `.github/`, `.kiro/` (loaded once you customise — Chapters 02–03) |

### Using it in a single repo

Once you have the TodoApi practice copy ([QUICKSTART](../QUICKSTART.md) Day 0 or [Chapter 00](00-welcome-and-setup.md)), open **one** agent on that folder and ask:

> What does this repo do, and how do I run its tests?

**Expected:** it reads `AGENTS.md` (and maybe project files) and mentions `dotnet test` — that is grounding via tools, not a lucky guess.

### Using it in a VS Code workspace

Same loop. Multi-root and harness path details wait for Chapter 11; for Foundations, open a single folder.

### Sharing it across repos

Not yet. Chapter 11 covers sharing customization files.

### Worked examples

#### Example 1: same question, two modes

Question: *"Does `DELETE /todos/{id}` return 404 for an unknown id?"*

| Mode | Likely behaviour |
|---|---|
| Plain Chat, no files | guesses from generic ASP.NET knowledge — may be wrong for *your* code |
| Agent in TodoApi | reads `Program.cs` / tests, maybe runs `dotnet test` — answer grounded in this repo |

#### Example 2: observe or it did not happen

If the agent claims "all tests pass" but you never saw a `dotnet test` tool call, ask it to run the tests. Observation beats assertion.

### When to use it (and when not to)

- **Use an agent** when the task needs your repo, commands, or multi-step edits.
- **Use plain Chat** for small conceptual questions with no private code (and still verify).
- **Do not** paste secrets into either. Prefer agents that read local files over pasting production config into a browser.

### Common pitfalls

| Pitfall | What actually happens | Better |
|---|---|---|
| Pasting the whole solution into Chat | blows the context; still no `dotnet test` | open an agent on the repo |
| Trusting a plan with no tool calls | ungrounded completion | require read/run steps |
| Assuming yesterday's chat is remembered | new session, empty memory | write rules into files (Chapter 02+) |
| Diving into harness tables on Day 1 | overwhelm | Chapter 01 skim + Chapter 11 later |

## 🛠️ Try it yourself

1. If you do not yet have `~/src/todo-api` (or `$HOME\src\todo-api`), do [QUICKSTART Day 0](../QUICKSTART.md#day-0-4560-min) steps 1–2 first (copy TodoApi, `dotnet test`).
2. In **one** tool (Copilot agent mode **or** Kiro), ask: *"How do I run the tests in this repo?"*
3. Watch for a tool call that reads `AGENTS.md` or runs a command.
4. **Expected:** the answer mentions `dotnet test` and you can see it came from the repo, not thin air.
5. **Optional callout:** repeat in the other tool later for contrast — not required for Foundations.

## 🧠 Quiz

**1. What does a coding agent add on top of an LLM?**

<details><summary>Show answer</summary>

Tools and a loop (think → act → observe), run by a harness, so the model can gather information and change the environment — not only emit one completion.

</details>

**2. Name the three verbs of the simplified agent loop.**

<details><summary>Show answer</summary>

Think, act, observe (repeat until done).

</details>

**3. What is grounding, in one sentence?**

<details><summary>Show answer</summary>

Tying claims to something observed — file contents, command output, or a trusted doc — rather than unverified fluent text.

</details>

**4. Where do the dense harness / Session Target path tables live in this course?**

<details><summary>Show answer</summary>

[Chapter 11](11-where-files-live-and-sharing.md). Chapter 01 gives the mental model; Foundations only needs Chat vs agent + loop + context.

</details>

## ✅ What you've learned

- Chat completes text; an agent uses tools in a loop (tool use / function calling; ReAct).
- The simplified loop is think → act → observe.
- The context window holds prompts, history and tool results — context engineering keeps it lean.
- Grounding beats hallucination; still verify.
- Memory, permissions and computer-use (out of scope) are named for later; Chapter 01 deepens the stack without path encyclopaedias on first read.

## 🔗 References

- [Building effective agents (Anthropic)](https://www.anthropic.com/engineering/building-effective-agents): workflows vs agents, augmented LLM
- [VS Code agent tools](https://code.visualstudio.com/docs/copilot/agents/agent-tools): built-in tools overview
- [Kiro custom agents — tools](https://kiro.dev/docs/custom-agents/configuration-reference/): tool tags such as `read`, `write`, `shell`
- [Appendix D: Further reading](../appendices/d-further-reading.md): official docs index
- [Chapter 01](01-how-ai-coding-agents-work.md): full loop, context loading table, customization stack

## 🌟 The takeaway

> Chat predicts; an agent observes — design for tool results, not for confident paragraphs.

---

[⬅️ Previous](F1-what-ai-means-here.md) · [🏠 Contents](../README.md) · [⚪ Foundations stage](../stages/foundations/README.md) · [Next ➡️](F3-good-prompting-and-evaluation.md)
