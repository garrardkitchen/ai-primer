# Chapter F1: What "AI" means here

> **Level:** 🟢 Beginner · **Time:** ~40 min · **Applies to:** GitHub Copilot · Kiro · Claude Code · any Chat-style LLM
>
> **Prerequisites:** None. No practice repo required.
>
> **Stage:** ⚪ Foundations ([stage guide](../stages/foundations/README.md))

This course is about **LLMs and coding agents**, not every branch of artificial intelligence. This chapter gives you a thin, practical picture: tokens, next-token prediction, training vs inference, and why a fluent answer can still be wrong.

## 🎯 What you will learn

- You will be able to say what this primer means by "AI" (LLMs and coding agents only).
- You will be able to explain tokens and next-token prediction in plain language.
- You will be able to contrast training with inference.
- You will be able to sketch the path model → prompt → completion.
- You will be able to recognise that confident wording is not the same as correctness.

## 💡 Why it's important

Before: you treat every polished reply as a fact, then waste an hour chasing a wrong API name the model invented. After: you expect fluent guesses, check them against tests and docs, and know which part of the stack produced the text. That habit is the foundation for every customization chapter that follows.

## 📖 Content

### What it is

#### Scope: LLMs and coding agents only

In this primer, **AI** means:

| In scope | Out of scope (for now) |
|---|---|
| [Large language models](../appendices/b-glossary.md#llm) (LLMs) | Classical ML, computer vision, robotics |
| Chat interfaces that call an LLM | Training your own model from scratch |
| [Coding agents](../appendices/b-glossary.md#agent) (Copilot, Kiro, Claude Code, …) | Deep maths, research papers, GPU tuning |

You already write C# or Python. You do not need a neural-network course to customise an agent — you need a mental model of what the model is doing when it answers.

#### Tokens

Models do not "read characters" the way you do. They split text into [tokens](../appendices/b-glossary.md#token): short chunks, often a word or part of a word. Rough rule of thumb: English prose is often about **¾ of a word per token** (so ~100 words ≈ 130 tokens), but code and punctuation vary.

Why you care:

- **Context windows** and pricing are counted in tokens (see [Chapter F2](F2-how-an-agent-differs-from-chat.md) and [Chapter 01](01-how-ai-coding-agents-work.md)).
- Long always-on instruction files burn tokens on every request.

#### Next-token prediction

At inference time, the model repeatedly answers: *given the tokens so far, what token is likely next?* It is a very strong autocomplete for language and code — not a database lookup and not a proof engine.

```mermaid
flowchart LR
    M["Model<br/>(weights fixed)"] --> P["Your prompt<br/>(+ system / instructions)"]
    P --> C["Completion<br/>(next tokens, one after another)"]
```

1. **Model** — the trained network (weights). You usually pick a model name in the tool; you do not train it in this course.
2. **Prompt** — everything the tool sends in: system text, your instructions, your message, and (for agents) tool results.
3. **Completion** — the model's continuing text (and, for agents, tool-call requests).

#### Training vs inference

| | Training | Inference (what you use day to day) |
|---|---|---|
| When | Months of work by the model provider | Every chat / agent turn |
| What happens | Adjust weights on huge datasets | Freeze weights; predict next tokens |
| Your role | Almost never ([fine-tuning](../appendices/b-glossary.md#fine-tuning) / RLHF are provider work, not day-to-day here) | Write prompts, files, and checks |
| Cost shape | Huge, centralised | Per request / per token |

When Copilot or Kiro answers you, that is **inference**. Customizing agents (instructions, skills, hooks) changes what goes *into* the prompt and what tools run around it — not the training run.

#### Confident when wrong

LLMs are trained to produce *plausible* continuations. They do not look up a ground-truth table unless a tool or your prompt supplies one. So they can:

- invent package names, URLs, or API shapes that look real
- sound certain while guessing
- mix two similar frameworks

Treat fluency as **style**, not **proof**. Verification belongs in the next chapters: agents can run `dotnet test`; you still decide what "done" means ([Chapter F3](F3-good-prompting-and-evaluation.md)).

### Where it lives

There is nothing to install for this chapter. The "where" is conceptual: the model lives with the provider; the prompt is assembled by the chat UI or [agent harness](../appendices/b-glossary.md#agent-harness); the completion appears in the panel or terminal.

### Using it in a single repo

Optional warm-up (any Chat-style tool you already have) — pick **one** language track:

> **C#:** In one sentence, what is a C# `record`? Then name one thing you might be wrong about.

> **Python:** In one sentence, what is a `@dataclass`? Then name one thing you might be wrong about.

Notice the tone. Even a good answer is still a completion — check it against official docs if you are unsure: [C# record](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record) or [dataclasses](https://docs.python.org/3/library/dataclasses.html).

### Using it in a VS Code workspace

Same idea inside Copilot Chat or Kiro: the panel is still model → prompt → completion. Agents add tools on top ([Chapter F2](F2-how-an-agent-differs-from-chat.md)).

### Sharing it across repos

Not applicable yet. Sharing customization files comes in [Chapter 11](11-where-files-live-and-sharing.md).

### Worked examples

#### Example 1: a tiny token intuition

Prompt: `dotnet test`

That might be a handful of tokens. A 600-line always-on instructions file might be thousands. Both compete for the same context budget once you move to agents.

#### Example 2: plausible but wrong

Ask a plain chat (no tools): *"What NuGet package provides `Xunit.v3.Assert` in TodoApi?"* without pasting your `.csproj`. A model may invent a package id. An agent that can **read the project file** is grounded; a bare completion is not. That contrast is the bridge to [Chapter F2](F2-how-an-agent-differs-from-chat.md).

### When to use it (and when not to)

- **Use this mental model** whenever an answer feels too smooth: ask "was this predicted text, or did a tool observe something?"
- **Do not** dive into loss functions, transformers maths, or training your own weights for this course — see [Appendix D](../appendices/d-further-reading.md) if you want deeper reading later.
- **Do not** confuse "the model said so" with "the tests passed."

### Common pitfalls

| Pitfall | What actually happens | Better |
|---|---|---|
| Treating chat as a source of truth | Completions can invent details | Verify with docs, code, or tests |
| Assuming the model "remembers" your company | Only what is in the prompt / tools | Put lasting facts in files the agent loads |
| Equating longer answers with better ones | More tokens ≠ more correctness | Prefer short claims you can check |
| Skipping Foundations because you "know AI" | Product marketing uses "AI" loosely | Align on LLM + agent scope for this primer |

## 🛠️ Try it yourself

1. Open any Chat-style LLM you already use (browser ChatGPT-style UI, Copilot Chat, or Kiro — **one** is enough).
2. Ask **one** of:
   - **C#:** *"List three C# 13 features. Mark each as Certain / Unsure."*
   - **Python:** *"List three features added in Python 3.12 or 3.13. Mark each as Certain / Unsure."*
3. Pick one claim and verify it against official docs or a local compiler/interpreter — not against another chat:
   - C#: [Microsoft Learn — C#](https://learn.microsoft.com/en-us/dotnet/csharp/)
   - Python: [docs.python.org What's New](https://docs.python.org/3/whatsnew/index.html)
4. **Expected:** at least one claim needs a doc or compile/run check; you practise distrusting confidence alone.

## 🧠 Quiz

**1. In this primer, what does "AI" mainly refer to?**

<details><summary>Show answer</summary>

LLMs and coding agents (tools like Copilot, Kiro, Claude Code). Not the whole of artificial intelligence.

</details>

**2. What is next-token prediction, in one sentence?**

<details><summary>Show answer</summary>

The model repeatedly chooses a likely next token given the tokens so far — strong autocomplete, not a guaranteed fact store.

</details>

**3. Training vs inference: which one runs when you send a prompt in Copilot Chat?**

<details><summary>Show answer</summary>

Inference. Training already happened at the provider; your request uses fixed weights to produce a completion.

</details>

**4. Why can an answer sound confident and still be wrong?**

<details><summary>Show answer</summary>

The model optimises for plausible continuations. Unless tools or your prompt supply ground truth, fluency is not proof.

</details>

## ✅ What you've learned

- "AI" here means LLMs and coding agents only.
- Text is handled as tokens; the model predicts the next token.
- You use inference day to day; training is the provider's job.
- The path is model → prompt → completion.
- Confident wording still needs verification.

## 🔗 References

- [Building effective agents (Anthropic)](https://www.anthropic.com/engineering/building-effective-agents): augmented LLMs and agent patterns (high-level)
- [OpenAI — Next token prediction](https://platform.openai.com/docs/guides/text-generation): plain-language generation overview
- [Microsoft Learn — C# docs](https://learn.microsoft.com/en-us/dotnet/csharp/): ground truth for language claims
- [Appendix D: Further reading](../appendices/d-further-reading.md): deeper docs and community collections

## 🌟 The takeaway

> An LLM completes likely text; your job is to supply context and demand evidence — fluency is never the finish line.

---

[🏠 Contents](../README.md) · [⚪ Foundations stage](../stages/foundations/README.md) · [Next ➡️](F2-how-an-agent-differs-from-chat.md)
