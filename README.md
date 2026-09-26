# 🚀 AI Primer: from zero to AI-powered developer

A friendly, hands-on course on **customizing AI coding agents** with GitHub Copilot, Kiro and Claude Code. You'll learn what each building block is, *when* to reach for it, and how to combine them. Every chapter comes with working examples you can run.

> **Who is this for?** Developers who haven't really started their AI journey yet. The examples lean on **C#** (with Python alongside), but the ideas work in any language.

## 🗺️ The learning path

```mermaid
flowchart LR
    P1["Part 1<br/>Foundations<br/>00–01"] --> P2["Part 2<br/>Teach the agent<br/>02–05"]
    P2 --> P3["Part 3<br/>Shape behaviour<br/>06–08"]
    P3 --> P4["Part 4<br/>Structured delivery<br/>09"]
    P4 --> P5["Part 5<br/>Organise & share<br/>10"]
    P5 --> P6["Part 6<br/>Advanced<br/>11–16"]
```

## 📚 Contents

| # | Chapter | Level | You'll learn to... |
|---|---|---|---|
| **Part 1** | **Foundations** | | |
| 00 | [Welcome and setup](chapters/00-welcome-and-setup.md) | 🟢 | Install the tools and run the practice repo |
| 01 | [How AI coding agents work](chapters/01-how-ai-coding-agents-work.md) | 🟢 | Understand the agent loop, context windows and the customization stack |
| **Part 2** | **Teaching the agent about your project** | | |
| 02 | [GitHub Copilot instruction files](chapters/02-instruction-files.md) | 🟢 | Write `copilot-instructions.md`, `*.instructions.md` and `AGENTS.md` |
| 03 | [Kiro steering files](chapters/03-kiro-steering.md) | 🟢 | Use the four inclusion modes and live file references |
| 04 | [Agent Skills (Copilot, Claude Code, Kiro)](chapters/04-agent-skills.md) | 🟡 | Build one skill with C# and Python scripts that works in Copilot, Claude Code and Kiro |
| 05 | [Instructions vs Skills](chapters/05-instructions-vs-skills.md) | 🟡 | Choose the right tool for every piece of knowledge |
| **Part 3** | **Shaping agent behaviour** | | |
| 06 | [Custom agents and agent patterns](chapters/06-custom-agents.md) | 🟡 | Create personas, handoffs, sub-agents and Anthropic's agent patterns |
| 07 | [Hooks](chapters/07-hooks.md) | 🟡 | Enforce rules that must happen every single time |
| 08 | [MCP servers](chapters/08-mcp-servers.md) | 🟡 | Connect agents to docs, GitLab and other tools |
| **Part 4** | **Structured delivery** | | |
| 09 | [Spec-driven development (Kiro)](chapters/09-spec-driven-development.md) | 🟡 | Go from idea → requirements → design → tasks → code |
| **Part 5** | **Organising and sharing** | | |
| 10 | [Where files live and how to share them](chapters/10-where-files-live-and-sharing.md) | 🟡 | Find every file on Windows, macOS and Linux, and share them across repos and workspaces |
| **Part 6** | **Advanced** | | |
| 11 | [Automations (scheduled agents)](chapters/11-automations.md) | 🔴 | Run security scans, evergreening and GitLab stories on a schedule |
| 12 | [Loops](chapters/12-loops.md) | 🔴 | Build review loops that know when to stop |
| 13 | [Agent graphs](chapters/13-agent-graphs.md) | 🔴 | Orchestrate many agents as pipelines, DAGs and graphs |
| 14 | [Goals](chapters/14-goals.md) | 🔴 | Hand the agent an outcome and verifiable acceptance criteria |
| 15 | [Agentic design patterns](chapters/15-agentic-design-patterns.md) | 🔴 | Name and choose patterns such as RAG, evaluator-optimizer and fan-out, with links to where you built each one |
| 16 | [Capstone: putting it all together](chapters/16-capstone.md) | 🔴 | Use everything on one project, plus the maturity ladder |

### Appendices

- [A: Cheat sheet](appendices/a-cheat-sheet.md): "which feature do I need?" and every file format on one page, ready to print
- [B: Glossary](appendices/b-glossary.md): every term, explained simply
- [C: Troubleshooting](appendices/c-troubleshooting.md): "why isn't my skill/hook/steering loading?"
- [D: Further reading](appendices/d-further-reading.md): official docs and the best community resources

## 🧩 How each chapter works

Every chapter has the same shape, so you always know where you are:

| Section | What's in it |
|---|---|
| 🎯 What you will learn | The outcomes, up front |
| 💡 Why it's important | The problem this solves |
| 📖 Content | Concepts, file locations (Windows / macOS / Linux), single repo vs VS Code workspace vs sharing, worked examples, pitfalls |
| 🛠️ Try it yourself | A hands-on exercise |
| 🧠 Quiz | Check yourself (answers are hidden until you click) |
| ✅ What you've learned | A quick recap |
| 🔗 References | The official docs behind the chapter |
| 🌟 The takeaway | The one thing to remember |

## 🧪 The examples

Everything in [`examples/`](examples/) has been run and tested:

| Folder | What it is |
|---|---|
| [`starter-repo/`](examples/starter-repo/) | **TodoApi**: a .NET 10 minimal API with tests, fully kitted out with instructions, steering, skills, agents, hooks, MCP config and a spec. Your practice playground. |
| [`skills/`](examples/skills/) | Two portable Agent Skills (`release-notes`, `dependency-age-check`), each with a **C# file-based app** and a **Python** script that produce identical output |
| [`sharing/`](examples/sharing/) | A safe sync tool (C# + Python) that shares one "ai-config" repo across many repos and all three tools |
| [`automations/`](examples/automations/) | Scheduled jobs (security scan, evergreening, GitLab story → merge request) that run `dotnet test` before anything is pushed and only open draft MRs, plus cron, launchd, systemd, Task Scheduler, GitLab CI and GitHub Actions setups |
| [`graphs/`](examples/graphs/) | An agent graph with a review loop, built with Microsoft Agent Framework (runs offline) |
| [`workspace/`](examples/workspace/) | A multi-root VS Code workspace |

## 🐶 This repo eats its own dog food

The course uses the features it teaches: [`.kiro/steering/chapter-style.md`](.kiro/steering/chapter-style.md) keeps the writing consistent (a `fileMatch` steering file), and [`.kiro/hooks/validate-chapters.json`](.kiro/hooks/validate-chapters.json) runs [`tools/validate-chapters.cs`](tools/validate-chapters.cs) whenever the agent saves a chapter (Kiro file hooks only fire for agent edits, not yours). Run the check yourself:

```bash
dotnet run --file tools/validate-chapters.cs
```

## ✅ Prerequisites

.NET 10 SDK, Git, VS Code with GitHub Copilot, Kiro (IDE and/or CLI) and, optionally, Python 3.10+ and Claude Code. [Chapter 00](chapters/00-welcome-and-setup.md) walks you through the setup.

---

> 🌟 *AI agents don't replace your judgement; they multiply it. Teach them your standards once, and they'll apply them on every line of code they write.*

**Ready? → [Start with Chapter 00](chapters/00-welcome-and-setup.md)**
