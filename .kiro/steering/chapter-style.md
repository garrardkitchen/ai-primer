---
inclusion: fileMatch
fileMatchPattern: ["chapters/**/*.md", "appendices/**/*.md", "README.md"]
---

# Course writing style

This repo is a beginner-friendly course on AI coding-agent customization for **C# and Python** developers, **from zero to practitioner** (Foundations → Beginner → Practitioner; Advanced/Master optional). Progression guides live under `stages/`; Day 0–1 is `QUICKSTART.md`. It also dogfoods what it teaches: this steering file uses `fileMatch`, and `.kiro/hooks/validate-chapters.json` checks every chapter the agent saves.

## Structure

- Every chapter follows `chapters/_TEMPLATE.md` exactly: the same `##` headings, in the same order, with the same emojis.
- Validate with `dotnet run --file tools/validate-chapters.cs`.

## Voice

- Friendly, encouraging, second person ("you"). Short sentences.
- Emojis only on section headings and the occasional callout (💡 Tip, ⚠️ Watch out). Never more than one per paragraph.
- **C# and Python are first-class:** show both; do not treat Python as an afterthought or "alongside" C#.
- Explain jargon the first time it appears, and link to `appendices/b-glossary.md`.

## Accuracy

- Every fact about Copilot, Kiro or Claude Code must be backed by an official doc linked in 🔗 References.
- Give Copilot and Kiro equal weight: when a feature exists in both, show both side by side.
- Use real file paths from `examples/`, and link to them relatively.

## Single-tool default

- Default path is **one** tool (Copilot **or** Kiro). Second-tool material is an optional callout, not required homework.
