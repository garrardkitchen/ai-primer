# Chapter 02: GitHub Copilot instruction files

> **Level:** 🟢 Beginner · **Time:** ~35 min · **Applies to:** GitHub Copilot · Claude Code · AGENTS.md (open format)
>
> **Prerequisites:** [Chapter 01](01-how-ai-coding-agents-work.md)
>
> **Stage:** 🟡 Practitioner ([stage guide](../stages/practitioner/README.md))

Instruction files are the simplest and most useful customization there is: Markdown files that tell Copilot how your project works. In this chapter you'll write repo-wide, path-specific and on-demand instructions for TodoApi, and see where `AGENTS.md` and Claude Code's `CLAUDE.md` fit in.

## 🎯 What you will learn

- You will be able to write a repo-wide `.github/copilot-instructions.md` that applies to every request.
- You will be able to write path-specific and on-demand `*.instructions.md` files using `applyTo`, `description`, `name` and `excludeAgent`.
- You will be able to use `AGENTS.md` (including nested ones) and say where `CLAUDE.md`, `.claude/rules` and `GEMINI.md` fit.
- You will be able to find user-level and organization-level instruction locations for each harness and OS.
- You will be able to explain how instruction sources combine, and why you shouldn't rely on precedence.
- You will be able to generate instruction files with `/init` and `/create-instructions`, and know why prompt files are moving to skills.

## 💡 Why it's important

