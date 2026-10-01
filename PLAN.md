# AI Primer: Implementation Plan

Status: IMPLEMENTED (see README.md for the course). This file is kept as the design record.

## 0a. Beginner-path revision (2026-10)

Agreed curriculum simplifications (detail moved, not deleted):

- Audience: AI coding-agent **customization** primer for **C# and Python** developers, **from zero to practitioner** (Foundations → Beginner → Practitioner); Advanced/Master optional after core. Dual language examples are first-class (not "Python alongside").
- Nested stage guides under `stages/` (foundations → beginner → practitioner → advanced → master) that **link** into canonical `chapters/`.
- Root `QUICKSTART.md`: Day 0 / Day 1, **one tool** (Copilot or Kiro), minimum install.
- Single-tool default path; second tool as callouts.
- Ch 00 maturity ladder aligned with Ch 17 (Month 2 = 10,13,15; Month 3 = 12,14); practice-repo tour cites fixed (specs ch.10, lockfile ch.11).
- Ch 09 and Ch 12–17 gated as Advanced/Master behind Practitioner **core complete**; mini-capstone after Ch 05.
- Cost/accounts table in QUICKSTART + README; MIT `LICENSE` added.
- Early chapters clarified; harness/path encyclopaedia density deferred to Ch 11 / Advanced with pointers.
- Foundations vocabulary (2026-10 follow-up): glossary + F2/F3 agentic vocabulary boxes + thin **F4** (evals/safety); Ch 16 names ReAct, planner–critic, embeddings, swarm vs deliberate graphs.

## 0. Decisions (from review)

- All extra ideas in section 7 are included, and the MCP chapter becomes chapter 08 (later chapters renumbered).
- "Graph" means an agent graph (multi-agent orchestration).
- "Automations" means scheduled, cron-style jobs: security vulnerability scans, evergreening (dependency updates), and implementing a GitLab user story end to end.
- Copilot and Kiro get equal weight.
- Every skill script ships in both Python and a .NET C# file-based app.
- Target .NET 10 (LTS).
- **C# and Python are first-class:** dual examples (skills, hooks, protocols, conventions) throughout. Day 0 default practice repo is TodoApi (.NET); a dedicated Python starter is a follow-up, not invented in-tree yet.
- Tone is friendly, with emojis on section headings only; keep them sparing and the markdown engaging.
- Every chapter gets a quiz section (🧠 Quiz), placed before the recap, with answers hidden in `<details>` blocks.
- The custom agents chapter includes Anthropic's agent patterns (augmented LLM, prompt chaining, routing, parallelization, orchestrator-workers, evaluator-optimizer, autonomous agent), each mapped to Copilot and Kiro features.
- A dedicated MCP servers chapter.
- The Skills chapter covers GitHub Copilot, Claude Code and Kiro equally (locations, frontmatter differences, portability).
- Added later: an agentic design patterns chapter (15) that catalogues every pattern, including RAG, with links back to the relevant sections. The capstone moved to 16.
- Added later: an agent protocols chapter (09) covering MCP, A2A and the Agent Client Protocol (and the retired Agent Communication Protocol), with runnable A2A examples in C# and Python. Chapters 09-16 moved to 10-17.

### Final chapter list (supersedes the numbering in section 4)

| # | File | Title |
|---|---|---|
| 00 | `00-welcome-and-setup.md` | Welcome and setup |
| 01 | `01-how-ai-coding-agents-work.md` | How AI coding agents work |
| 02 | `02-instruction-files.md` | GitHub Copilot instruction files |
| 03 | `03-kiro-steering.md` | Kiro steering files |
| 04 | `04-agent-skills.md` | Agent Skills (Copilot, Claude Code, Kiro) |
| 05 | `05-instructions-vs-skills.md` | Instructions vs Skills |
| 06 | `06-custom-agents.md` | Custom agents and agent patterns |
| 07 | `07-hooks.md` | Hooks |
| 08 | `08-mcp-servers.md` | MCP servers |
| 09 | `09-agent-protocols.md` | Agent protocols: MCP, A2A and ACP |
| 10 | `10-spec-driven-development.md` | Spec-driven development (Kiro) |
| 11 | `11-where-files-live-and-sharing.md` | Where files live and how to share them |
| 12 | `12-automations.md` | Automations (scheduled agents) |
| 13 | `13-loops.md` | Loops |
| 14 | `14-agent-graphs.md` | Agent graphs |
| 15 | `15-goals.md` | Goals |
| 16 | `16-agentic-design-patterns.md` | Agentic design patterns (RAG, evaluator-optimizer, fan-out and more) |
| 17 | `17-capstone.md` | Capstone: putting it all together |

