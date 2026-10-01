# Quick start: Day 0 and Day 1

Get one win with **one** AI coding agent before you customise anything else.

> **Who this is for:** **C# and Python** developers who want to customise GitHub Copilot or Kiro. You bring coding basics in either language; this primer teaches the *customization stack* (and AI-from-zero via Foundations), not programming from scratch. Advanced/Master stay optional after Practitioner core.

> **Routing:** never used Chat-style tools? → [Foundations](stages/foundations/README.md) (Ch F1–F3) first, then come back here. Otherwise start at **Day 0** below.

## Cost and accounts

| What you need | Typical cost | Notes |
|---|---|---|
| Git | Free | Required |
| .NET 10 SDK | Free | Required for **TodoApi**, the default Day 0 practice repo (.NET). A dedicated Python starter is a follow-up — not invented here. |
| **GitHub Copilot** (if you pick Copilot) | Paid Copilot plan (Individual / Business / Enterprise) | Needs a GitHub account. Org plans may disable the CLI |
| **Kiro** (if you pick Kiro) | Free tier available; Pro / Pro+ / Pro Max / Power for headless / API | Sign in via the IDE or CLI |
| Claude Code | Optional; needs a Claude paid/Console plan | Skip until a later chapter asks for it |
| Python 3.10+ | Free | **First-class** for dual-language skill scripts and protocol samples; not required just to clone and test TodoApi on Day 0 |

Pick **either** Copilot **or** Kiro for Days 0–1. Add the second tool later; every chapter shows both side by side when it matters.

---

## Day 0 (~45–60 min)

**Goal:** a working practice repo and one successful chat that clearly used `AGENTS.md`.

### 1. Minimum install

| Tool | Why |
|---|---|
| Git | clone / init the practice folder |
| .NET 10 SDK | build and test TodoApi |
| **One** agent: VS Code + GitHub Copilot **or** the Kiro IDE | first chat |

Optional later (not Day 0): Copilot CLI, Kiro CLI, Claude Code, `glab`. Install Python 3.10+ when you hit dual-language skills (first-class, not an afterthought).

### 2. Copy the starter and prove it builds

From this course repo:

**macOS / Linux:**

```bash
mkdir -p ~/src
cp -R examples/starter-repo ~/src/todo-api
cd ~/src/todo-api
git init
git add .
git commit -m "chore: start from the AI Primer starter repo"
dotnet test
```

**Windows (PowerShell):**

```powershell
New-Item -ItemType Directory -Force -Path $HOME\src | Out-Null
Copy-Item -Recurse examples\starter-repo $HOME\src\todo-api
Set-Location $HOME\src\todo-api
git init
git add .
git commit -m "chore: start from the AI Primer starter repo"
dotnet test
```

**Expected:** 6 tests passed.

> **Practice repo languages:** Day 0 uses **TodoApi** (.NET) as the default starter. There is no separate Python practice starter in `examples/` yet — Python remains first-class via skill scripts, hooks, and protocol samples. A Python starter is a natural follow-up.

Copy into a folder that is **not** inside another Git repo (parent `.git` folders confuse some tools).

### 3. First chat (one tool only)

Open `~/src/todo-api` (or `$HOME\src\todo-api`) in **either** VS Code (Copilot Chat) **or** the Kiro IDE.

Ask:

> What does this repo do, and how do I run its tests?

**Expected:** the answer mentions TodoApi and `dotnet test`, because the agent read `AGENTS.md`.

### 4. Read only this on Day 0

Open [examples/starter-repo/AGENTS.md](examples/starter-repo/AGENTS.md) (or the copy in your `todo-api` folder). Skim the commands table and the "ask me first" boundaries. That is enough for Day 0.

Do **not** install both tools, both CLIs, or start Chapter 02 yet.

### Day 0 checklist

- [ ] `dotnet --version` starts with `10.`
- [ ] `dotnet test` in your copy shows 6 passing tests
- [ ] One agent answered the "what does this repo do?" question using `AGENTS.md`
- [ ] You have read `AGENTS.md` once

---

## Day 1 (~60–90 min)

**Goal:** a tiny mental model, plus one clear rule the agent must respect.

### 1. Skim Chapter 01

Read [Chapter 01: How AI coding agents work](chapters/01-how-ai-coding-agents-work.md) for the big ideas only:

- LLM vs agent
- The agent loop
- Context window (why short always-on files win)
- The customization stack (names of the layers — not every harness table)

Skip detailed harness / path encyclopaedia tables on first pass; they live in [Chapter 11](chapters/11-where-files-live-and-sharing.md) and the [Advanced stage](stages/advanced/README.md).

### 2. Add one `AGENTS.md` boundary

In your `todo-api` copy, add **one** concrete boundary under the existing "ask me first" list, for example:

```markdown
- Renaming or deleting public API routes
```

(or another rule that matches how *you* work). Keep it one line.

### 3. Check the agent noticed

In the **same** tool as Day 0, ask:

> What must you ask me before doing, in this repo?

**Expected:** the answer includes your new boundary (and the existing ones).

### Day 1 checklist

- [ ] You can explain "agent = model + tools + loop" in one sentence
- [ ] Your `AGENTS.md` has one extra boundary you care about
- [ ] The agent quoted that boundary back to you

---

## What next?

| If you want… | Go to |
|---|---|
| LLM / agent vocabulary first (or you skipped it) | [Foundations](stages/foundations/README.md) (Ch F1–F3) |
| The full Day 0 setup table and practice-repo tour | [Chapter 00](chapters/00-welcome-and-setup.md) |
| Stage-by-stage progression | [foundations](stages/foundations/README.md) → [beginner](stages/beginner/README.md) → [practitioner](stages/practitioner/README.md) → [advanced](stages/advanced/README.md) → [master](stages/master/README.md) |
| Teach the agent your project conventions | [Chapter 02](chapters/02-instruction-files.md) (Copilot) or [Chapter 03](chapters/03-kiro-steering.md) (Kiro) |

**Core complete** after Practitioner chapters **02–05** (mini-capstone in [Chapter 05](chapters/05-instructions-vs-skills.md)). Protocols (Ch 09) and Master (Ch **12–17**) wait until core is done.

---

[🏠 Contents](README.md) · [⚪ Foundations](stages/foundations/README.md) · [Beginner stage ➡️](stages/beginner/README.md)