Without instructions, every Copilot session starts from zero. Before: you ask for a new endpoint and get an MVC controller, `DateTime.Now` and no test, so you spend five minutes explaining your conventions. Again. After: a 20-line [instruction file](../appendices/b-glossary.md#instruction-file) says "minimal APIs, `TypedResults`, `TimeProvider`, a test for every change", and the first answer already fits your codebase. Write it once; every request benefits.

## 📖 Content

### What it is

An instruction file is plain Markdown that the harness adds to the agent's context. Copilot recognises several kinds:

| File | Scope | When it loads |
|---|---|---|
| `.github/copilot-instructions.md` | whole repo | every request (always on) |
| `.github/instructions/**/*.instructions.md` | files matching `applyTo`, or tasks matching `description` | when the agent works on matching files, or when the task matches; subfolders are searched too |
| `AGENTS.md` | cross-agent; root and nested folders | always on; the nearest `AGENTS.md` in the directory tree takes precedence |
| `CLAUDE.md`, `.claude/CLAUDE.md`, `CLAUDE.local.md`, `~/.claude/CLAUDE.md` | Claude format | always on (VS Code Local needs `chat.useClaudeMdFile`) |
| `.claude/rules/*.md` | Claude targeted rules | files matching `paths:` |
| `GEMINI.md` | agent instructions | GitHub.com cloud agent and Copilot CLI (not listed for VS Code chat) |

Here's how that plays out for one request:

```mermaid
flowchart TD
    R["Request: 'add a test for DELETE /todos/{id}'"] --> A["Always on:<br/>copilot-instructions.md + AGENTS.md"]
    R --> P{"Working on a file<br/>that matches applyTo?"}
    P -- "tests/TodoApi.Tests/*.cs" --> P1["csharp.instructions.md<br/>tests.instructions.md"]
    R --> D{"Task matches a<br/>description-only file?"}
    D -- "not an API change" --> D1["api-design.instructions.md<br/>stays unloaded"]
```

#### The `.instructions.md` frontmatter

A `*.instructions.md` file starts with a small YAML [frontmatter](../appendices/b-glossary.md#frontmatter) block:

| Field | Supported in | Meaning |
|---|---|---|
| `applyTo` | everywhere | glob(s) relative to the **workspace root**. Separate several with commas in one string: `"**/*.ts,**/*.tsx"`. `**` means every file. |
| `description` | VS Code | lets the agent load the file **on demand** when the task matches |
| `name` | VS Code | display name; defaults to the filename |
| `excludeAgent` | GitHub.com and CLI docs | `"code-review"` or `"cloud-agent"`; leave it out and both use the file |

Which fields you set decides how the file loads:

| `applyTo` | `description` | Behaviour |
|---|---|---|
| set | optional | applied automatically when the agent works on a matching file |
| - | set | loaded on demand when the task matches the description (VS Code) |
| - | - | manual only: you attach it to the chat yourself |

To pull in other files, use Markdown links. Paths are relative to the instructions file and use `/` separators. The Copilot CLI also supports `@relative/path` imports inside `copilot-instructions.md`, `AGENTS.md` and `CLAUDE.md` (but not in `GEMINI.md` or `*.instructions.md`).

> ⚠️ **Watch out:** The CLI docs disagree on whether `@` imports accept absolute paths: the how-to says `~/` and absolute paths aren't loaded, while the command reference says "relative ... or absolute". Stick to relative paths.

On GitHub.com, path-specific instructions are only used by the cloud agent and code review.

#### `AGENTS.md`: one file for every agent

[AGENTS.md](../appendices/b-glossary.md#agentsmd) is an open format for agent instructions that works across tools: Copilot reads it, and so does Kiro (chapter 03). Put one at the repo root, and optionally more in subfolders. GitHub's rule is that "the nearest AGENTS.md in the directory tree will take precedence".

In VS Code's Local harness, two settings control it:

| Setting | Effect | Default |
|---|---|---|
| `chat.useAgentsMdFile` | read `AGENTS.md` at all | check the Settings editor |
| `chat.useNestedAgentsMdFiles` | also read `AGENTS.md` files in subfolders | **off** |

> 💡 **Tip:** Put commands and boundaries (build, test, "never force-push") in `AGENTS.md`, because every tool reads it. Put Copilot-specific style rules in `copilot-instructions.md`. The starter repo does exactly this.

#### Where Claude Code fits

Claude Code uses `CLAUDE.md` for always-on instructions and `.claude/rules/*.md` for targeted ones. Copilot can read both formats:

- VS Code's Local harness reads `CLAUDE.md`, `.claude/CLAUDE.md`, `CLAUDE.local.md` and `~/.claude/CLAUDE.md` when `chat.useClaudeMdFile` is on.
- The Copilot CLI reads `CLAUDE.md` and `.claude/CLAUDE.md` in the repo.
- The Claude harness in VS Code's Agent Host reads user rules from `~/.claude/rules`.

Claude's targeted rules use `paths:` (an array of globs, default `**`), **not** `applyTo`:

```markdown
---
paths:
  - "tests/**/*.cs"
---
- Use `[Theory]` + `[InlineData]` for input variations.
```

#### How instructions combine

| Where | Rule |
|---|---|
| VS Code | sources are **additive**: "Do not depend on a file order or precedence rule" |
| Copilot CLI | everything is combined and identical duplicates are removed; there's no general precedence order |
| Repo-wide + path-specific | both apply; if they conflict, which one wins is non-deterministic |
| GitHub.com | personal first, then repository, then organization, "However, all sets ... are provided" |

The lesson: don't write rules that contradict each other and hope precedence sorts it out.

### Where it lives

| Scope | Windows | macOS / Linux |
|---|---|---|
| Repo, always on | `.github\copilot-instructions.md` | `.github/copilot-instructions.md` |
| Repo, path-specific / on-demand | `.github\instructions\**\*.instructions.md` | `.github/instructions/**/*.instructions.md` |
| Repo, cross-tool | `AGENTS.md` (root and subfolders) | `AGENTS.md` (root and subfolders) |
| Repo, Claude format | `CLAUDE.md`, `.claude\CLAUDE.md`, `.claude\rules\*.md` | `CLAUDE.md`, `.claude/CLAUDE.md`, `.claude/rules/*.md` |
| User, Copilot harness and CLI (always on) | `%USERPROFILE%\.copilot\copilot-instructions.md` | `~/.copilot/copilot-instructions.md` |
| User, Copilot harness and CLI (targeted) | `%USERPROFILE%\.copilot\instructions\` | `~/.copilot/instructions/` |
| User, Claude harness | `%USERPROFILE%\.claude\rules\` | `~/.claude/rules/` |
| User, VS Code Local harness | VS Code profile storage: create the file through the Agent Customizations editor | same |
| Organization | GitHub org **Settings → Copilot → Custom instructions** | same |
| Personal on GitHub.com | the instructions popup on the Copilot Chat page (github.com/copilot) | same |

Notes:

- For the Copilot CLI, `COPILOT_HOME` replaces `~/.copilot`.
- The exact profile folder the Local harness uses isn't documented, so let the Agent Customizations editor (`Chat: Open Customizations`) create the file for you. The VS Code **user settings** folders are documented: `%APPDATA%\Code\User\` (Windows), `$HOME/Library/Application Support/Code/User/` (macOS) and `$HOME/.config/Code/User/` (Linux).
- Settings Sync can roam Local profile instructions (`Settings Sync: Configure` → **Prompts and Instructions**). Files in `~/.copilot/instructions` and `~/.claude/rules` do **not** roam.

### Using it in a single repo

1. **Generate a starting point.** In Copilot Chat, `/init` creates a project-wide instructions file. In the Local harness, `/create-instructions` or the command `Chat: New Instructions File` creates a new instructions file for you.
2. **Trim it.** Generated files are a first draft. Keep only rules that apply to nearly every request.
3. **Add path-specific files** for rules that only matter for some files (tests, Python scripts).
4. **Check the switches** if you use VS Code's Local harness:

| Setting | What it does |
|---|---|
| `github.copilot.chat.codeGeneration.useInstructionFiles` | must be enabled for `copilot-instructions.md` to be used |
| `chat.includeApplyingInstructions` | include `applyTo`-based instructions |
| `chat.includeReferencedInstructions` | include files linked from instructions |
| `chat.useAgentsMdFile` / `chat.useNestedAgentsMdFiles` | `AGENTS.md` at the root / in subfolders |
| `chat.useClaudeMdFile` | read `CLAUDE.md` files |

5. **In the Copilot CLI**, instructions are found in the repo root, the current folder, the folders in between, and the folders of files being worked on (modular `*.instructions.md` files are not picked up from intermediate folders). Use `/instructions` to view and toggle them, and `--no-custom-instructions` to switch them all off. Changes only take effect in a new or resumed session.

Three task-specific instruction settings are still supported in VS Code (the older code-generation and test-generation settings have been deprecated since VS Code 1.102). Each takes an array of `{ "text": ... }` or `{ "file": ... }` entries:

```json
{
  "github.copilot.chat.commitMessageGeneration.instructions": [
    { "text": "Use Conventional Commits: feat:, fix:, docs:, perf:." }
  ],
  "github.copilot.chat.reviewSelection.instructions": [
    { "file": ".github/instructions/csharp.instructions.md" }
  ]
}
```

The third is `github.copilot.chat.pullRequestDescriptionGeneration.instructions`.

### Using it in a VS Code workspace

By default, VS Code only discovers customization files inside the folders you have open. Two settings widen that, and the course's [primer.code-workspace](../examples/workspace/primer.code-workspace) turns both on:

```jsonc
"settings": {
  // Monorepos: also load customizations from the parent git repo root (off by default).
  "chat.useCustomizationsInParentRepositories": true,
  // Load nested AGENTS.md files in sub-folders (off by default).
  "chat.useNestedAgentsMdFiles": true
}
```

`chat.useCustomizationsInParentRepositories` walks up from each workspace folder to the first `.git` folder and collects the instructions, `AGENTS.md`, `CLAUDE.md` and other customizations in between. It only kicks in when the workspace folder has no `.git` of its own, the parent does, and the parent is trusted.

> ⚠️ **Watch out:** The docs don't spell out exactly how instructions from several roots of a multi-root workspace are merged. After opening a workspace, check what was picked up in the Agent Customizations editor. The older `chat.instructionsFilesLocations` setting for extra folders is deprecated, and the Agent Host ignores it.

### Sharing it across repos

| Option | Who it's for | How |
|---|---|---|
| User-level file | just you | `~/.copilot/copilot-instructions.md` (Copilot harness and CLI), or a Local profile file plus Settings Sync |
| Extra CLI folders | just you, or a team convention | `COPILOT_CUSTOM_INSTRUCTIONS_DIRS`: a comma-separated list of folders containing `AGENTS.md` and `*.instructions.md` |
| Organization instructions | everyone in a GitHub org | org **Settings → Copilot → Custom instructions**; in VS Code set `github.copilot.chat.organizationInstructions.enabled` to `true` |
| Sync script | many repos with the same rules | [sync-ai-config.cs](../examples/sharing/sync-ai-config.cs) copies `AGENTS.md` and `.github/**` from a shared repo (chapter 11) |

For example, to share a folder of instructions with the Copilot CLI:

```bash
# macOS / Linux
export COPILOT_CUSTOM_INSTRUCTIONS_DIRS="$HOME/src/ai-config/instructions"
```

```powershell
# Windows PowerShell
$env:COPILOT_CUSTOM_INSTRUCTIONS_DIRS = "$HOME\src\ai-config\instructions"
```

Org instructions are supported for Copilot Chat on GitHub.com, code review and the cloud agent. VS Code's docs also describe discovering them, so support differs slightly between the docs. Chapter 11 compares all the sharing options, including agent plugins.

### Worked examples

All of these come from the starter repo, so you can open them side by side.

#### Example 1: the repo-wide file

[copilot-instructions.md](../examples/starter-repo/.github/copilot-instructions.md) is short, and it points to `AGENTS.md` instead of repeating the commands:

```markdown
# Copilot instructions for TodoApi

These apply to every Copilot request in this repository. Build/test commands and boundaries live in `AGENTS.md`, which Copilot also reads.

## Coding standards

- Target .NET 10 and C# 14. Use file-scoped namespaces, primary constructors and collection expressions (`[]`).
- Keep endpoints in minimal-API style in `Program.cs`, grouped with `MapGroup`. Don't introduce MVC controllers.
- Return `Results.*` / `TypedResults.*`; validation failures use `Results.ValidationProblem(...)`.
- Models are `sealed record` types. Mutations use `with` expressions, never setters.
- Nullable reference types are on: never silence warnings with `!` unless you add a comment explaining why.
```

#### Example 2: path-specific files for C# and tests

[csharp.instructions.md](../examples/starter-repo/.github/instructions/csharp.instructions.md) applies to every `.cs` file:

```markdown
---
name: 'C# conventions'
description: 'C# style rules for all .cs files in this repo.'
applyTo: '**/*.cs'
---

# C# conventions

- Use `var` when the type is obvious from the right-hand side.
- Async methods end in `Async` and accept a `CancellationToken` when they do I/O.
- Use `Lock` (the .NET 9+ type) with `lock` statements rather than locking on `object`.
- Guard clauses first, happy path last. No nested `if` pyramids.
- XML doc comments (`///`) on every public type.
```

[tests.instructions.md](../examples/starter-repo/.github/instructions/tests.instructions.md) narrows the glob to the test project:

```markdown
---
name: 'Test conventions'
description: 'How to write xUnit tests for TodoApi.'
applyTo: 'tests/**/*.cs'
---

# Test conventions

- Integration tests use `WebApplicationFactory<Program>` through `IClassFixture<>`.
- One behaviour per test. Arrange / Act / Assert, separated by a blank line.
- Use `[Theory]` + `[InlineData]` for input variations instead of copy-pasted tests.
- Never use `Thread.Sleep` or real clocks; inject `TimeProvider` and use `FakeTimeProvider` in tests.
```

The Python equivalent, [python.instructions.md](../examples/starter-repo/.github/instructions/python.instructions.md), uses `applyTo: '**/*.py'` and rules such as "Use `argparse`; never prompt for input (agents can't answer prompts)."

#### Example 3: an on-demand file

[api-design.instructions.md](../examples/starter-repo/.github/instructions/api-design.instructions.md) has **no** `applyTo`, so it only loads when a task matches its description:

```markdown
---
name: 'API design'
description: 'REST API design rules. Use when adding or changing HTTP endpoints, routes, status codes or request/response models.'
---

# API design

No `applyTo` here: Copilot loads this file **on demand** when a request matches the description above.

- Routes are plural nouns: `/todos`, `/todos/{id}`. Actions that aren't CRUD use a sub-resource: `PUT /todos/{id}/complete`.
- Status codes: `201 Created` with a `Location` header for creates, `204 No Content` for deletes, `404` for unknown ids, `400` with a ValidationProblem body for bad input.
- Never break an existing route. Add a new one and mark the old one obsolete in the docs.
- Dates are ISO 8601 UTC (`DateTimeOffset`), serialized as strings.
```

This is the same idea as a skill's description (chapter 04), but text only.

#### Example 4: which files load for which request

What you'd expect for three requests in the starter repo. On-demand loading is the model's judgement, so treat the last column as likely rather than certain.

| Request | `copilot-instructions.md` + `AGENTS.md` | `csharp` | `tests` | `python` | `api-design` |
|---|---|---|---|---|---|
| "Add a test for DELETE with an unknown id" | yes | yes | yes | - | probably not |
| "Add `PATCH /todos/{id}` to rename a todo" | yes | yes | yes (when it writes the test) | - | yes |
| "Make `guard.py` also block `sudo rm`" | yes | - | - | yes | - |

#### Example 5: keeping a file away from code review

If a rule helps the coding agent but only adds noise to PR reviews, exclude the reviewer:

```markdown
---
applyTo: 'scripts/**/*.cs'
excludeAgent: 'code-review'
---
- Hook scripts must read stdin once and exit with 0 (allow) or 2 (block).
```

> 💡 **Tip:** Copilot code review reads instructions from the PR's **head** branch, so a PR that changes the instructions is reviewed with the new version.

### Prompt files (sidebar)

[Prompt files](../appendices/b-glossary.md#prompt-file) (`.github/prompts/*.prompt.md`) are reusable prompts you run as `/name`, via `Chat: Run Prompt`, or with the play button. Their frontmatter supports `description`, `name`, `argument-hint`, `agent`, `model` and `tools`:

```markdown
---
agent: 'agent'
description: 'Add a new minimal-API endpoint with a test'
tools: ['search/codebase', 'vscode/askQuestions']
---
Ask for the route and HTTP verb if not provided, then add the endpoint and an xUnit test.
```

> ⚠️ **Watch out:** Prompt files are **deprecated for the Agent Host** (they aren't loaded there), and they aren't supported in the Copilot CLI or on GitHub.com. They still work in the Local harness, which "will be removed in a future release". For new work, write a [skill](../appendices/b-glossary.md#skill) instead (chapter 04). VS Code Insiders has a migration setting, `chat.customizations.promptMigration.enabled`, that converts prompts to skills.

### When to use it (and when not to)

| Use... | For... | Not for... |
|---|---|---|
| `copilot-instructions.md` | short rules that apply to nearly every request: stack, style, answer format | anything that only applies to some files |
| `applyTo` instructions | rules for one kind of file: tests, Python scripts, migrations | multi-step procedures |
| description-only instructions | topic rules needed now and then (API design) | anything that needs scripts or templates: that's a skill |
| `AGENTS.md` | commands and boundaries every tool should know | Copilot-only features |
| none of these | must-happen rules, different tool permissions, external data | use a hook (07), a custom agent (06) or MCP (08) |

Kiro has the same ideas under different names, which chapter 03 covers:

| Copilot | Kiro steering |
|---|---|
| `copilot-instructions.md` | `inclusion: always` |
| `applyTo` | `inclusion: fileMatch` + `fileMatchPattern` |
| description-only `.instructions.md` | `inclusion: auto` + `name` + `description` |
| no `applyTo`, no `description` (manual attach) | `inclusion: manual` |

### Common pitfalls

| Pitfall | Symptom | Fix |
|---|---|---|
| A bloated `copilot-instructions.md` | answers get vaguer; rules get ignored | keep it lean; move specifics into `applyTo` files or skills (chapter 05) |
| Conflicting rules across files | Copilot follows one rule on some runs and the other rule on others | one rule, one place; the tools don't guarantee precedence |
| `applyTo` relative to the wrong folder | the file never loads | globs are relative to the **workspace root**, not to the instructions file; opening a parent folder changes the root |
| Several globs written as a YAML list | the docs only document one string, so a list isn't guaranteed to work | use the documented form, one comma-separated string: `'**/*.cs,**/*.csx'` |
| `copilot-instructions.md` ignored in the Local harness | no repo rules in answers | enable `github.copilot.chat.codeGeneration.useInstructionFiles` |
| Nested `AGENTS.md` ignored in VS Code | subfolder rules missing | turn on `chat.useNestedAgentsMdFiles` (default off) |
| `applyTo` in `.claude/rules` | Claude rules load everywhere or nowhere | Claude rules use `paths:` |
| Personal file in the wrong folder for the harness | works in the CLI, not in VS Code (or the reverse) | `~/.copilot/...` is for the Copilot harness and CLI; Local uses profile storage |
| Editing instructions mid-session in the CLI | no change | start a new session or resume one |

## 🛠️ Try it yourself

1. In your `todo-api` copy, create `.github/instructions/endpoints.instructions.md`:

   ```markdown
   ---
   name: 'Endpoint naming'
   applyTo: 'src/TodoApi/Program.cs'
   ---
   - Every new endpoint calls `.WithName("...")` with a PascalCase name, for example `.WithName("GetTodoCount")`.
   ```

2. Ask Copilot in agent mode: *"Add `GET /todos/count` that returns the number of todos, with a test."* **Expected:** the new endpoint ends with `.WithName(...)`, and a test is added because of `copilot-instructions.md`.
3. Change `applyTo` to `'src/**/*.css'` and ask for another endpoint in a new chat. **Expected:** no `.WithName`, because the glob no longer matches `Program.cs`.
4. Remove `applyTo`, add `description: 'Naming rules. Use when adding HTTP endpoints.'`, and try again. **Expected:** the rule usually comes back, now loaded on demand.
5. Run `copilot` in the folder and type `/instructions`. **Expected:** your new file is listed next to the starter repo's files. Run `dotnet test` at the end to make sure everything still passes.

## 🧠 Quiz

**1. What's the difference between an `.instructions.md` file with `applyTo` and one with only a `description`?**

<details><summary>Show answer</summary>

`applyTo` applies it automatically when the agent works on matching files. A `description`-only file is loaded on demand when the task matches (VS Code). With neither, you have to attach it manually.

</details>

**2. `copilot-instructions.md` says "use `DateTime.UtcNow`", and `tests.instructions.md` says "never use real clocks". Which one wins when writing a test?**

<details><summary>Show answer</summary>

You can't rely on either. Both files apply, and when repo-wide and path-specific rules conflict the choice is non-deterministic. Remove the conflict.

</details>

**3. You maintain a monorepo where `services/billing/` needs its own build commands, and your team uses both Copilot and Kiro. Which file do you add, and what VS Code setting might you need?**

<details><summary>Show answer</summary>

A nested `services/billing/AGENTS.md`, which both Copilot and Kiro read. In VS Code, turn on `chat.useNestedAgentsMdFiles`, which is off by default.

</details>

**4. Where do you put personal instructions so they apply in the Copilot CLI on every repo?**

<details><summary>Show answer</summary>

`~/.copilot/copilot-instructions.md` (or `~/.copilot/instructions/` for targeted files). On Windows that's under `%USERPROFILE%\.copilot\`. `COPILOT_HOME` can move the folder.

</details>

**5. Your team has a dozen `.prompt.md` files and is moving to the Copilot harness on the Agent Host. What should you do with them?**

<details><summary>Show answer</summary>

Migrate them to skills. Prompt files are deprecated for the Agent Host and aren't loaded there, and they don't work in the Copilot CLI or on GitHub.com either.

</details>

## ✅ What you've learned

- `.github/copilot-instructions.md` holds short, always-on rules for the whole repo.
- `*.instructions.md` files use `applyTo` for path-specific rules and `description` for on-demand rules; `name` and `excludeAgent` fine-tune them.
- `AGENTS.md` works across tools (nearest one wins, nested ones need a setting in VS Code); Claude Code uses `CLAUDE.md` and `.claude/rules` with `paths:`; `GEMINI.md` works in the cloud agent and CLI.
- User-level files live in `~/.copilot/` for the Copilot harness and CLI, in profile storage for Local, and org instructions live in GitHub org settings.
- Instruction sources are additive, so avoid conflicts instead of relying on precedence.
- `/init` and `/create-instructions` generate files, and prompt files are giving way to skills.

## 🔗 References

- [VS Code custom instructions](https://code.visualstudio.com/docs/copilot/customization/custom-instructions): file types, frontmatter, settings, user-level locations and `/init`
- [VS Code customization overview](https://code.visualstudio.com/docs/copilot/customization/overview): discovery, parent-repository setting and the Agent Customizations editor
- [VS Code prompt files](https://code.visualstudio.com/docs/copilot/customization/prompt-files): prompt file format and its deprecation for the Agent Host
- [VS Code settings](https://code.visualstudio.com/docs/configure/settings): user settings folders on each OS
- [Add repository instructions (GitHub)](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/add-custom-instructions/add-repository-instructions): `AGENTS.md` precedence, `excludeAgent`, code review and personal/repo/org order
- [Add custom instructions in Copilot CLI](https://docs.github.com/en/copilot/how-tos/copilot-cli/customize-copilot/add-custom-instructions): CLI locations, `@` imports and how files combine
- [Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): `/instructions`, `COPILOT_CUSTOM_INSTRUCTIONS_DIRS`, `COPILOT_HOME`
- [Custom instructions support](https://docs.github.com/en/copilot/reference/custom-instructions-support): which Copilot surfaces read which files
- [Add personal instructions](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/add-custom-instructions/add-personal-instructions): personal instructions on GitHub.com
- [Add organization instructions](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/add-custom-instructions/add-organization-instructions): org-wide instructions in GitHub settings
- [Copilot customization cheat sheet](https://docs.github.com/en/copilot/reference/customization-cheat-sheet): feature support across Copilot surfaces
- [AGENTS.md](https://agents.md): the open format for agent instructions

## 🌟 The takeaway

> Twenty well-chosen lines of instructions save you from repeating yourself in every chat, so each answer starts from your conventions instead of from zero.

---

[⬅️ Previous](01-how-ai-coding-agents-work.md) · [🏠 Contents](../README.md) · [Next ➡️](03-kiro-steering.md)