Chapter section order: 🎯 What you will learn → 💡 Why it's important → 📖 Content → 🛠️ Try it yourself → 🧠 Quiz → ✅ What you've learned → 🔗 References → 🌟 The takeaway.

## 1. Goal

A step-by-step, chapter-based markdown course that takes a **C# or Python** developer — from AI-zero via Foundations through Practitioner core — to the point where they can confidently customise AI coding agents and combine:

- GitHub Copilot instruction files
- Agent Skills (SKILL.md), including skills with Python and .NET C# file-based app scripts
- Custom agents
- Hooks
- Kiro steering files
- Kiro spec-driven development
- Advanced: automations, loops, graphs (multi-agent orchestration), goals

Cross-cutting topics covered in every relevant chapter and consolidated in a dedicated one:

- Where files live on Windows, macOS and Linux
- Using them in a single repo
- Using them in a VS Code (multi-root) workspace
- Sharing them across multiple repos

## 2. Proposed repository structure

```
primer/
├── README.md                          # Course index, learning path, how to use the guide
├── QUICKSTART.md                      # Day 0–1, one tool (added in beginner-path revision)
├── stages/                            # Progression guides linking into chapters/ (added)
│   ├── beginner|practitioner|advanced|master/README.md
├── LICENSE                            # MIT (added unless a preferred licence already existed)
├── chapters/
│   ├── 00-welcome-and-setup.md
│   ├── 01-how-ai-coding-agents-work.md
│   ├── 02-instruction-files.md
│   ├── 03-kiro-steering.md
│   ├── 04-agent-skills.md
│   ├── 05-instructions-vs-skills.md
│   ├── 06-custom-agents.md
│   ├── 07-hooks.md
│   ├── 08-kiro-spec-driven-development.md
│   ├── 09-where-files-live-and-sharing.md
│   ├── 10-automations.md
│   ├── 11-loops.md
│   ├── 12-graphs-multi-agent-orchestration.md
│   ├── 13-goals.md
│   └── 14-capstone-putting-it-together.md
├── appendices/
│   ├── a-cheat-sheet.md               # One-page "which feature do I need?"
│   ├── b-glossary.md
│   ├── c-troubleshooting.md           # "Why isn't my instruction/skill/hook loading?"
│   └── d-further-reading.md
└── examples/                          # Copy-paste-ready files referenced by chapters
    ├── github-copilot/.github/
    │   ├── copilot-instructions.md
    │   ├── instructions/{csharp,python,tests}.instructions.md
    │   ├── agents/{planner,implementer,security-reviewer}.agent.md
    │   ├── hooks/guardrails.json
    │   └── skills/...                 # same skills as below (open standard)
    ├── kiro/.kiro/
    │   ├── steering/{product,tech,structure,testing}.md
    │   ├── agents/{planner,security-reviewer}.json
    │   ├── hooks/{format-on-save,block-dangerous}.json
    │   ├── skills/...
    │   └── specs/todo-api-due-dates/{requirements,design,tasks}.md
    ├── skills/
    │   ├── release-notes/             # Skill 1: Python + C# scripts
    │   │   ├── SKILL.md
    │   │   ├── scripts/release_notes.py
    │   │   ├── scripts/release-notes.cs
    │   │   └── templates/release-notes-template.md
    │   └── dependency-age-check/      # Skill 2: Python + C# scripts
    │       ├── SKILL.md
    │       ├── scripts/dep_age.py
    │       └── scripts/dep-age.cs
    ├── workspace/primer.code-workspace   # Multi-root VS Code workspace example
    └── sharing/
        ├── sync-ai-config.py          # Sync a shared config repo into many repos
        └── sync-ai-config.cs          # Same thing as a .NET file-based app
```

## 3. Consistent chapter template

Every chapter uses exactly these sections, in this order. This is enforced (see idea 7.8).

