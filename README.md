# 🚀 AI Primer: customise AI coding agents (for C# and Python developers)

A hands-on **AI coding-agent customization** primer for **C# and Python** developers — **from zero to practitioner** (Foundations → Beginner → Practitioner). You learn what each building block is, *when* to reach for it, and how to combine them so GitHub Copilot, Kiro (and optionally Claude Code) follow *your* project rules. Every chapter ships working examples. **C# and Python are first-class** throughout (dual skill scripts, protocol samples, and convention files).

> **Who is this for?** Developers with **coding basics in C# or Python** who want to customise AI coding agents. This is not a programming-from-scratch course; it **is** an AI-from-zero path via [Foundations](stages/foundations/README.md) (Ch F1–F4). Already used Chat-style tools? Start with [QUICKSTART.md](QUICKSTART.md) (one tool only). Advanced/Master stay optional after core.

## ⚡ Start here

1. **Never used Chat-style tools?** → **[Foundations](stages/foundations/README.md)** (Ch F1–F4, ~2.5–3.5 h). Else → **[QUICKSTART.md](QUICKSTART.md)** — Day 0 (~45–60 min) and Day 1 (~60–90 min), **one tool** (Copilot **or** Kiro).
2. **[stages/](stages/README.md)** — progression ladder: Foundations → Beginner → Practitioner → Advanced → Master.
3. Then dive into chapters as the stage guides link them.

### Cost and accounts (summary)

| Need | Cost | Day 0? |
|---|---|---|
| Git + .NET 10 SDK | Free | Yes |
| GitHub Copilot **or** Kiro | Copilot = paid plan; Kiro = free tier / paid for advanced headless | Yes — pick **one** |
| Python 3.10+ | Free | First-class for skill/protocol scripts; not required to clone TodoApi on Day 0 |
| Claude Code, CLIs, `glab` | Varies / free | No — later chapters |

