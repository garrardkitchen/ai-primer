# Chapter 05: Instructions vs Skills

> **Level:** 🟡 Intermediate · **Time:** ~30–45 min (includes mini-capstone) · **Applies to:** GitHub Copilot · Kiro · Claude Code
>
> **Prerequisites:** [Chapter 02](02-instruction-files.md), [Chapter 03](03-kiro-steering.md), [Chapter 04](04-agent-skills.md)
>
> **Stage:** 🟡 Practitioner ([stage guide](../stages/practitioner/README.md)) — finishing this chapter (with the mini-capstone) means **core complete**.

You now have two tools that both "put text in front of the agent": instructions (or steering) and skills. They look alike, but they solve different problems. This chapter gives you a clear way to choose, and a refactoring you can repeat in your own repos.

## 🎯 What you will learn

- You will be able to explain the core difference: always-on rules vs on-demand capabilities.
- You will be able to compare instructions, steering and skills on trigger, context cost, content, portability and scope.
- You will be able to pick the right feature for a new piece of knowledge with a decision flowchart, including when the answer is a hook, a custom agent or an MCP server.
- You will be able to spot where the lines blur (description-only instructions, `auto` steering) and what those shortcuts cost you.
- You will be able to split a bloated instructions file into a lean file, a path-specific instruction and a skill.

## 💡 Why it's important

Most teams start by pouring everything into one file: `.github/copilot-instructions.md` grows to 200 lines, with coding rules, test rules, a release procedure and a deployment checklist. Every request now pays for all 200 lines, and rules start to contradict each other. The agent gets *worse* even though you told it more.