```markdown
# Chapter NN: <Title>

> Level: Beginner | Intermediate | Advanced · Time: ~NN min · Applies to: Copilot | Kiro | Both | Open standard
> Prerequisites: Chapter NN, ...

## What you will learn
- 3 to 6 bullets, each an outcome ("You will be able to...")

## Why it's important
- A short paragraph: the problem this solves, with a before/after scenario

## Content
### Concept                      (what it is, in plain English, plus a diagram where useful)
### Where it lives               (Windows / macOS / Linux table; repo vs user vs org scope)
### Using it in a single repo
### Using it in a VS Code workspace
### Sharing it across repos
### Worked examples              (at least 2, complete and copy-paste ready)
### When to use it / when not to
### Common pitfalls

## Try it yourself
- A hands-on exercise with an expected outcome, plus a "check yourself" question or two

## What you've learned
- A recap mirroring the "What you will learn" bullets

## References
- Links to every source used for the chapter

## The takeaway
> One poignant sentence on why this matters and how it makes you more effective.
```

Notes:
- Some Content sub-sections may be marked "Not applicable" (for example "Sharing across repos" in chapter 01) so the structure stays consistent.
- On your wording question: "performance" works, but it can be confused with code performance. I suggest "effectiveness" in the text and "The takeaway" as the heading. Alternatives: "impact", "leverage", "productivity".

## 4. Chapter outlines

I reordered your list slightly so each concept builds on the last: steering sits next to instruction files (they are the Kiro and Copilot versions of the same idea), and the instructions-vs-skills comparison comes straight after skills are introduced.

### Part 1: Foundations

**00. Welcome and setup**
- How to use the guide, the learning path diagram, the icon/label conventions.
- Install: VS Code plus GitHub Copilot, Kiro (IDE and CLI), Git, Python 3.12+, .NET 10 SDK (current LTS, which introduced file-based apps).
- Create the practice repo used throughout the course (a small .NET "Todo API"). Dual C#/Python skill and protocol samples are first-class; a dedicated Python practice starter remains a follow-up.

**01. How AI coding agents work (the mental model)** (new idea, recommended)
- Context window, tokens, and why "more instructions" is not always better.
- The agent loop: read context, plan, call tools, observe, repeat.
- The customization stack: always-on context (instructions/steering), on-demand context (skills), personas (custom agents), deterministic automation (hooks), structured process (specs), autonomy (loops/goals/graphs).
- This chapter is what makes the "instructions vs skills" difference click later.

### Part 2: Teaching the agent about your project

**02. GitHub instruction files**
- `.github/copilot-instructions.md` (repo-wide, always on).
- `.github/instructions/*.instructions.md` with `applyTo` globs (path-specific).
- `AGENTS.md` (cross-tool; nearest file in the directory tree wins; also read by Kiro).
- User-level instructions in the VS Code profile, and personal/org instructions on GitHub.com.
- Sidebar: prompt files (`.github/prompts/*.prompt.md`), what they are, and why many are being migrated to skills.
- Examples: a C# conventions file, a Python conventions file scoped with `applyTo: "**/*.py"`, and a test-writing guide scoped to test folders.

**03. Kiro steering files**
- `.kiro/steering/*.md` (workspace) and `~/.kiro/steering/` (global).
- Inclusion modes: `always`, `fileMatch` (with `fileMatchPattern`), `manual` (`#` in chat), `auto` (description-matched).
- Foundation files: `product.md`, `tech.md`, `structure.md`.
- Live file references with `#[[file:path]]` (for example pulling an OpenAPI spec in).
- AGENTS.md support, and how steering maps to Copilot instructions (side-by-side table).
- Examples: a global "personal preferences" steering file, a `fileMatch` testing standard, and a `manual` release checklist.

**04. Agent Skills**
- The open standard (agentskills.io): folder + `SKILL.md` + optional scripts/templates/resources.
- Frontmatter rules (`name` must match the folder, lowercase-hyphenated, max 64 chars; `description` max 1024 chars and it is what triggers loading).
- Progressive disclosure: only name + description sit in context until the skill is needed.
- Invocation: automatic (description match) and explicit (`/skill-name` in VS Code and Kiro).
- Locations: `.github/skills`, `.claude/skills`, `.agents/skills`, `~/.copilot/skills`, `~/.agents/skills`, `.kiro/skills`, `~/.kiro/skills`.
- Skill 1, `release-notes`: reads `git log`, groups Conventional Commits into Features/Fixes/Breaking, fills a markdown template.
  - `scripts/release_notes.py` (standard library only).
  - `scripts/release-notes.cs` (.NET file-based app, run with `dotnet run release-notes.cs`, shebang for macOS/Linux).