Full table: [QUICKSTART — Cost and accounts](QUICKSTART.md#cost-and-accounts).

## 🗺️ How the concepts connect

![AI Primer learning journey: Foundations → Beginner → Practitioner → Advanced → Master](docs/images/learning-journey.png)

## 🗺️ The learning path

```mermaid
flowchart LR
    F["⚪ Foundations<br/>Ch F1–F4"] --> Q["QUICKSTART<br/>Day 0–1"]
    Q --> B["🟢 Beginner<br/>Ch 00–01"]
    B --> P["🟡 Practitioner<br/>Ch 02–05<br/>+ one hook / MCP"]
    P --> A["🟠 Advanced<br/>Ch 06–11<br/>incl. Ch 09 optional"]
    A --> M["🔴 Master<br/>Ch 12–17"]
```

Canonical chapter files stay in [`chapters/`](chapters/). Stage READMEs **sequence** them; they do not duplicate the curriculum.

| Stage | Focus | Chapters |
|---|---|---|
| [⚪ Foundations](stages/foundations/README.md) | LLM + agent vocabulary, thin evals/safety (no deep maths) | F1–F4 |
| [🟢 Beginner](stages/beginner/README.md) | First wins with one agent | 00–01 |
| [🟡 Practitioner](stages/practitioner/README.md) | Instructions, skills, mini-capstone; one hook + one MCP | 02–05 (+ taste of 07–08) |
| [🟠 Advanced](stages/advanced/README.md) | Personas, fuller tools, protocols, specs, sharing | 06–11 ([09](chapters/09-agent-protocols.md) optional) |
| [🔴 Master](stages/master/README.md) | Automations, loops, graphs, goals, patterns, capstone | 12–17 (behind core complete = Ch 02–05 / Ch 05 mini-capstone) |

**Single-tool default:** follow one column (Copilot **or** Kiro) until Practitioner core is done. Second-tool material is a callout, not a requirement.

## 📚 Contents

| # | Chapter | Stage | Level | You'll learn to... |
|---|---|---|---|---|
| **Foundations** | | | | |
| F1 | [What "AI" means here](chapters/F1-what-ai-means-here.md) | ⚪ | 🟢 | LLMs, tokens, next-token prediction, training vs inference |
| F2 | [How an agent differs from Chat](chapters/F2-how-an-agent-differs-from-chat.md) | ⚪ | 🟢 | Tools, think→act→observe, context, grounding vs hallucination |
| F3 | [Good prompting and evaluation](chapters/F3-good-prompting-and-evaluation.md) | ⚪ | 🟢 | Intent / constraints / examples; verify with tests; safety habits |
| **Beginner** | | | | |
| 00 | [Welcome and setup](chapters/00-welcome-and-setup.md) | 🟢 | 🟢 | Install the minimum tools and run the practice repo |
| 01 | [How AI coding agents work](chapters/01-how-ai-coding-agents-work.md) | 🟢 | 🟢 | Understand the agent loop, context windows and the customization stack |
| **Practitioner** | | | | |
| 02 | [GitHub Copilot instruction files](chapters/02-instruction-files.md) | 🟡 | 🟢 | Write `copilot-instructions.md`, `*.instructions.md` and `AGENTS.md` |
| 03 | [Kiro steering files](chapters/03-kiro-steering.md) | 🟡 | 🟢 | Use the four inclusion modes and live file references |
| 04 | [Agent Skills (Copilot, Claude Code, Kiro)](chapters/04-agent-skills.md) | 🟡 | 🟡 | Build one skill with C# and Python scripts that works across tools |
| 05 | [Instructions vs Skills](chapters/05-instructions-vs-skills.md) | 🟡 | 🟡 | Choose the right tool; **mini-capstone** (core complete) |
| **Advanced** | | | | |
| 06 | [Custom agents and agent patterns](chapters/06-custom-agents.md) | 🟠 | 🟡 | Create personas, handoffs, sub-agents and agent patterns |
| 07 | [Hooks](chapters/07-hooks.md) | 🟠 | 🟡 | Enforce rules that must happen every single time |
| 08 | [MCP servers](chapters/08-mcp-servers.md) | 🟠 | 🟡 | Connect agents to docs, GitLab and other tools |
| 09 | [Agent protocols: MCP, A2A and ACP](chapters/09-agent-protocols.md) | 🟠 | 🔴 | Optional: which protocol connects what; run A2A in C# and Python |
| 10 | [Spec-driven development (Kiro)](chapters/10-spec-driven-development.md) | 🟠 | 🟡 | Go from idea → requirements → design → tasks → code |
| 11 | [Where files live and how to share them](chapters/11-where-files-live-and-sharing.md) | 🟠 | 🟡 | Find every file on Windows, macOS and Linux; share across repos |
| **Master** | | | | |
| 12 | [Automations (scheduled agents)](chapters/12-automations.md) | 🔴 | 🔴 | Run security scans, evergreening and GitLab stories on a schedule |
| 13 | [Loops](chapters/13-loops.md) | 🔴 | 🔴 | Build review loops that know when to stop |
| 14 | [Agent graphs](chapters/14-agent-graphs.md) | 🔴 | 🔴 | Orchestrate many agents as pipelines, DAGs and graphs |
| 15 | [Goals](chapters/15-goals.md) | 🔴 | 🔴 | Hand the agent an outcome and verifiable acceptance criteria |
| 16 | [Agentic design patterns](chapters/16-agentic-design-patterns.md) | 🔴 | 🔴 | Name and choose patterns such as RAG, evaluator-optimizer and fan-out |
| 17 | [Capstone: putting it all together](chapters/17-capstone.md) | 🔴 | 🔴 | Use everything on one project, plus the maturity ladder |

### Appendices

- [A: Cheat sheet](appendices/a-cheat-sheet.md): "which feature do I need?" and every file format on one page
- [B: Glossary](appendices/b-glossary.md): every term, explained simply
- [C: Troubleshooting](appendices/c-troubleshooting.md): "why isn't my skill/hook/steering loading?"
- [D: Further reading](appendices/d-further-reading.md): official docs and community resources

## 🧩 How each chapter works

Every chapter has the same shape:

| Section | What's in it |
|---|---|
| 🎯 What you will learn | The outcomes, up front |
| 💡 Why it's important | The problem this solves |
| 📖 Content | Concepts, file locations, worked examples, pitfalls |
| 🛠️ Try it yourself | A hands-on exercise |
| 🧠 Quiz | Check yourself (answers hidden until you click) |
| ✅ What you've learned | A quick recap |
| 🔗 References | The official docs behind the chapter |
| 🌟 The takeaway | The one thing to remember |

## 🧪 The examples

Everything in [`examples/`](examples/) has been run and tested:

| Folder | What it is |
|---|---|
| [`starter-repo/`](examples/starter-repo/) | **TodoApi**: a .NET 10 minimal API with tests, fully kitted out. **Default Day 0 practice repo today** (no separate Python starter yet — Python skills/scripts and protocol samples remain first-class). |
| [`skills/`](examples/skills/) | Two portable Agent Skills (`release-notes`, `dependency-age-check`), each with **first-class C# and Python** scripts |
| [`sharing/`](examples/sharing/) | A safe sync tool that shares one "ai-config" repo across many repos and tools |
| [`automations/`](examples/automations/) | Scheduled jobs that run `dotnet test` and only open draft MRs |
| [`graphs/`](examples/graphs/) | An agent graph with a review loop (Microsoft Agent Framework; runs offline) |
| [`protocols/`](examples/protocols/) | An A2A agent and client in **C# and Python**, plus an ACP probe |
| [`workspace/`](examples/workspace/) | A multi-root VS Code workspace |

## 🐶 This repo eats its own dog food

[`.kiro/steering/chapter-style.md`](.kiro/steering/chapter-style.md) keeps the writing consistent, and [`.kiro/hooks/validate-chapters.json`](.kiro/hooks/validate-chapters.json) runs [`tools/validate-chapters.cs`](tools/validate-chapters.cs) when the agent saves a chapter. Run the check yourself:

```bash
dotnet run --file tools/validate-chapters.cs
```

## ✅ Prerequisites

**You bring:** coding basics in **C# or Python** (not both required). **AI from zero** is covered in [Foundations](stages/foundations/README.md) if you have not used Chat-style tools.

**Minimum (Day 0):** Git, .NET 10 SDK (default practice repo is **TodoApi**, a .NET starter), and **one** of: VS Code + GitHub Copilot, or the Kiro IDE. Details in [QUICKSTART.md](QUICKSTART.md) and [Chapter 00](chapters/00-welcome-and-setup.md).

**Also first-class:** Python 3.10+ for dual-language skill scripts and protocol samples (there is no separate Python practice starter yet — see examples note below).

Optional later: Copilot CLI, Kiro CLI, Claude Code, `glab`.

## 📄 Licence

[MIT](LICENSE).

---

> 🌟 *AI agents don't replace your judgement; they multiply it. Teach them your standards once, and they'll apply them on every line of code they write.*

**Ready? → [Foundations](stages/foundations/README.md) (if new to Chat) · [QUICKSTART](QUICKSTART.md) · or [Chapter 00](chapters/00-welcome-and-setup.md)**