Split well, the same knowledge costs a fraction of the [context window](../appendices/b-glossary.md#context-window). The always-true rules stay always on, file-specific rules load for those files, and procedures load only when someone asks for them.

## 📖 Content

### What it is

The one-line version:

> **Instructions and steering** tell the agent *how things are here*, on (nearly) every request.
> **Skills** teach the agent *how to do a specific job*, only when that job comes up.

| | Instructions / steering | Skills |
|---|---|---|
| **Trigger** | Always, or when a matching file is in play (`applyTo`, `fileMatch`) | The request matches the `description`, or someone types `/skill-name` |
| **Context cost** | The full text, on every matching request | About 100 tokens of metadata until activated; then the body; then resources only if used |
| **Content** | Markdown rules and facts | Markdown steps **plus** `scripts/`, `references/` and `assets/` |
| **Portability** | Different file per tool (`copilot-instructions.md`, `.kiro/steering/`, `CLAUDE.md`); `AGENTS.md` is shared by Copilot and Kiro | One folder, same format in Copilot, Claude Code and Kiro; copy it into each tool's folder |
| **Scope** | Repo, folder or file pattern; personal; org (Copilot) | Repo or personal; org via plugins or remote skills |
| **Best for** | Conventions, stack facts, boundaries, "we always / we never" | Procedures, checklists with tooling, repeatable reports |
| **Standard** | [AGENTS.md](https://agents.md) for the cross-tool file | [agentskills.io](https://agentskills.io/specification) |

A handy mental model: instructions are the **poster on the team wall**; skills are the **runbook on the shelf**.

### Where it lives

This chapter is about choosing, not locations. For paths see [chapter 02](02-instruction-files.md) (Copilot instructions), [chapter 03](03-kiro-steering.md) (Kiro steering) and [chapter 04](04-agent-skills.md) (skills in all three tools). [Chapter 11](11-where-files-live-and-sharing.md) has the master matrix.

| Kind | Copilot | Kiro | Claude Code |
|---|---|---|---|
| Always-on | `.github/copilot-instructions.md`, `AGENTS.md` | `inclusion: always`, `AGENTS.md` | `CLAUDE.md` |
| Some files only | `.github/instructions/*.instructions.md` + `applyTo` | `inclusion: fileMatch` | `.claude/rules/*.md` + `paths:` |
| Skills (repo) | `.github/skills/`, `.claude/skills/`, `.agents/skills/` | `.kiro/skills/` | `.claude/skills/` |
| Skills (personal) | `~/.copilot/skills/`, `~/.agents/skills/` (VS Code also reads `~/.claude/skills/`) | `~/.kiro/skills/` | `~/.claude/skills/` |

### The decision flowchart

Ask these questions in order. The first three filter out jobs that aren't text-in-context at all.

```mermaid
flowchart TD
    Q[New rule, fact or procedure] --> A{Must it happen every time,<br/>guaranteed, with no judgement?}
    A -->|yes| H["Hook (chapter 07)"]
    A -->|no| B{Needs live data from<br/>outside the repo?}
    B -->|yes| M["MCP server (chapter 08)"]
    B -->|no| C{Needs different tools,<br/>permissions or a persona?}
    C -->|yes| CA["Custom agent (chapter 06)"]
    C -->|no| D{Applies to nearly<br/>every request?}
    D -->|yes| I["Always-on instructions / steering<br/>(or AGENTS.md)"]
    D -->|no| E{Only relevant to<br/>certain files?}
    E -->|yes| P["applyTo instruction /<br/>fileMatch steering"]
    E -->|no| F{Multi-step procedure,<br/>or needs scripts / templates?}
    F -->|yes| S["Skill (chapter 04)"]
    F -->|no| O["On-demand text: description-only<br/>instruction, auto or manual steering"]
```

Three examples to calibrate:

| Knowledge | Answer | Why |
|---|---|---|
| "Never force-push" | [Hook](07-hooks.md) (plus a line in AGENTS.md) | A rule the agent *might* follow isn't a safety net; [guard.cs](../examples/starter-repo/scripts/hooks/guard.cs) blocks it every time |
| "Models are `sealed record` types" | Instruction for `**/*.cs` | Short, true for every C# edit |
| "How we draft release notes" | Skill | A procedure with a script and a template, needed a few times a month |

### Using it in a single repo

The starter repo is already split the way this chapter recommends. Here's where each piece of knowledge ended up, and why:

| Knowledge | Copilot file | Kiro file | Reason |
|---|---|---|---|
| Commands, boundaries, project map | [AGENTS.md](../examples/starter-repo/AGENTS.md) | same file | Every request, both tools, one copy |
| C# and answer style | [copilot-instructions.md](../examples/starter-repo/.github/copilot-instructions.md) | `tech.md`, `product.md`, `structure.md` (always) | Every request |
| Test conventions | [tests.instructions.md](../examples/starter-repo/.github/instructions/tests.instructions.md) (`applyTo`) | [testing.md](../examples/starter-repo/.kiro/steering/testing.md) (`fileMatch`) | Only when editing tests |
| API design rules | [api-design.instructions.md](../examples/starter-repo/.github/instructions/api-design.instructions.md) (description only) | [api-design.md](../examples/starter-repo/.kiro/steering/api-design.md) (`auto`) | Only for endpoint work; text only |
| Release checklist | — | [release-checklist.md](../examples/starter-repo/.kiro/steering/release-checklist.md) (`manual`) | Only when you ask |
| Release notes, dependency age | `.github/skills/` | `.kiro/skills/` | Procedures with scripts |

The whole always-on Copilot file is about 20 lines. That's the goal.

### Using it in a VS Code workspace

The choice doesn't change in a multi-root workspace; only discovery does. Each folder brings its own instructions, steering and skills, and Kiro's `fileMatch` steering only fires for files in the same root. See [chapter 11](11-where-files-live-and-sharing.md).

### Sharing it across repos

Portability is a real point in favour of skills. A skill folder is byte-for-byte identical in all three tools (the starter repo's `.ai-config.lock.json` stores the same SHA-256 for each copy). Instructions need one file per tool, except for `AGENTS.md`, which Copilot and Kiro both read. So a good sharing recipe is:

- Shared *rules* go in `AGENTS.md`.
- Shared *procedures* go in skills.
- Tool-specific tweaks stay in `copilot-instructions.md` or steering.

The sync script from chapter 04 ([sync-ai-config.cs](../examples/sharing/sync-ai-config.cs)) handles both. Chapter 11 covers the rest.

### Worked examples

#### Example 1: "How we write release notes", written both ways

**As an instruction** (illustrative, don't commit this). It sits in `copilot-instructions.md` and loads on every request:

```markdown
## Release notes

When asked for release notes:
1. Find the last tag with `git describe --tags --abbrev=0`.
2. List commits since then with `git log --no-merges --oneline <tag>..HEAD`.
3. Group them: `feat` → ✨ Features, `fix` → 🐛 Bug fixes, `perf` → ⚡ Performance,
   `docs` → 📚 Documentation, `!` or `BREAKING CHANGE` → ⚠️ Breaking changes,
   anything else → 🧹 Other changes.
4. Write 2 to 4 highlights in plain English for users.
5. Every breaking change needs an upgrade note.
6. Never run `git tag` or `git push`.
```

**As a skill**: the real [release-notes](../examples/skills/release-notes/SKILL.md) skill. The frontmatter description is all that loads until someone asks:

```yaml
name: release-notes
description: Generate release notes or a changelog from git history by grouping Conventional Commits (feat, fix, perf, docs, breaking changes). Use when asked to draft release notes, write a changelog, summarise what changed since the last tag, or prepare a release.
```

When it activates, the agent runs [release-notes.cs](../examples/skills/release-notes/scripts/release-notes.cs) (or the Python twin), which does steps 1–3 in code, then fills in [the template](../examples/skills/release-notes/assets/release-notes-template.md).

| | As an instruction | As a skill |
|---|---|---|
| Context cost | Every request, even "rename this variable" | About 100 tokens until activated |
| Consistency | The model classifies commits by reading them, so results can vary | The regex in the script classifies them the same way every time |
| Testable | No | Yes: run the script, check the exit code and output |
| Portable | Rewrite for steering and `CLAUDE.md` | Same folder in all three tools |
| Discoverable | Invisible | `/release-notes` in every tool |

**Verdict: skill.** It's a procedure, it benefits from a script, and it's needed occasionally.

#### Example 2: a one-line rule, written both ways

"Nullable reference types are on: never silence warnings with `!` unless you add a comment explaining why." That's one line from the starter repo's [copilot-instructions.md](../examples/starter-repo/.github/copilot-instructions.md).

As a skill, it would only load when a request *matched its description*. Requests like "add a due date to todos" don't mention nullability, so the rule would be missing exactly when it matters.

**Verdict: instruction.** Short rules that apply whenever code is written belong in always-on or `applyTo`/`fileMatch` files.

#### Example 3: splitting a bloated file

Here's a typical 200-line `copilot-instructions.md` and where each part should go:

| Section (lines) | Goes to | Kiro twin |
|---|---|---|
| Project overview, commands, "never do X" (35) | `AGENTS.md` | same file |
| C# coding standards (40, trimmed to 15) | lean `.github/copilot-instructions.md` | `tech.md` (always) |
| Test conventions (35) | `.github/instructions/tests.instructions.md` with `applyTo: 'tests/**/*.cs'` | `testing.md` (`fileMatch`) |
| Release-notes procedure (60) | `.github/skills/release-notes/` with a script | `.kiro/skills/release-notes/` |
| Long-dead rules nobody follows (30) | Delete them | — |

```text
Before                                  After
.github/copilot-instructions.md (200)   AGENTS.md (~35)
                                        .github/copilot-instructions.md (~15)
                                        .github/instructions/tests.instructions.md
                                        .github/skills/release-notes/
                                        .kiro/steering/{tech,testing}.md
                                        .kiro/skills/release-notes/
```

The always-on cost drops from 200 lines to about 50, and nothing was lost.

### Where the lines blur

Two features sit in the middle: text-only files that load on demand, like a skill.

| Feature | Behaves like a skill because… | …but unlike a skill |
|---|---|---|
| Copilot `.instructions.md` with `description` and no `applyTo` | Loads when the task matches the description | VS Code only (the GitHub.com and CLI docs describe `applyTo`); text only; Copilot format only |
| Kiro `inclusion: auto` steering | Matched against `description`; also a `/name` command | Text only (though `#[[file:...]]` helps); Kiro only; the V2 CLI may load it every time anyway |
| Kiro `inclusion: manual` steering | Loaded only when you type `#name` or `/name` | Like a skill with no auto-loading, but text only |
| Skill with `disable-model-invocation: true` (Copilot, Claude Code) | — | Slash-only, so it behaves like a manual prompt. Kiro has no equivalent yet (issue [#10985](https://github.com/kirodotdev/Kiro/issues/10985)) |
| Copilot prompt files (`*.prompt.md`) | Slash commands with a procedure | Deprecated for the Agent Host harness; VS Code Insiders can migrate them to skills |

A good rule: **if it's a few paragraphs of reference text for one tool, an on-demand instruction or `auto` steering is fine. Once it needs a script, a template, or has to work in several tools, make it a skill.**

### When to use it (and when not to)

> 💡 **Tip: rules of thumb**
>
> - Would you put it on a poster by the team's desks? → **instructions / steering**.
> - Would you put it in a runbook? → **skill**.
> - Should breaking it be impossible? → **hook**, not text.
> - Does it need a script? → it's a **skill**.
> - One-line rules never become skills. Sixty-line procedures never live in always-on files.
> - Not sure? Start as an instruction and promote it to a skill when it grows into steps or needs tooling (the course's suggestion, not an official rule).

### Common pitfalls

These are the anti-patterns to watch for:

- **The kitchen-sink file.** One giant always-on file. It costs context everywhere, and conflicting rules creep in.
- **Rules hidden in skills.** A "C# style" skill that only loads when someone says "style". Conventions must be always on (or `applyTo`/`fileMatch`).
- **Safety in text.** "Never run `git push`" in a skill or instruction is advice. Use a hook for anything that must never happen.
- **The same rule in three places.** `copilot-instructions.md`, `tech.md` and `CLAUDE.md` all say "use xUnit", then drift apart. Put shared rules in `AGENTS.md`.
- **Contradictions across levels.** VS Code combines instruction sources additively and says not to depend on order. When a repo-wide and a path-specific instruction conflict, the GitHub docs say which one wins is non-deterministic. Kiro is clearer (workspace beats global), but it's still better to avoid the conflict.
- **Tool-specific fields in shared skills.** `when_to_use` or `context: fork` break portability. Keep shared skills to the spec fields.
- **Procedures as description-only instructions.** Fine for reference text, but once you're describing "run this, then that", write the script and make it a skill.

## 🛠️ Try it yourself

1. **Build a bloated file.** In a scratch copy of the starter repo, merge `copilot-instructions.md`, all four `.github/instructions/*.instructions.md` files and the body of the `release-notes` `SKILL.md` into one big `.github/copilot-instructions.md`. Delete the originals and the `.github/skills/release-notes` and `.claude/skills/release-notes` folders.
2. **Feel the cost.** Ask Copilot *"rename `Todo` to `TodoItem` in Program.cs"*, then run `Developer: Open Agent Debug Logs` from the command palette and look at what was loaded. Notice the release-notes text came along for a rename.
3. **Refactor it.** Using the table in Example 3, split the file back into: a lean `copilot-instructions.md`, `csharp`, `python` and `tests` instruction files with `applyTo`, a description-only `api-design.instructions.md`, and a `release-notes` skill. Expected: your result looks like the original starter repo. Compare with `diff -r`.
4. **Do the Kiro half.** Check that each Copilot file has a Kiro twin (`tech.md`, `testing.md`, `api-design.md`, `.kiro/skills/release-notes/`). Add any that are missing.
5. **Classify five rules.** For each, use the flowchart and write down your answer: (a) "Use `ILogger<T>`, not `Console.WriteLine`", (b) "Block `DROP TABLE` in any shell command", (c) "How to add a new EF Core migration and verify it", (d) "Look up the latest ASP.NET Core docs before answering", (e) "Reviewers may read files but never edit them". Check your answers against the quiz below.

## 🧠 Quiz

**1. In one sentence each, what are instructions/steering for, and what are skills for?**

<details><summary>Show answer</summary>

Instructions and steering are always-on (or file-scoped) rules about how things are in this repo. Skills are on-demand capabilities: a procedure, often with scripts or templates, loaded only when the job comes up.

</details>

**2. Which costs more context on a request that has nothing to do with it: a 60-line always-on instruction or a 60-line skill?**

<details><summary>Show answer</summary>

The instruction. It loads in full on every request, while an unused skill only costs its name and description (about 100 tokens).

</details>

**3. "Use `ILogger<T>`, never `Console.WriteLine`, in `src/`." Which feature would you use in Copilot and in Kiro?**

<details><summary>Show answer</summary>

A path-specific instruction with `applyTo: 'src/**/*.cs'` in Copilot, and steering with `inclusion: fileMatch` and `fileMatchPattern: "src/**/*.cs"` in Kiro. It's a short convention for certain files, not a procedure.

</details>

**4. "Block `DROP TABLE` in any shell command" and "Reviewers may read but never edit." Which features?**

<details><summary>Show answer</summary>

The first is a hook (chapter 07), because it must happen every time with no judgement. The second is a custom agent with restricted tools (chapter 06), because it needs different permissions.

</details>

**5. Your team has a 40-line "how to add an EF Core migration and verify it" guide that everyone uses in Copilot, Claude Code and Kiro. Where should it live?**

<details><summary>Show answer</summary>

A skill, copied or synced into `.claude/skills` (read by both Claude Code and Copilot) and `.kiro/skills`. It's a multi-step procedure, it's occasional, it could use a script, and one skill folder works in all three tools.

</details>


## 🏁 Mini-capstone (core complete)

Before you open custom agents, full hook suites or MCP farms, prove the foundation on **your** `todo-api` copy with **one** tool:

1. **Always-on:** `AGENTS.md` (and either `.github/copilot-instructions.md` or `.kiro/steering/`) states how to build, test and what to ask you first.
2. **One path-specific rule:** a Copilot `*.instructions.md` with `applyTo`, **or** a Kiro `fileMatch` steering file, for tests or C# files.
3. **One skill:** trigger `release-notes` or `dependency-age-check` (or a tiny skill you wrote) and get a useful result.
4. **Check:** ask the agent *"What rules do you always follow in this repo, and when would you load a skill?"* The answer should match what you put on disk.

You have now finished the [Practitioner](../stages/practitioner/README.md) core. Optional next tastes: one [hook](07-hooks.md) run, one [MCP](08-mcp-servers.md) server. Defer [Chapter 09 protocols](09-agent-protocols.md) and [Master](../stages/master/README.md) chapters (12–17) until you need them.

## ✅ What you've learned

- Instructions and steering are always-on rules about how things are; skills are on-demand capabilities for doing a job.
- They differ in trigger, context cost, content (skills can carry scripts and templates), portability and scope.
- The flowchart sends guaranteed behaviour to hooks, external data to MCP, different permissions to custom agents, and then chooses between always-on, file-scoped and skill.
- Description-only instructions and `auto` steering blur the line, but they're text-only and tied to one tool.
- A bloated instructions file splits cleanly into `AGENTS.md`, a lean always-on file, path-specific rules and skills.

## 🔗 References

- [VS Code: Custom instructions](https://code.visualstudio.com/docs/copilot/customization/custom-instructions): always-on, `applyTo` and description-based instructions; how sources combine
- [VS Code: Agent skills](https://code.visualstudio.com/docs/copilot/customization/agent-skills): how skills load on demand in Copilot
- [VS Code: Prompt files](https://code.visualstudio.com/docs/copilot/customization/prompt-files): prompt files and their deprecation for the Agent Host
- [GitHub Docs: Add repository custom instructions](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/add-custom-instructions/add-repository-instructions): repo, path-specific and AGENTS.md instructions on GitHub
- [GitHub Docs: Custom instructions for Copilot CLI](https://docs.github.com/en/copilot/how-tos/copilot-cli/customize-copilot/add-custom-instructions): how the CLI combines instruction files
- [Kiro: Steering](https://kiro.dev/docs/steering/): inclusion modes, including `auto` and `manual`
- [Kiro: Skills](https://kiro.dev/docs/skills/): progressive disclosure and activation in Kiro
- [Claude Code: Skills](https://code.claude.com/docs/en/skills): skills in Claude Code
- [Agent Skills specification](https://agentskills.io/specification): the open skill format
- [AGENTS.md](https://agents.md): the cross-tool instructions file

## 🌟 The takeaway

> Keep the poster short and the runbooks on the shelf: lean always-on rules plus on-demand skills give the agent exactly what it needs, exactly when it needs it.

---

[⬅️ Previous](04-agent-skills.md) · [🏠 Contents](../README.md) · [🟡 Practitioner](../stages/practitioner/README.md) · [Next ➡️](06-custom-agents.md) · [🟠 Advanced](../stages/advanced/README.md)