- Skill 2, `dependency-age-check`: compares installed versus latest package versions and classifies them as High (major behind), Medium (minor behind) or Low (patch behind). This mirrors the "evergreening" steering rule you already use, so it doubles as a real, useful tool.
  - `scripts/dep_age.py` (reads `requirements.txt`/`package.json`, queries PyPI/npm).
  - `scripts/dep-age.cs` (reads `*.csproj`, queries NuGet; shows `#:package` if a package is needed).
- Teaching point: `SKILL.md` tells the agent to pick the Python or C# script depending on which runtime is available. One skill, two implementations.
- One skill folder used unchanged by both Copilot and Kiro, which demonstrates portability.

**05. Instruction files vs Skills (and steering)**
- The core distinction: instructions are always-on rules ("how we write code here"); skills are on-demand capabilities ("how to do this specific task").
- Comparison table: trigger, context cost, content (text only vs scripts/resources), portability, scope, best for.
- Decision flowchart (Mermaid): "Does it apply to almost every request?" → instruction/steering. "Is it a multi-step procedure, or does it need scripts/templates?" → skill. "Must it happen every time, guaranteed?" → hook.
- Same knowledge written both ways, for example "how we write database migrations" as an instruction file vs as a skill, and why the skill wins once it exceeds a few lines or needs a script.
- Anti-patterns: a 600-line `copilot-instructions.md`; a skill with a vague description that never triggers; putting hard rules in a skill (it may not load) instead of a hook.
- Refactoring exercise: split a bloated instruction file into a lean instruction file plus two skills.

### Part 3: Shaping agent behaviour

**06. Custom agents**
- What a persona is: its own instructions, tool restrictions, model and context.
- VS Code/Copilot: `.github/agents/*.agent.md` (frontmatter: `description`, `tools`, `model`, `handoffs`), user profile agents, org-level agents in `.github-private`.
- Kiro: JSON agent configs in `.kiro/agents/` and `~/.kiro/agents/` (`prompt`, `tools`, `allowedTools`, `resources`, `mcpServers`), and using them as sub-agents.
- Examples: a read-only `security-reviewer`; a `planner` → `implementer` → `reviewer` handoff chain in VS Code; the equivalent Kiro agents.
- When a custom agent beats a skill: when you need different tools or permissions, not just different knowledge.

**07. Hooks**
- Deterministic automation. The model does not choose whether it runs.
- Copilot: `.github/hooks/*.json` (`sessionStart`, `userPromptSubmitted`, `preToolUse`, `postToolUse`, `sessionEnd`, ...); VS Code support is currently in preview.
- Kiro: `.kiro/hooks/*.json` with triggers such as `PreToolUse`, `PostToolUse`, `PostFileSave`, `PostFileCreate`, `SessionStart`, `Stop`, `PreTaskExec`/`PostTaskExec`; `command` vs `agent` actions; exit code 2 blocks the action.
- Examples, each with Python and C# hook scripts: block destructive shell commands, run the formatter after edits, scan for secrets before a commit, and run tests when a spec task completes.
- Security section: hooks run shell commands on your machine, so review before trusting a repo.

### Part 4: Structured delivery

**08. Spec-driven development (Kiro)**
- Why vibe coding breaks down on bigger features.
- `.kiro/specs/<feature>/requirements.md` (EARS notation: "WHEN ... THE SYSTEM SHALL ..."), `design.md`, `tasks.md`.
- Feature Specs (requirements-first and design-first), Bugfix Specs (root cause, fix, preserve behaviour), Quick Spec.
- Full walkthrough: add "due dates and reminders" to the Todo API from idea to merged code.
- How steering, skills and hooks plug into a spec (for example a `PostTaskExec` hook runs tests after each task).
- Sidebar: doing spec-style development with Copilot (planner agent plus a plan file) for teams not on Kiro.

### Part 5: Organising and sharing

**09. Where files live and how to share them**
- Master matrix: every feature × scope (repo / user / org) × OS (Windows / macOS / Linux) with full paths, for example:
  - Kiro global: `~/.kiro/...` vs `%USERPROFILE%\.kiro\...`
  - Copilot personal skills: `~/.copilot/skills` vs `%USERPROFILE%\.copilot\skills`
  - VS Code user profile prompts folder: `~/Library/Application Support/Code/User/prompts` (macOS), `%APPDATA%\Code\User\prompts` (Windows), `~/.config/Code/User/prompts` (Linux)
