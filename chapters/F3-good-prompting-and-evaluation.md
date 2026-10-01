# Chapter F3: Good prompting and evaluation

> **Level:** 🟢 Beginner · **Time:** ~45 min · **Applies to:** GitHub Copilot · Kiro · Claude Code · any Chat-style LLM
>
> **Prerequisites:** [Chapter F2](F2-how-an-agent-differs-from-chat.md); TodoApi practice copy for the exercise ([QUICKSTART Day 0](../QUICKSTART.md#day-0-4560-min) or [Chapter 00](00-welcome-and-setup.md))
>
> **Stage:** ⚪ Foundations ([stage guide](../stages/foundations/README.md))

A clear ask beats a vague one. This chapter covers intent, constraints and examples — then how to **verify** with tests, docs and sources, plus safety habits for work code.

## 🎯 What you will learn

- You will be able to structure a prompt with intent, constraints and examples.
- You will be able to evaluate an agent answer using tests, docs or other sources — not vibes — and name [evals](../appendices/b-glossary.md#eval) at a high level.
- You will be able to list basic safety and privacy rules, including prompt-injection awareness and HITL.
- You will be able to run a small TodoApi ask → verify loop with `dotnet test`.

## 💡 Why it's important

Before: "fix my tests" produces a drive-by refactor, broken build, and a long argument with the model. After: you state the outcome, constraints and how you will check — then you only accept work that passes `dotnet test` (or the doc you named). Prompting and evaluation are one skill.

## 📖 Content

### What it is

#### Intent, constraints, examples

| Piece | Ask yourself | Example |
|---|---|---|
| **Intent** | What outcome do I want? | "Add a test that DELETE unknown id returns 404." |
| **Constraints** | What must / must not happen? | "Do not change production routes; keep xUnit style; run tests." |
| **Examples** | What does good look like? | "Match the existing `Get_UnknownId_ReturnsNotFound` pattern." |

Weak: *"Make the API better."*
Stronger: *"Add one xUnit test for DELETE `/todos/{id}` returning 404 when the id is missing. Do not change `Program.cs` unless the test proves a bug. Run `dotnet test` and report the summary."*

You will later put lasting constraints into `AGENTS.md` and instruction files ([Chapter 02](02-instruction-files.md)). For Foundations, put them in the prompt.

#### Verify: tests, docs, sources

| Check | When to use |
|---|---|
| **`dotnet test` / build** | any code change in TodoApi |
| **Official docs** | language or framework claims ([Microsoft Learn](https://learn.microsoft.com/), tool docs) |
| **Repo files** | "does this endpoint exist?" — read the file the agent cites |
| **Second source** | security or licensing claims — do not trust a lone completion |

Evaluation rule: **no observation, no accept.** If the agent did not run the test or show the file, ask again.


#### Agentic vocabulary

Evaluation and safety words — still Foundations-thin; [Chapter F4](F4-evals-safety-and-trust.md) gathers them.

| Term | In one line | More |
|---|---|---|
| **[Eval](../appendices/b-glossary.md#eval)** | Repeatable checks: golden prompts, regression, hook checks | [F4](F4-evals-safety-and-trust.md) |
| **[HITL](../appendices/b-glossary.md#human-in-the-loop)** / approval gates | A person must approve before the agent continues | [F4](F4-evals-safety-and-trust.md), [Ch 16](16-agentic-design-patterns.md#12-human-in-the-loop) |
| **[Prompt injection](../appendices/b-glossary.md#prompt-injection)** | Untrusted text that tries to override your rules | [F4](F4-evals-safety-and-trust.md) |
| **[Structured output](../appendices/b-glossary.md#structured-output)** | Replies constrained to a schema so code can parse them | Automations later; validate anyway |
| **[Cost and latency budget](../appendices/b-glossary.md#cost-and-latency-budget)** | Caps on tokens, iterations and wall-clock time | [F4](F4-evals-safety-and-trust.md), [Ch 15](15-goals.md) |
| **[Observability](../appendices/b-glossary.md#observability)** | Traces of tools, failures and spend so you can debug | [F4](F4-evals-safety-and-trust.md) |

#### Safety and privacy for work code

- Prefer **local agents** on a trusted clone over pasting proprietary code into a random public chat box.
- Do not paste secrets (API keys, tokens, connection strings, customer data) into prompts.
- Treat tickets, web pages and tool results as **untrusted** ([prompt injection](../appendices/b-glossary.md#prompt-injection)) — they can try to override your rules.
- Follow your employer's AI policy: some repos or cloud tenants are off-limits.
- Treat agent-edited code like a junior PR: you own the merge ([HITL](../appendices/b-glossary.md#human-in-the-loop)).
- Hooks and [permissions](../appendices/b-glossary.md#permissions) (later chapters / [F4](F4-evals-safety-and-trust.md)) help; they do not replace judgement.

### Where it lives

Prompts live in the chat box; durable rules will live in repo files. Verification lives in your terminal (`dotnet test`) and in official docs.

### Using it in a single repo

In your `todo-api` copy, the commands table in `AGENTS.md` already tells agents how to build and test. Your prompt should align with that — and you still run or watch `dotnet test` yourself when the change matters.

### Using it in a VS Code workspace

Same prompting pattern in Copilot Chat or Kiro. One tool is enough.

### Sharing it across repos

Shared instruction files come later (Chapter 11). For now, reuse a short personal prompt checklist: intent / constraints / examples / how I'll verify.

### Worked examples

#### Example 1: prompt upgrade

| Weak | Stronger |
|---|---|
| "Fix tests" | "Run `dotnet test`. If anything fails, fix **only** what is needed for a green run. Do not add features. Paste the final test summary." |
| "Explain records" | "In five bullets, what is a C# `record` vs `class` for DTOs? Link or cite Microsoft Learn concepts I should open." |

#### Example 2: ask → verify on TodoApi

1. Ask the agent (one tool) something checkable, e.g. list the HTTP verbs TodoApi exposes.
2. Confirm against `src/TodoApi/Program.cs` or by running the app.
3. For a code change, require `dotnet test` and expect **6** passing tests on the untouched starter (or 7 after you add one test in Chapter 01's example).

### When to use it (and when not to)

- **Use structured prompts** for any non-trivial agent task.
- **Use automated checks** whenever code changes.
- **Do not** outsource security review of secrets handling to a single chat reply.
- **Do not** skip Foundations evaluation habits once you add fancy skills — they still apply.

### Common pitfalls

| Pitfall | What actually happens | Better |
|---|---|---|
| Vague success criteria | endless drive-by edits | state intent + constraints + verify command |
| Accepting "LGTM" from the model | ungrounded approval | read the diff; run tests |
| Pasting `.env` into Chat | credential leak | use local files; redact |
| One huge prompt for five features | partial, confused work | one outcome per session |

## 🛠️ Try it yourself

1. Open your TodoApi copy (`~/src/todo-api` or `$HOME\src\todo-api`). Confirm `dotnet test` shows **6** passed before you start.
2. In **one** agent (Copilot **or** Kiro), send a structured prompt, for example:

   > **Intent:** Confirm how this repo runs tests.
   > **Constraints:** Do not modify any files.
   > **Verify:** Quote the command from `AGENTS.md` and run it if you can; paste the test summary.

3. Check the tool calls and the summary yourself in a terminal if needed: `dotnet test`.
4. **Expected:** 6 tests passed; no file changes; you saw grounding (read `AGENTS.md` and/or test output).
5. **Optional callout:** try a deliberate vague prompt ("improve the project") in a throwaway branch later — compare how much more cleanup you do. Not required now.

## 🧠 Quiz

**1. Name the three prompt pieces this chapter recommends.**

<details><summary>Show answer</summary>

Intent, constraints, and examples (plus an explicit verify step).

</details>

**2. What is a good default verification command for TodoApi code changes?**

<details><summary>Show answer</summary>

`dotnet test` (and read the summary yourself).

</details>

**3. Why is "the agent said the tests pass" not enough?**

<details><summary>Show answer</summary>

Without an observation (tool output or your own run), that claim can be a hallucination. Require the test summary.

</details>

**4. Give one privacy habit for work code.**

<details><summary>Show answer</summary>

Any of: do not paste secrets; prefer a local trusted agent on a clone; follow employer AI policy; treat agent output like an untrusted PR.

</details>

## ✅ What you've learned

- Structure prompts with intent, constraints and examples.
- Evaluate with tests, docs and sources; know the eval / HITL / injection vocabulary for [F4](F4-evals-safety-and-trust.md).
- Keep secrets and policy in mind for work code.
- You practised ask → verify on TodoApi with `dotnet test`.

## 🔗 References

- [AGENTS.md](https://agents.md): cross-tool project instructions (where durable commands live)
- [Microsoft Learn — unit testing in .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/): testing mindset
- [GitHub Copilot trust and safety](https://docs.github.com/en/copilot/responsible-use-of-github-copilot-features): responsible use overview
- [Appendix D: Further reading](../appendices/d-further-reading.md): deeper tool docs
- [QUICKSTART](../QUICKSTART.md): Day 0–1 path after Foundations

## 🌟 The takeaway

> Say what done looks like, then believe the tests — never the adjective "correct" in a completion.

---

[⬅️ Previous](F2-how-an-agent-differs-from-chat.md) · [🏠 Contents](../README.md) · [⚪ Foundations stage](../stages/foundations/README.md) · [Next ➡️](F4-evals-safety-and-trust.md)
