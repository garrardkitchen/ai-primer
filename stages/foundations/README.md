# ⚪ Foundations stage

**Goal:** a thin mental model of LLMs and coding agents — before (or alongside) Day 0 setup — without deep maths. This is the **AI-from-zero** on-ramp for the primer.

**Who it's for:** **C# or Python** developers (coding basics in either) who have never used Chat-style tools, or who want a shared vocabulary before customising Copilot / Kiro. Completing Foundations → Beginner → Practitioner is the core path; Advanced/Master stay optional.

**Default:** read-only for F1; **one** tool when an exercise needs Chat or an agent. Second-tool columns stay optional.

## Path

| Step | What to do | Link | Time (rough) |
|---|---|---|---|
| 1 | What "AI" means here: LLMs, tokens, next-token prediction, training vs inference | [Chapter F1](../../chapters/F1-what-ai-means-here.md) | ~40 min |
| 2 | Chat vs agent: tools, think→act→observe, context, grounding | [Chapter F2](../../chapters/F2-how-an-agent-differs-from-chat.md) | ~45 min |
| 3 | Prompting + evaluation; TodoApi ask→verify with `dotnet test` | [Chapter F3](../../chapters/F3-good-prompting-and-evaluation.md) | ~45 min |
| 4 | Evals, prompt injection, permissions, HITL, budgets (thin) | [Chapter F4](../../chapters/F4-evals-safety-and-trust.md) | ~35 min |

F3 (and F4's golden-prompt exercise) need the TodoApi practice copy. If you do not have it yet, do [QUICKSTART Day 0](../../QUICKSTART.md#day-0-4560-min) steps 1–2 (install + copy + `dotnet test`), then return to F3–F4.

Deeper customization mental model: [Chapter 01](../../chapters/01-how-ai-coding-agents-work.md) (Beginner). Deeper reading: [Appendix D](../../appendices/d-further-reading.md). Do **not** treat this stage as a harness / path encyclopaedia — that is Chapter 11.

## Done when

- [ ] You can explain tokens and next-token prediction in plain language
- [ ] You can contrast Chat vs agent (tools + loop)
- [ ] You treat confident answers as unverified until grounded
- [ ] You ran one ask→verify on TodoApi with `dotnet test` (F3)
- [ ] You can name goldens / injection / permissions / HITL at Foundations depth (F4)

## Next

→ [QUICKSTART Day 0–1](../../QUICKSTART.md) if you have not finished setup, then [Beginner stage](../beginner/README.md)

Already set up? → [Beginner stage](../beginner/README.md) (Ch 00–01)