- Single repo: the recommended layout, what to commit, and what to keep personal.
- VS Code multi-root workspace (`.code-workspace`): how each folder's customizations are discovered, monorepo parent discovery (`chat.useCustomizationsInParentRepositories`), and Kiro multi-root workspaces.
- Sharing across repos, from simplest to most governed:
  1. User-level folders (personal only)
  2. Symlinks (`ln -s` / `mklink /D`)
  3. A shared "ai-config" repo plus a sync script (Python and C# versions provided)
  4. Git submodule/subtree
  5. VS Code settings that add extra instruction/skill locations
  6. Org/enterprise-level agents and instructions on GitHub; Kiro Configuration Sync for the web
- Guidance on what belongs at each level, and how to avoid conflicting rules.

### Part 6: Advanced

**10. Automations**
- Running agents without you: Kiro on the web scheduled automations (they open a PR when done), Copilot cloud agent assigned from issues, CLI agents in CI (GitHub Actions) in non-interactive mode.
- Example: a weekly "dependency age check" automation that uses Skill 2 and opens a PR.
- Guardrails: least-privilege tokens, branch protection, human review.

**11. Loops**
- The agent loop from chapter 01, now deliberate: implement → verify → fix.
- Reviewer loops (a reviewer sub-agent sends work back until it passes), "Ralph"-style loops, and bounded iterations with stop conditions.
- Cost and runaway control: max iterations, clear exit criteria, and why a cap is a backstop rather than a finish line.

**12. Graphs (multi-agent orchestration)**
- Topologies: sequential pipeline, fan-out/fan-in, supervisor/worker, DAG.
- Kiro sub-agent pipelines (stages with `depends_on`, parallel stages), and handoffs in VS Code custom agents.
- Example: research ×3 in parallel → implementer → reviewer loop.
- Brief pointer to code-level frameworks (such as LangGraph) for people building their own agents.

**13. Goals**
- Goal-driven autonomy: Kiro CLI `/goal` (iterates until acceptance criteria are verified; default 5 iterations, configurable with `--max`), plus the equivalent features in other tools.
- Writing verifiable goals: measurable acceptance criteria, tests as the oracle.
- How goals relate to specs: a spec's acceptance criteria make excellent goal criteria.

**14. Capstone: putting it all together**
- One end-to-end scenario on the Todo API that uses every feature: steering/instructions, a skill with scripts, a custom reviewer agent, hooks, a spec, a goal-driven implementation loop and a scheduled automation.
- Includes a "maturity ladder" self-assessment: which features to adopt first in a real team.

### Appendices
- A. Cheat sheet: a one-page decision table covering every feature.
- B. Glossary.
- C. Troubleshooting: skill not triggering (description, name/folder mismatch), `applyTo` not matching, hook not firing, which file wins when rules conflict.
- D. Further reading.

## 5. Primary references (verified during planning; each chapter will cite its own)

- GitHub Copilot customization cheat sheet: https://docs.github.com/en/copilot/reference/customization-cheat-sheet
- VS Code custom instructions: https://code.visualstudio.com/docs/copilot/customization/custom-instructions
- VS Code Agent Skills: https://code.visualstudio.com/docs/agent-customization/agent-skills
- VS Code custom agents: https://code.visualstudio.com/docs/copilot/customization/custom-chat-modes
- GitHub Copilot hooks: https://docs.github.com/copilot/how-tos/use-copilot-agents/coding-agent/use-hooks
- Agent Skills open standard: https://agentskills.io
- AGENTS.md: https://agents.md
- Kiro steering: https://kiro.dev/docs/steering/
- Kiro skills: https://kiro.dev/docs/skills/
- Kiro custom agents: https://kiro.dev/docs/custom-agents/
- Kiro sub-agents: https://kiro.dev/docs/custom-agents/subagents/
- Kiro hooks: https://kiro.dev/docs/hooks/ and https://kiro.dev/docs/hooks/types/
- Kiro specs: https://kiro.dev/docs/specs/ and https://kiro.dev/docs/specs/bugfix-specs/
- Kiro /goal: https://kiro.dev/docs/cli/chat/goal/
- Kiro automations: https://kiro.dev/blog/introducing-automations/
- .NET file-based apps: https://learn.microsoft.com/dotnet/core/sdk/file-based-apps
- Awesome Copilot (community examples): https://awesome-copilot.github.com

## 6. Implementation order (agent-executable)

Each phase ends with a verification step. Phases 3 to 6 can be parallelised across sub-agents because the chapters are independent once the template and examples exist.

1. **Scaffold.** Create the folder structure, `README.md` with the learning path, and a `chapters/_TEMPLATE.md` holding the section skeleton from section 3.
2. **Examples first.** Build `examples/` (skills, scripts, hooks, agents, steering, spec, workspace, sync scripts). Verify:
   - `python3 scripts/release_notes.py` and `python3 scripts/dep_age.py` run against the practice repo.
   - `dotnet run scripts/release-notes.cs` and `dotnet run scripts/dep-age.cs` run on the pinned .NET SDK.
   - Hook scripts return the correct exit codes (0 = allow, 2 = block).
   - Skill `name` matches its folder name; frontmatter parses as valid YAML.
3. **Foundations.** Chapters 00 to 01.
4. **Core concepts.** Chapters 02 to 05 (05 depends on 02 to 04).
5. **Behaviour and delivery.** Chapters 06 to 08.
6. **Organising.** Chapter 09 (consolidates the "Where it lives" tables from earlier chapters).
7. **Advanced.** Chapters 10 to 13, then the capstone (14).
8. **Appendices.** A to D.
9. **Quality pass.**
   - Structure lint: every chapter has all required headings, in order.
   - Link check on every reference.
   - Re-verify all paths and feature names against current docs (these features change monthly).
   - Pin and record tool versions (Python, .NET SDK, VS Code, Kiro) in chapter 00, then produce the version-currency table required by your evergreening rule.
   - Read-through for a beginner audience: define jargon on first use and link to the glossary.

## 7. Extra ideas (tick the ones you want)

1. [ ] **Running practice project.** One small Todo API evolves through every chapter, so learning feels cumulative instead of a set of isolated snippets.
2. [ ] **Chapter 01 mental model.** Explains context windows and progressive disclosure, which makes instructions vs skills obvious rather than memorised.
3. [ ] **Mermaid diagrams.** Learning path, decision flowchart, agent loop, and DAG pipelines. These render natively on GitHub.
4. [ ] **Applies-to labels.** Every chapter and example is tagged Copilot / Kiro / Both / Open standard, so your friend knows what is portable.
5. [ ] **"Same thing, two tools" tables.** Copilot instructions ↔ Kiro steering, `.agent.md` ↔ Kiro agent JSON, Copilot hooks ↔ Kiro hooks.
6. [ ] **Exercises plus "check yourself" questions**, with answers in a collapsible `<details>` block.
7. [ ] **Security callouts.** Hooks and skill scripts execute code, so the guide covers trusting repos, secrets, and least-privilege automations.
8. [ ] **Dogfooding.** Ship this guide's own `.kiro/steering/chapter-style.md` and a `PostFileSave` hook that runs a small C# file-based app to validate the chapter template. The guide then demonstrates the concepts it teaches.
9. [ ] **Optional MCP chapter.** Not on your list, but MCP (connecting agents to external tools and data) is the other big building block. It could be a short chapter between 07 and 08.
10. [x] **Maturity ladder.** Week 1: instructions/steering; Week 2: skills; Week 3: hooks + agents + MCP; Month 2: specs, goals, loops (Ch 10, 13, 15); Month 3: graphs, automations (Ch 12, 14). Mirrored in Ch 00 preview and Ch 17.
11. [ ] **Printable cheat sheet** (appendix A) he can pin next to his monitor.

## 8. Open questions for you

1. **"Graph":** I have interpreted this as multi-agent orchestration graphs (DAG pipelines). Did you instead mean knowledge/code graphs (for example code-intelligence or knowledge-graph MCP servers)? I can cover both if you like.
2. **"Automations":** Scheduled/cloud agent runs (Kiro web automations, Copilot cloud agent, CI) is my interpretation. Should it also cover local automation such as cron with CLI agents?
3. **Tool balance:** Should the guide weight Copilot and Kiro equally, or lead with Kiro and treat Copilot as the comparison (or the reverse)?
4. **Skill scripts:** Two skills, each with both a Python and a C# implementation (as planned), or one skill per language?
5. **.NET version:** Target .NET 10 (LTS, stable) as planned, with notes on newer directives in .NET 11 previews?
6. **Friend's background:** Which languages does he know? This decides how much Python/C# explanation the scripts need.
7. **Tone:** Friendly and informal, or corporate-training style?
8. **Emoji section markers** (🎯 What you'll learn, 💡 Why, ✅ Recap): yes or no?
