# Chapter 03: Kiro steering files

> **Level:** 🟢 Beginner · **Time:** ~35 min · **Applies to:** Kiro (IDE, CLI, Web, Mobile) · GitHub Copilot and Claude Code for comparison
>
> **Prerequisites:** [Chapter 02](02-instruction-files.md)
>
> **Stage:** 🟡 Practitioner ([stage guide](../stages/practitioner/README.md))

In the last chapter you taught Copilot about your repo with instruction files. Kiro has the same idea under a different name: **steering**. Same goal, slightly different knobs, and one very handy extra (live file references).

## 🎯 What you will learn

- You will be able to explain what a [steering](../appendices/b-glossary.md#steering) file is and where Kiro looks for it.
- You will be able to write front matter for all four [inclusion modes](../appendices/b-glossary.md#inclusion-mode): `always`, `fileMatch`, `auto` and `manual`.
- You will be able to pull a live file into steering with `#[[file:...]]`.
- You will be able to map every Copilot instruction feature to its Kiro equivalent, side by side.
- You will be able to spot the known conflicts (Kiro CLI modes, custom agents) and check what is really loaded.

## 💡 Why it's important

Without steering, every Kiro chat starts cold. You type "we use xUnit, not NUnit" for the fifth time this week, and Kiro still suggests `[TestMethod]`. With steering, that rule lives in `.kiro/steering/tech.md`, gets committed with the code, and every teammate's Kiro reads it on every request.

The inclusion modes matter just as much. A 50-line testing guide that loads on *every* request wastes [context window](../appendices/b-glossary.md#context-window) space when you are only editing a README. Load it only for test files, and you get the same benefit at a fraction of the cost.

## 📖 Content

### What it is

A steering file is a plain Markdown file with an optional YAML [frontmatter](../appendices/b-glossary.md#frontmatter) block on top. Kiro adds its contents to the agent's context according to the file's inclusion mode.

Kiro's docs describe three **foundation files** that most projects start with:

| File | Holds | Example from the starter repo |
|---|---|---|
| `product.md` | What the product is, who it is for, goals and non-goals | "Non-goals: authentication, persistence to a real database, a UI." |
| `tech.md` | Stack, commands, technical rules | "Test: `dotnet test` (always run before saying a task is done)" |
| `structure.md` | Folder layout, where new code goes | "New endpoints go in `Program.cs` under the `/todos` `MapGroup`." |

The docs say foundation files are "included in every interaction by default". In the IDE you can generate them: **Kiro panel → Steering → Generate Steering Docs**, or **+ → Foundation steering files**. In the CLI you create them by hand.

### Where it lives

| Scope | Windows | macOS / Linux | Read by |
|---|---|---|---|
| Workspace (commit it) | `<repo>\.kiro\steering\*.md` | `<repo>/.kiro/steering/*.md` | IDE, CLI, Web, Mobile |
| Global (just you) | `%USERPROFILE%\.kiro\steering\*.md` (inferred, see below) | `~/.kiro/steering/*.md` | IDE, CLI |
| AGENTS.md | repo root, any subfolder, or the global steering folder | same | Kiro (see "AGENTS.md in Kiro" below) |
| Kiro Web personal steering | **Settings > Steering** after a Configuration Sync upload | same | Web |

> ⚠️ **Watch out:** Kiro's docs only ever write `~/.kiro`. On Windows, `%USERPROFILE%\.kiro` is the natural reading of `~`, but at the time of writing it isn't spelled out in the docs, so check where your Kiro install actually created its `.kiro` folder.

A few more location facts:

- **`KIRO_HOME`**: set this environment variable to move the whole `~/.kiro` folder (agents, skills, steering, settings, sessions) somewhere else.
- **Precedence:** global and workspace steering are merged. When they conflict, **workspace instructions win**.
- **Team steering:** Kiro's suggested way to roll out company-wide rules is to push files into `~/.kiro/steering` with MDM or Group Policy.
- **Web and Mobile** read the repo's `.kiro/` only, never your global `~/.kiro`. Mobile reads steering and skills and nothing else.

### The four inclusion modes

Front matter is YAML and **must be the very first thing in the file**. Not even a blank line may come before the opening `---`.

| Mode | Front matter | Loaded when | Manual trigger |
|---|---|---|---|
| `always` (default) | `inclusion: always` | Every interaction | — |
| `fileMatch` | `inclusion: fileMatch` + `fileMatchPattern` | The agent is working on a file that matches | — |
| `auto` | `inclusion: auto` + `name` + `description` | Your request matches the `description` | `/name` |
| `manual` | `inclusion: manual` | Only when you ask for it | `#name` or `/name` |

The front matter for each mode:

```yaml
---
inclusion: always            # the default
---
```

```yaml
---
inclusion: fileMatch
fileMatchPattern: "components/**/*.tsx"                 # a single glob as a string...
# fileMatchPattern: ["**/*.ts", "**/*.tsx", "**/tsconfig.*.json"]   # ...or an array
---
```

```yaml
---
inclusion: auto
name: api-design             # required for auto
description: REST API design patterns. Use when creating or modifying API endpoints.   # required for auto
---
```

```yaml
---
inclusion: manual            # use via #file-name in chat; also appears as /file-name
---
```

`auto` works just like [skills](04-agent-skills.md): Kiro compares your request with the `description` and pulls the file in when it fits. That makes the description the most important line in the file. Say *what* it covers and *when* to use it.

`manual` is also the replacement for the old IDE "manual hooks": a steering file with `inclusion: manual` runs as a `/<filename>` slash command.

This flowchart shows how Kiro decides, file by file:

```mermaid
flowchart TD
    A[Steering file] --> B{inclusion?}
    B -->|always / not set| L[Load every time]
    B -->|fileMatch| C{Working on a file that<br/>matches fileMatchPattern?}
    C -->|yes| L
    C -->|no| S[Skip]
    B -->|auto| D{Request matches<br/>description?}
    D -->|yes| L
    D -->|no| E{User typed /name?}
    E -->|yes| L
    E -->|no| S
    B -->|manual| F{User typed #name<br/>or /name?}
    F -->|yes| L
    F -->|no| S
```

### Live file references

Steering can point at a real file with `#[[file:<relative_file_name>]]`, for example `#[[file:api/openapi.yaml]]`. Kiro reads the current contents of that file, so the steering never goes stale when the code changes. The starter repo's `api-design.md` uses this to show the agent the current endpoints:

```markdown
The current endpoints are defined here: #[[file:src/TodoApi/Program.cs]]
```

> 💡 **Tip:** Live references are great for OpenAPI specs, schema files and small "source of truth" files. Pointing at a 3,000-line file costs the same context as pasting it in, so keep the targets small.

### AGENTS.md in Kiro

Kiro also reads [AGENTS.md](https://agents.md), the cross-tool instruction file you met in chapter 02:

- It is **always included**. Inclusion modes are not supported in AGENTS.md.
- Kiro reads it from `~/.kiro/steering/`, the workspace root, **and subdirectories** such as `services/api/AGENTS.md` (subdirectory support arrived in IDE 1.0.309).

That makes AGENTS.md the one file that Copilot and Kiro both pick up without any copying. Put the shared basics there (commands, boundaries) and keep tool-specific details in steering or instruction files.

### Using it in a single repo

The starter repo ships one steering file per mode, so you can see all of them working:

```text
examples/starter-repo/.kiro/steering/
├── product.md            inclusion: always
├── tech.md               inclusion: always
├── structure.md          inclusion: always
├── testing.md            inclusion: fileMatch  (array pattern)
├── api-design.md         inclusion: auto       (with #[[file:src/TodoApi/Program.cs]])
└── release-checklist.md  inclusion: manual
```

Commit the whole `.kiro/steering/` folder. Personal preferences ("explain things to me like I'm new to ASP.NET") belong in your global `~/.kiro/steering/` instead.

### Using it in a VS Code workspace

Kiro IDE supports multi-root workspaces (File → Add Folder to Workspace). The steering rules are:

- Files from every root's `.kiro/steering` are shown in one list, labelled by root.
- `always` files load no matter which root you are working in.
- `fileMatch` files load only when the agent is working on a matching file **in the same root**.
- When you create a new steering file, the IDE asks which root to save it in.

The Kiro CLI has no multi-root concept. It resolves `.kiro/` from the current directory, so `cd` into the repo you mean before starting `kiro-cli`. Chapter 11 compares this with Copilot's multi-root behaviour.

### Sharing it across repos

From lightest to most governed:

1. **Global steering** in `~/.kiro/steering/`: follows you into every repo on your machine.
2. **A shared ai-config repo plus a sync script**: copies `.kiro/**` into many repos. See [sync-ai-config.cs](../examples/sharing/sync-ai-config.cs); chapter 11 walks through it.
3. **Configuration Sync** (Kiro Web → **Settings > Sync**): uploads one top-level folder of `~/.kiro` at a time, such as `steering/`. It is one-way (local → cloud) and an update replaces files instead of merging them. Turn on **Apply your cloud configuration to local sessions** and new IDE and CLI sessions load your cloud steering without writing files locally.
4. **Team steering via MDM or Group Policy** into `~/.kiro/steering`.

Kiro Web adds one more source: PR review comments from the task creator become "learnings".

### Worked examples

**Example 1: `fileMatch` with an array.** Kiro and Copilot side by side for the same testing rules.

| Kiro: [testing.md](../examples/starter-repo/.kiro/steering/testing.md) | Copilot: [tests.instructions.md](../examples/starter-repo/.github/instructions/tests.instructions.md) |
|---|---|
| `inclusion: fileMatch` | (implied by `applyTo`) |
| `fileMatchPattern: ["tests/**/*.cs", "**/*Tests.cs"]` | `applyTo: 'tests/**/*.cs'` |
| An array of globs | One string; comma-separate multiple globs |

```markdown
---
inclusion: fileMatch
fileMatchPattern: ["tests/**/*.cs", "**/*Tests.cs"]
---

# Testing standards

Loaded only when Kiro is working on test files.

- Integration tests use `WebApplicationFactory<Program>` through `IClassFixture<>`.
- One behaviour per test, named `Method_Condition_ExpectedResult`.
- Use `[Theory]` + `[InlineData]` for input variations.
- Never use real clocks or `Thread.Sleep`; inject `TimeProvider` and use `FakeTimeProvider`.
```

**Example 2: `auto` plus a live file reference.** [api-design.md](../examples/starter-repo/.kiro/steering/api-design.md) loads when you ask for anything endpoint-related, or when you type `/api-design`:

```markdown
---
inclusion: auto
name: api-design
description: REST API design rules. Use when adding or changing HTTP endpoints, routes, status codes or request/response models.
---

# API design

Kiro loads this automatically when a request matches the description, or you can run it with `/api-design`.

- Routes are plural nouns: `/todos`, `/todos/{id}`. Non-CRUD actions use a sub-resource: `PUT /todos/{id}/complete`.
- `201 Created` + `Location` header for creates, `204` for deletes, `404` for unknown ids, `400` + ValidationProblem for bad input.
- Never break an existing route.
- Dates are ISO 8601 UTC (`DateTimeOffset`).

The current endpoints are defined here: #[[file:src/TodoApi/Program.cs]]
```

Copilot's twin is [api-design.instructions.md](../examples/starter-repo/.github/instructions/api-design.instructions.md), which has a `description` and **no** `applyTo`, so Copilot also loads it on demand.

**Example 3: `manual` for a checklist.** [release-checklist.md](../examples/starter-repo/.kiro/steering/release-checklist.md) only loads when you type `#release-checklist` or `/release-checklist`. A release checklist is perfect for this: important, but useless on the other 99% of requests.

**Example 4: the course dogfoods it.** This very course has a steering file, [chapter-style.md](../.kiro/steering/chapter-style.md), with `fileMatchPattern: ["chapters/**/*.md", "appendices/**/*.md", "README.md"]`. When Kiro edits a chapter, it gets the style rules. When it edits a C# tool, it doesn't.

### Copilot instructions ↔ Kiro steering

Here is the full mapping. The Claude Code column shows the Claude formats as VS Code documents them; a dash means the docs this course relies on don't cover it.

| You want… | GitHub Copilot | Kiro | Claude Code |
|---|---|---|---|
| Always-on repo rules | `.github/copilot-instructions.md` | `inclusion: always` (product/tech/structure) | `CLAUDE.md` |
| Cross-tool file | `AGENTS.md` (setting `chat.useAgentsMdFile`) | `AGENTS.md` (always included) | — |
| Rules for some files only | `applyTo: '**/*.cs'` | `inclusion: fileMatch` + `fileMatchPattern` | `.claude/rules/*.md` with `paths:` |
| Loaded when the task matches | `description`, no `applyTo` | `inclusion: auto` + `name` + `description` | — |
| Only when you ask | no `applyTo`, no `description` (manual attach) | `inclusion: manual` (`#name`, `/name`) | — |
| Pull in another file | Markdown link to the file | `#[[file:path]]` | — |
| Personal, all repos | `~/.copilot/copilot-instructions.md` (Agent Host / CLI) | `~/.kiro/steering/` | `~/.claude/CLAUDE.md` |
| Conflicts | Additive, no guaranteed order | Workspace beats global | — |

> 💡 **Tip:** The mapping is close enough that you can keep the *content* identical and only change the front matter. That's exactly what the starter repo does for testing and API design.

### Known conflicts (and how to check)

Kiro's own docs disagree in two places. Here's what they say and how to see the truth on your machine.

**1. Inclusion modes in the Kiro CLI.**

- The steering page says: "On Kiro CLI, inclusion modes are not currently supported. All steering files … are loaded automatically."
- The CLI 3.0 new-features page says `always`, `fileMatch`, `manual` and `auto` are supported, but that `auto` "is determined by the engine … not directly configurable in file front matter".

So on the default CLI engine (V2), assume **every steering file loads every time**. The V3 engine (`kiro-cli --v3`) may honour the modes. Either way, check with:

```text
/context show
```

inside a `kiro-cli chat` session. It lists what is actually loaded.

**2. Custom agents and steering.**

- The steering page says custom agents do **not** include steering automatically, and you should add it as a resource.
- The configuration reference says custom agents **inherit** the default resources (steering, skills, AGENTS.md) unless `chat.disableInheritingDefaultResources` is `true` (default `false`). Built-in agents always inherit.

There is an open issue about this ([kirodotdev/Kiro#11515](https://github.com/kirodotdev/Kiro/issues/11515)). The safe choice is to list steering explicitly, as the starter repo's planner, implementer, reviewer, security-reviewer and feature-builder agents do. Here's the block from [planner.json](../examples/starter-repo/.kiro/agents/planner.json):

```json
"resources": [
  "file://AGENTS.md",
  "file://.kiro/steering/**/*.md"
]
```

Chapter 06 covers custom agents in full.

### When to use it (and when not to)

| Use steering for… | Use something else for… |
|---|---|
| Facts the agent needs on most requests (stack, commands, layout) → `always` | A multi-step procedure with scripts → a [skill](04-agent-skills.md) |
| Rules for one kind of file → `fileMatch` | "This must *always* happen, no exceptions" → a [hook](07-hooks.md) |
| A topic that comes up now and then → `auto` | A different tool set or persona → a [custom agent](06-custom-agents.md) |
| Checklists you pull in on purpose → `manual` | Live data from outside the repo → an [MCP server](08-mcp-servers.md) |

Chapter 05 turns this table into a full decision flowchart.

### Common pitfalls

- **A typo in a front matter key.** This one is easy to miss. The author's own global `Evergreening.md` had `descroption:` instead of `description:`. With `inclusion: always` that was harmless, because the description isn't used. With `inclusion: auto` the file would never have loaded, silently. Proofread the keys: `inclusion`, `fileMatchPattern`, `name`, `description`.
- **Something before the front matter.** The docs say front matter must be the first content in the file, with no blank lines before `---`. If anything comes first, don't expect your inclusion mode to apply.
- **Too many `always` files.** Each one costs context on every request. If a file only matters for tests, make it `fileMatch`.
- **A vague `auto` description.** "Misc rules" never matches anything. Say what and when: "Use when adding or changing HTTP endpoints…".
- **Assuming the CLI honours modes.** On the V2 engine it may load everything. Run `/context show`.
- **Custom agents without steering.** Add `file://.kiro/steering/**/*.md` to `resources` so you don't depend on which doc is right.
- **`fileMatch` across roots.** In a multi-root workspace, a `fileMatch` file in root A doesn't fire for files in root B.

## 🛠️ Try it yourself

Use your copy of the starter repo from chapter 00.

1. **Open it in Kiro IDE** and open the Steering section of the Kiro panel. You should see six files: three `always`, one each of `fileMatch`, `auto` and `manual`.
2. **Trigger `auto`.** Ask: *"Add a `DELETE /todos/{id}` endpoint."* Expected: the answer uses `204 No Content` and `404` for unknown ids, straight from `api-design.md`.
3. **Trigger `manual`.** Type `#release-checklist` and ask *"Are we ready to release?"* Expected: Kiro walks through the five checklist steps and doesn't offer to tag or push.
4. **Break `auto` on purpose.** Rename `description:` to `descroption:` in `api-design.md`, start a new chat, repeat step 2. Note whether the API rules still show up, then fix the typo.
5. **Check the CLI.** From the repo root run `kiro-cli chat`, then `/context show`. Expected: a list of loaded context. Compare it with the IDE. Do all six steering files appear, even the `manual` one?
6. **Write your own.** Create `.kiro/steering/logging.md` with `inclusion: fileMatch` and `fileMatchPattern: "src/**/*.cs"`, containing one rule ("log with `ILogger<T>`, never `Console.WriteLine`"). Ask Kiro to add logging to `Program.cs` and check it follows the rule.

## 🧠 Quiz

**1. Which inclusion mode is the default, and what does it do?**

<details><summary>Show answer</summary>

`always`. The file is included in every interaction, so it suits product, tech and structure facts.

</details>

**2. You write a steering file with `inclusion: auto`. Which two other keys must it have?**

<details><summary>Show answer</summary>

`name` and `description`. The description is what Kiro matches your request against, and `name` becomes the `/name` slash command.

</details>

**3. Your global `~/.kiro/steering/style.md` says "use tabs" and the repo's `.kiro/steering/tech.md` says "use four spaces". What does Kiro do?**

<details><summary>Show answer</summary>

The workspace rule wins: four spaces. Global and workspace steering are merged, but on a conflict Kiro's docs say workspace instructions win.

</details>

**4. You want your team's database conventions to apply only when Kiro edits files under `src/Data/`. Which mode and key do you use, and what is the Copilot equivalent?**

<details><summary>Show answer</summary>

`inclusion: fileMatch` with `fileMatchPattern: "src/Data/**"`. In Copilot you'd use a `.github/instructions/*.instructions.md` file with `applyTo: 'src/Data/**'`.

</details>

**5. A teammate says "the Kiro CLI ignores my `manual` steering file and loads it anyway." Are they right, and how would you check?**

<details><summary>Show answer</summary>

Possibly. The steering page says the CLI doesn't support inclusion modes and loads every file, while the CLI 3.0 page says the modes are supported. Run `/context show` in the session to see what is actually loaded.

</details>

## ✅ What you've learned

- A steering file is Markdown plus optional front matter, stored in `.kiro/steering/` (repo) or `~/.kiro/steering/` (you), and the workspace wins on a conflict.
- The four inclusion modes are `always` (default), `fileMatch` (string or array pattern), `auto` (needs `name` + `description`, becomes `/name`) and `manual` (`#name` or `/name`), and front matter must come first.
- `#[[file:path]]` pulls a live file into steering so it never goes stale.
- Every Copilot instruction feature has a Kiro twin: `copilot-instructions.md` ↔ `always`, `applyTo` ↔ `fileMatch`, description-only ↔ `auto`, manual attach ↔ `manual`, and AGENTS.md works in both.
- The docs conflict on CLI modes and custom-agent inheritance, so you check with `/context show` and list steering in agent `resources`.

## 🔗 References

- [Kiro: Steering](https://kiro.dev/docs/steering/): locations, foundation files, inclusion modes, file references, AGENTS.md, multi-root rules
- [Kiro: Configuration](https://kiro.dev/docs/configuration/): global vs project paths, merge rules, `KIRO_HOME`
- [Kiro CLI 3.0 new features](https://kiro.dev/docs/cli/v3/new-features/): steering modes on the V3 engine
- [Kiro: Custom agent configuration reference](https://kiro.dev/docs/custom-agents/configuration-reference/): `resources` and default-resource inheritance
- [Kiro: Configuration Sync](https://kiro.dev/docs/web/cloud-configuration/): uploading `~/.kiro/steering` to Kiro Web
- [Kiro: Multi-root workspaces](https://kiro.dev/docs/ide/editor/multi-root-workspaces/): how steering behaves across roots
- [Kiro issue #11515](https://github.com/kirodotdev/Kiro/issues/11515): open issue on custom agents and steering
- [AGENTS.md](https://agents.md): the cross-tool instruction file format
- [VS Code: Custom instructions](https://code.visualstudio.com/docs/copilot/customization/custom-instructions): the Copilot side of the mapping table, including the Claude formats

## 🌟 The takeaway

> Steering turns "the thing I keep telling Kiro" into a file your whole team shares, and inclusion modes make sure it only costs context when it actually helps.

---

[⬅️ Previous](02-instruction-files.md) · [🏠 Contents](../README.md) · [Next ➡️](04-agent-skills.md)
