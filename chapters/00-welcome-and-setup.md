# Chapter 00: Welcome and setup

> **Level:** 🟢 Beginner · **Time:** ~20 min · **Applies to:** GitHub Copilot · Kiro · Claude Code
>
> **Prerequisites:** None. You only need a computer, a GitHub account and some C# experience.

Welcome! This course takes you from "I've heard of AI coding agents" to confidently shaping how GitHub Copilot, Kiro and Claude Code work in your repos. In this first chapter you'll install the tools, get the practice repo running, and learn how the course is laid out.

## 🎯 What you will learn

- You will be able to find your way around the course: its six parts, its labels and its icons.
- You will be able to install VS Code with GitHub Copilot, the Kiro IDE and Kiro CLI, the Copilot CLI, Git, the .NET 10 SDK and Python on Windows, macOS or Linux.
- You will be able to copy the practice repo (TodoApi), put it under Git and run its tests.
- You will be able to check your setup with a short list of version commands.
- You will be able to name the main folders in the practice repo and say which tool reads each one.

## 💡 Why it's important

Every later chapter asks you to edit a real file and watch the agent react. If your tools are half-installed, you spend that time debugging your setup instead of learning. Before: "Why doesn't Copilot see my instructions? Oh, wrong folder, and my SDK is too old." After: one working practice repo that every chapter builds on, so each new idea is a small, visible change.

## 📖 Content

### What it is

This course is a set of Markdown chapters. Each one teaches a single customization feature, such as instruction files, skills, hooks or MCP servers, and shows it in both GitHub Copilot and Kiro. Claude Code appears wherever it shares the same format (skills, `CLAUDE.md`, the `.claude/` folder).

The chapters are grouped into six parts. Each part builds on the one before it:

```mermaid
flowchart LR
    subgraph P1["Part 1: Foundations"]
        C00["00 Welcome"] --> C01["01 How agents work"]
    end
    subgraph P2["Part 2: Teach the agent your project"]
        C02["02 Copilot instructions"] --> C03["03 Kiro steering"] --> C04["04 Agent Skills"] --> C05["05 Instructions vs Skills"]
    end
    subgraph P3["Part 3: Shape agent behaviour"]
        C06["06 Custom agents"] --> C07["07 Hooks"] --> C08["08 MCP servers"] --> C09["09 Agent protocols"]
    end
    subgraph P4["Part 4: Structured delivery"]
        C10["10 Spec-driven development"]
    end
    subgraph P5["Part 5: Organise and share"]
        C11["11 Where files live"]
    end
    subgraph P6["Part 6: Advanced"]
        C12["12 Automations"] --> C13["13 Loops"] --> C14["14 Agent graphs"] --> C15["15 Goals"] --> C16["16 Design patterns"] --> C17["17 Capstone"]
    end
    P1 --> P2 --> P3 --> P4 --> P5 --> P6
```

| Part | Chapters | You'll be able to... |
|---|---|---|
| 1. Foundations | [00](00-welcome-and-setup.md), [01](01-how-ai-coding-agents-work.md) | set up your tools and explain how an agent thinks |
| 2. Teach the agent your project | [02](02-instruction-files.md), [03](03-kiro-steering.md), [04](04-agent-skills.md), [05](05-instructions-vs-skills.md) | write always-on rules and on-demand skills |
| 3. Shape agent behaviour | [06](06-custom-agents.md), [07](07-hooks.md), [08](08-mcp-servers.md), [09](09-agent-protocols.md) | build personas, guardrails and tool connections, and connect agents to editors and to each other |
| 4. Structured delivery | [10](10-spec-driven-development.md) | plan features as specs before coding |
| 5. Organise and share | [11](11-where-files-live-and-sharing.md) | put files in the right place and share them across repos |
| 6. Advanced | [12](12-automations.md), [13](13-loops.md), [14](14-agent-graphs.md), [15](15-goals.md), [16](16-agentic-design-patterns.md), [17](17-capstone.md) | run agents on a schedule, in loops, graphs and towards goals; learn the design patterns behind them |

#### How every chapter is laid out

Every chapter uses the same sections in the same order, so you always know where to look:

| Section | What you'll find |
|---|---|
| 🎯 What you will learn | the outcomes, as "You will be able to..." |
| 💡 Why it's important | the problem it solves, often as a before/after |
| 📖 Content | the explanation, where the files live, worked examples and pitfalls |
| 🛠️ Try it yourself | a hands-on exercise on the practice repo |
| 🧠 Quiz | 4–5 questions; click **Show answer** to check yourself |
| ✅ What you've learned | a recap of the outcomes |
| 🔗 References | links to the official docs behind every fact |
| 🌟 The takeaway | one sentence to remember |

#### Labels and callouts

The metadata block at the top of each chapter tells you three things:

| Label | Meaning |
|---|---|
| 🟢 Beginner · 🟡 Intermediate · 🔴 Advanced | how much background the chapter expects |
| **Time** | a rough reading-plus-exercise estimate |
| **Applies to** | which tools the chapter covers: GitHub Copilot, Kiro, Claude Code, or an open standard such as [Agent Skills](https://agentskills.io/specification) |

You'll also see two kinds of callout:

> 💡 **Tip:** a shortcut or a good habit.

> ⚠️ **Watch out:** a trap that catches a lot of people.

The first time a new term appears, it links to the [glossary](../appendices/b-glossary.md). For example, an [agent](../appendices/b-glossary.md#agent) is an AI model that can use tools (read files, run commands) in a loop until a task is done. Chapter 01 explains that loop properly.

#### A preview of the maturity ladder

You don't need to adopt everything at once. Chapter 17 ends with a realistic adoption path, and here's the short version:

| When | Adopt | Chapters |
|---|---|---|
| Week 1 | instruction files, steering and `AGENTS.md` | 02, 03 |
| Week 2 | skills | 04, 05 |
| Week 3 | hooks, custom agents and MCP | 06, 07, 08 |
| Month 2 | specs, goals and loops | 09, 12, 14 |
| Month 3 | agent graphs and automations | 11, 13 |

### Where it lives

For this chapter, "where it lives" means where to get each tool. Use the command where one is given; otherwise use the official download page. The Kiro commands come from Kiro's installation guide, and the Copilot CLI commands come from GitHub's install guide.

| Tool | Windows | macOS | Linux | Needed for |
|---|---|---|---|---|
| VS Code | [download page](https://code.visualstudio.com/download) | [download page](https://code.visualstudio.com/download) | [download page](https://code.visualstudio.com/download) | Copilot chapters |
| GitHub Copilot + Copilot Chat extensions | VS Code Extensions view | VS Code Extensions view | VS Code Extensions view | Copilot chapters |
| Kiro IDE | [kiro.dev downloads](https://kiro.dev/downloads/) (x64, ARM64) | [kiro.dev downloads](https://kiro.dev/downloads/) (Apple Silicon, Intel) | [kiro.dev downloads](https://kiro.dev/downloads/) (Debian/Ubuntu or Universal) | Kiro chapters |
| Kiro CLI | `irm 'https://cli.kiro.dev/install.ps1' \| iex` (PowerShell, Windows 11) | `curl -fsSL https://cli.kiro.dev/install \| bash` | `curl -fsSL https://cli.kiro.dev/install \| bash` | Kiro CLI, automations |
| GitHub Copilot CLI | `winget install GitHub.Copilot` | `brew install --cask copilot-cli` | `brew install --cask copilot-cli` or `curl -fsSL https://gh.io/copilot-install \| bash` | Copilot CLI, automations |
| Git | [git-scm.com](https://git-scm.com/downloads) | [git-scm.com](https://git-scm.com/downloads) | [git-scm.com](https://git-scm.com/downloads) | everything |
| .NET 10 SDK | `winget install Microsoft.DotNet.SDK.10` | [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet) | [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet) | practice repo, C# scripts |
| Python 3.10+ | [python.org](https://www.python.org/downloads/) | [python.org](https://www.python.org/downloads/) | [python.org](https://www.python.org/downloads/) | Python versions of the scripts |
| Claude Code (optional) | [setup guide](https://code.claude.com/docs/en/setup) | `brew install --cask claude-code` | [setup guide](https://code.claude.com/docs/en/setup) | Claude Code sidebars |
| glab (optional) | [GitLab CLI](https://gitlab.com/gitlab-org/cli) | [GitLab CLI](https://gitlab.com/gitlab-org/cli) | [GitLab CLI](https://gitlab.com/gitlab-org/cli) | GitLab automations (chapter 12) |

The Copilot CLI can also be installed on any OS with `npm install -g @github/copilot` (Node.js 22 or later). On Windows it needs PowerShell v6 or higher. The Kiro CLI isn't offered through Homebrew, so use the install script above; Kiro's installation guide also lists `.deb`, AppImage and zip options for Linux.

> 💡 **Tip:** The .NET 10 SDK is what makes [file-based apps](../appendices/b-glossary.md#file-based-app) work: single `.cs` files you run with `dotnet run app.cs`, no project file needed. The course's hook and skill scripts use them. One directive used later, `#:include`, needs SDK 10.0.300 or newer, so grab the latest 10.0 SDK while you're at it.

You also need accounts:

| Account | Why |
|---|---|
| GitHub with a Copilot plan | Copilot in VS Code and the Copilot CLI. If your Copilot comes from an organization, the org must allow the CLI. |
| Kiro | Sign in to the Kiro IDE and CLI. Headless use with `KIRO_API_KEY` (chapter 12) needs a Pro, Pro+, Pro Max or Power plan. |
| Claude (optional) | Claude Code needs a Pro, Max, Team, Enterprise or Console account. |

### Using it in a single repo

The practice repo is **TodoApi**: a small ASP.NET Core minimal API on .NET 10 with xUnit tests. It already contains a working example of every feature in the course. You'll copy it out of the course folder so your experiments stay separate from the originals.

macOS / Linux:

```bash
cp -R examples/starter-repo ~/src/todo-api
cd ~/src/todo-api
git init
git add .
git commit -m "chore: start from the AI Primer starter repo"
dotnet test
```

Windows (PowerShell):

```powershell
Copy-Item -Recurse examples\starter-repo $HOME\src\todo-api
Set-Location $HOME\src\todo-api
git init
git add .
git commit -m "chore: start from the AI Primer starter repo"
dotnet test
```

Expected result: the build succeeds and xUnit reports 6 tests passed. (The repo uses xUnit v3 on Microsoft.Testing.Platform, switched on by its `global.json`, so the summary looks like this.)

```text
Test run summary: Passed!
  total: 6
  failed: 0
  succeeded: 6
  skipped: 0
```

> ⚠️ **Watch out:** Copy the repo to a folder that is **not** inside another Git repo. Several tools walk up the folder tree looking for customizations, so a stray parent `.git` can load settings you didn't expect. Chapter 11 covers this in detail.

### Using it in a VS Code workspace

The course also ships a multi-root VS Code workspace that opens the starter repo, the shared skills and the sharing scripts side by side: [primer.code-workspace](../examples/workspace/primer.code-workspace). Open it with **File > Open Workspace from File...** when you reach chapters 04 and 11. For now, opening your copied `todo-api` folder is enough.

```jsonc
"settings": {
  // Monorepos: also load customizations from the parent git repo root (off by default).
  "chat.useCustomizationsInParentRepositories": true,
  // Load nested AGENTS.md files in sub-folders (off by default).
  "chat.useNestedAgentsMdFiles": true
}
```

When VS Code or Kiro opens a folder for the first time, it asks whether you trust it. Say yes for the practice repo: Kiro only loads workspace agents from trusted workspaces, and VS Code hooks need [Workspace Trust](../appendices/b-glossary.md#workspace-trust). Only trust repos you'd be happy to run code from.

### Sharing it across repos

Not needed yet. Chapter 11, [Where files live and how to share them](11-where-files-live-and-sharing.md), covers user-level folders, symlinks, a sync script and org-wide settings.

### Worked examples

#### Example 1: verify your setup

Run each command in a fresh terminal. If one fails, fix it before moving on.

```bash
git --version        # any recent version
dotnet --version     # 10.0.x (10.0.300+ recommended)
python3 --version    # 3.10 or newer (on Windows: python --version)
kiro-cli --version   # e.g. kiro-cli 2.24.1
copilot --version    # e.g. GitHub Copilot CLI 1.0.64
claude --version     # optional
glab --version       # optional
```

- [ ] `dotnet --version` starts with `10.`
- [ ] `dotnet test` in `todo-api` shows 6 passing tests
- [ ] VS Code opens `todo-api`, and the Copilot Chat view lets you sign in
- [ ] The Kiro IDE opens `todo-api`, and the Kiro panel shows **Steering** entries
- [ ] `kiro-cli` and `copilot` both start and let you log in

The course examples were checked with these versions. Newer versions should work, but menus and flags do move, so the references in each chapter point to the live docs.

| Tool | Version referenced | Notes |
|---|---|---|
| Kiro CLI | 2.24.1 | current at the time of writing |
| Kiro IDE | 1.1.70 | latest at the time of writing |
| GitHub Copilot CLI | 1.0.64 | run `copilot update` to check for a newer one |
| .NET SDK | 10.0.200 | the latest 10.0 SDK (10.0.401 at the time of writing) adds `#:include` |

#### Example 2: a tour of the practice repo

Here's the TodoApi tree with the customization files highlighted. Don't worry about the details yet; each file has its own chapter.

```text
todo-api/
├── AGENTS.md                          # cross-tool instructions (ch. 02, 03)
├── .github/                           # GitHub Copilot
│   ├── copilot-instructions.md        # always-on instructions (ch. 02)
│   ├── instructions/*.instructions.md # path-specific / on-demand (ch. 02)
│   ├── agents/*.agent.md              # custom agents (ch. 06)
│   ├── hooks/guardrails.json          # hooks (ch. 07)
│   └── skills/                        # Agent Skills (ch. 04)
├── .kiro/                             # Kiro
│   ├── steering/*.md                  # steering files (ch. 03)
│   ├── skills/                        # the same skills (ch. 04)
│   ├── agents/*.json                  # custom agents (ch. 06)
│   ├── hooks/guardrails.json          # hooks (ch. 07)
│   ├── settings/mcp.json              # MCP servers (ch. 08)
│   └── specs/todo-due-dates/          # a feature spec (ch. 09)
├── .claude/skills/                    # the same skills, for Claude Code (ch. 04)
├── .vscode/mcp.json                   # MCP servers for VS Code (ch. 08)
├── .mcp.json                          # portable MCP config (ch. 08)
├── .ai-config.lock.json               # written by the sync script (ch. 10)
├── scripts/hooks/guard.cs, guard.py   # the guard hook, C# and Python (ch. 07)
├── src/TodoApi/                       # the API: Program.cs, Todos.cs
├── tests/TodoApi.Tests/               # xUnit integration tests
├── .gitattributes                     # LF line endings for scripts
├── nuget.config                       # nuget.org only
└── TodoApi.slnx                       # solution file
```

Start by reading [AGENTS.md](../examples/starter-repo/AGENTS.md). It's the one file that both Copilot and Kiro read, and it's short:

```markdown
## Commands

| Task | Command |
|---|---|
| Build | `dotnet build` |
| Test | `dotnet test` |
| Run | `dotnet run --project src/TodoApi` |
| Format | `dotnet format` |

Always run `dotnet test` before saying a task is done.
```

Notice that the same skills appear three times, in `.github/skills`, `.kiro/skills` and `.claude/skills`. That's deliberate: each tool looks in its own folder. Chapter 04 explains why, and chapter 11 shows the [sync script](../examples/sharing/sync-ai-config.cs) that keeps the copies identical.

### When to use it (and when not to)

- **Read in order** if you're new to agents. Chapters 01–05 are the foundation that everything else sits on.
- **Jump around** once you're comfortable. Every chapter lists its prerequisites at the top.
- **Pick one tool first** if two feels like too much. Each chapter shows Copilot and Kiro side by side, so you can read one column and come back for the other.
- **Skip the optional installs** (Claude Code, glab) until a chapter needs them. Chapter 12 is the first to use glab.

### Common pitfalls

| Symptom | Likely cause | Fix |
|---|---|---|
| `dotnet run app.cs` fails on a single `.cs` file | an SDK older than .NET 10 (file-based apps need .NET 10) | install the .NET 10 SDK and check `dotnet --version` |
| `#:include` gives "Unrecognized directive" | SDK older than 10.0.300 | update to the latest 10.0 SDK |
| `./script.cs` fails on macOS/Linux, but `dotnet script.cs` works | the file has Windows (CRLF) line endings | keep the repo's `.gitattributes`, which forces LF for scripts |
| The first run of a C# script takes several seconds | file-based apps compile on first run | normal; later runs are cached |
| `copilot` refuses to start for your work account | your org has disabled the Copilot CLI policy | ask your org admin, or use a personal account |
| Copilot or Kiro ignores the repo's files | the folder isn't trusted, or you opened a different folder | open the `todo-api` folder itself (the tools look for `.github/` and `.kiro/` in the folder you open) and trust it |

## 🛠️ Try it yourself

1. Install the tools from the table above and tick off every item in the Example 1 checklist.
2. Copy the starter repo, run `git init`, commit, and run `dotnet test`. **Expected:** 6 tests pass.
3. Open `todo-api` in VS Code, open Copilot Chat, and ask: *"What does this repo do, and how do I run its tests?"* **Expected:** the answer mentions TodoApi and `dotnet test`, because Copilot read `AGENTS.md`.
4. Open the same folder in the Kiro IDE and ask the same question. **Expected:** a similar answer, drawing on `AGENTS.md` and the steering files in `.kiro/steering/`.
5. Bonus: start `kiro-cli` and `copilot` in the folder and ask again. Compare the three answers. Which details did each one pick up?

## 🧠 Quiz

**1. Which command installs the Kiro CLI on macOS or Linux?**

<details><summary>Show answer</summary>

`curl -fsSL https://cli.kiro.dev/install | bash`. On Windows 11, run `irm 'https://cli.kiro.dev/install.ps1' | iex` in PowerShell instead.

</details>

**2. Why does the course need the .NET 10 SDK specifically?**

<details><summary>Show answer</summary>

.NET 10 introduced file-based apps (`dotnet run app.cs`), which the course's hook and skill scripts use, and the practice repo targets `net10.0`.

</details>

**3. The starter repo has the same skills in `.github/skills`, `.kiro/skills` and `.claude/skills`. Why three copies?**

<details><summary>Show answer</summary>

Each tool reads its own folder. Kiro's docs, for example, only list `.kiro/skills`. A sync script keeps the copies identical (chapters 04 and 11).

</details>

**4. You run `dotnet test` in your copy of the starter repo. What should you see?**

<details><summary>Show answer</summary>

A successful build and 6 passing xUnit tests.

</details>

**5. You want to find out which tools a chapter covers before you start it. Where do you look?**

<details><summary>Show answer</summary>

The **Applies to** label in the metadata block at the top of the chapter.

</details>

## ✅ What you've learned

- You can find your way around the course: six parts, a fixed section layout, level labels and callouts.
- You installed VS Code with Copilot, the Kiro IDE and CLI, the Copilot CLI, Git, the .NET 10 SDK and Python.
- You copied TodoApi, put it under Git and saw 6 tests pass.
- You checked your setup with version commands.
- You know the main folders: `AGENTS.md`, `.github/` for Copilot, `.kiro/` for Kiro and `.claude/` for Claude Code.

## 🔗 References

- [Install GitHub Copilot CLI](https://docs.github.com/en/copilot/how-tos/copilot-cli/set-up-copilot-cli/install-copilot-cli): WinGet, Homebrew, npm and script installs, plus prerequisites
- [Kiro downloads](https://kiro.dev/downloads/): the Kiro IDE for each OS and the CLI install command
- [Kiro installation](https://kiro.dev/docs/getting-started/installation/): system requirements and the macOS, Linux and Windows CLI installers
- [Kiro CLI headless mode](https://kiro.dev/docs/cli/headless/): the `curl` install step and `KIRO_API_KEY` plan requirements
- [Kiro configuration](https://kiro.dev/docs/configuration/): what lives in `.kiro/` and `~/.kiro/`
- [Install .NET on Windows](https://learn.microsoft.com/en-us/dotnet/core/install/windows): the WinGet package IDs for the .NET SDK
- [File-based apps](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps): running single `.cs` files with .NET 10
- [Claude Code setup](https://code.claude.com/docs/en/setup): install options and account requirements
- [VS Code customization overview](https://code.visualstudio.com/docs/copilot/customization/overview): how VS Code discovers customization files in your workspace
- [GitHub Copilot customization cheat sheet](https://docs.github.com/en/copilot/reference/customization-cheat-sheet): every Copilot customization at a glance

## 🌟 The takeaway

> A working practice repo turns every idea in this course into a two-minute experiment, and that's how you'll learn it for real.

---

[🏠 Contents](../README.md) · [Next ➡️](01-how-ai-coding-agents-work.md)
