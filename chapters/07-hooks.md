# Chapter 07: Hooks

> **Level:** 🟡 Intermediate · **Time:** ~45 min · **Applies to:** GitHub Copilot (CLI, cloud agent, VS Code) · Kiro · Claude Code (partial)
>
> **Prerequisites:** [Chapter 01](01-how-ai-coding-agents-work.md), [Chapter 06](06-custom-agents.md)
>
> **Stage:** 🟠 Advanced ([stage guide](../stages/advanced/README.md))

Instructions *ask* the agent to behave. Hooks *make sure* it does. In this chapter you'll wire a C# guard script into Copilot and Kiro so that `rm -rf` never runs, whatever the model decides.

## 🎯 What you will learn

- You will be able to explain what a hook is and why it is deterministic when instructions aren't.
- You will be able to write hook files in the Copilot format, the VS Code Local format and the Kiro format.
- You will be able to block a tool call with exit code 2 and force another turn with `decision: block`.
- You will be able to build, test and speed up a hook script in C# (and Python).
- You will be able to judge the security risk of hooks in a repo you didn't write.

## 💡 Why it's important

Before: your AGENTS.md says "never force push". On a long, tired session the agent runs `git push --force` anyway, because instructions are just text in the [context window](../appendices/b-glossary.md#context-window). After: a `PreToolUse` hook runs [guard.cs](../examples/starter-repo/scripts/hooks/guard.cs) before every shell command. It sees `push --force`, exits with code 2, and the command never runs. The model gets the reason back and picks a safer path.

## 📖 Content

### What it is

A [hook](../appendices/b-glossary.md#hook) is a command (or, in some tools, a prompt) that the agent harness runs automatically at a fixed point in the [agent loop](../appendices/b-glossary.md#agent-loop). The harness passes the event as JSON on stdin, then reads your exit code and stdout. The model doesn't choose whether a hook runs, which is why hooks are the tool for "must happen every time".

```mermaid
flowchart LR
  U[You type a prompt] --> H1([UserPromptSubmit]) --> M[Model plans]
  M --> H2([PreToolUse]) -->|allow| T[Tool runs] --> H3([PostToolUse]) --> M
  H2 -->|exit 2 = deny| M
  M -->|wants to finish| H4([Stop]) -->|decision: block| M
  H4 -->|ok| D[Turn ends]
```

There are three file formats you need to know:

| Format | Used by | Event names | Version field |
|---|---|---|---|
| Copilot | Copilot CLI, cloud agent, VS Code "Copilot" harness (Agent Host) | camelCase (`preToolUse`) | `"version": 1` |
| VS Code Local (Preview) | VS Code's built-in "Local" harness | PascalCase (`PreToolUse`) | none |
| Kiro | Kiro IDE and CLI | PascalCase (`PreToolUse`) | `"version": "v1"` |

### Where it lives

| Scope | Tool | Windows | macOS / Linux |
|---|---|---|---|
| Repo | Copilot | `.github\hooks\*.json` | `.github/hooks/*.json` |
| Repo | Copilot CLI (inline) | `.github\copilot\settings.json`, `.claude\settings.json` | `.github/copilot/settings.json`, `.claude/settings.json` |
| Repo | Kiro | `.kiro\hooks\*.json` | `.kiro/hooks/*.json` |
| User | Copilot | `%USERPROFILE%\.copilot\hooks\` | `~/.copilot/hooks/` |
| User | Kiro | `%USERPROFILE%\.kiro\hooks\` (inferred) | `~/.kiro/hooks/` |
| Policy | Copilot CLI | `C:\ProgramData\GitHub\Copilot\policy.d\*.json` or registry `HKLM\Software\Policies\GitHub\Copilot` | `/etc/github-copilot/policy.d/*.json` (root-owned) |
| Agent | Copilot (VS Code Local, Preview) | `hooks:` in an `.agent.md` | same |

Copilot CLI loads *all* of them, in the order policy → user → project → plugins, and runs every one. Kiro merges hooks from all scopes. The cloud agent only reads `.github/hooks/*.json` from the cloned repo.

### The Copilot format (CLI, cloud agent, Agent Host)

This is the starter repo's [.github/hooks/guardrails.json](../examples/starter-repo/.github/hooks/guardrails.json):

```json
{
  "version": 1,
  "hooks": {
    "preToolUse": [
      {
        "type": "command",
        "matcher": "bash|powershell",
        "bash": "dotnet run --file scripts/hooks/guard.cs",
        "powershell": "dotnet run --file scripts/hooks/guard.cs",
        "cwd": ".",
        "timeoutSec": 30
      }
    ],
    "postToolUse": [
      {
        "type": "command",
        "matcher": "edit|create",
        "bash": "dotnet format whitespace . --folder --verbosity quiet",
        "powershell": "dotnet format whitespace . --folder --verbosity quiet",
        "cwd": ".",
        "timeoutSec": 60
      }
    ]
  }
}
```

- **Entry types:** `command` (`bash`, `powershell`, `command` as a fallback, `cwd`, `env`, `timeoutSec` default 30), `http` (`url`, `headers`, `allowedEnvVars`) and `prompt` (only for `sessionStart` in the interactive CLI).
- **Events:** `sessionStart`, `sessionEnd`, `userPromptSubmitted`, `userPromptTransformed`, `preToolUse`, `postToolUse`, `postToolUseFailure`, `permissionRequest` (CLI), `agentStop`, `subagentStart`, `subagentStop`, `errorOccurred`, `preCompact`, `notification` (CLI).
- **Tool names for matchers (CLI):** `bash`, `powershell`, `view`, `create`, `edit`, `glob`, `grep`, `web_fetch`, `ask_user`, `task`.
- **stdin:** always `sessionId`, `timestamp` (ms) and `cwd`. `preToolUse` adds `toolName` and `toolArgs`; `postToolUse` adds `toolResult`; `agentStop` adds `transcriptPath`, `stopReason` and `stop_hook_active`.

**Decisions.** A `preToolUse` hook can print `{"permissionDecision":"deny","permissionDecisionReason":"..."}` (`allow`, `deny` or `ask`; a reason is required for deny). Any hook's `deny` wins.

| What happens | Result |
|---|---|
| Exit 2, or the hook crashes | **Deny** (fail-closed) |
| The hook times out | **Allow** (fail-open) |
| `agentStop` prints `{"decision":"block","reason":"..."}` | The reason becomes the next prompt; the agent keeps going |
| 8 consecutive blocks | The runaway guard ends the loop |

Put `"disableAllHooks": true` at the top level of a hook file to switch them off. The cloud agent runs on Linux, honours only `bash`/`command`, uses `/workspace` as cwd and treats `ask` as deny.

> ⚠️ **Watch out:** timeouts fail **open**. A guard that's too slow doesn't protect you; the tool just runs.

### The VS Code Local format (Preview)

The Local harness has its own shape. It still maps Copilot-format files, but the payloads follow the Local schema.

| | Copilot format | VS Code Local |
|---|---|---|
| Event names | camelCase | PascalCase: `SessionStart`, `UserPromptSubmit`, `PreToolUse`, `PostToolUse`, `PreCompact`, `SubagentStart`, `SubagentStop`, `Stop` |
| `version` | `1` | none |
| Command fields | `bash`, `powershell` | `command`, plus `windows`, `linux`, `osx`; `timeout`, `env` |
| Deny output | `permissionDecision` | `{"hookSpecificOutput":{"hookEventName":"PreToolUse","permissionDecision":"deny","permissionDecisionReason":"..."}}` |
| Conflicts | any deny wins | most restrictive wins: deny > ask > allow |

Settings and tools: `chat.useHooks` (master switch, default on), `chat.hookFilesLocations` (e.g. `{ "custom/hooks": true }`), and `chat.useClaudeHooks` (default off) to read `.claude/settings.json` hooks, where matchers are ignored. Hooks need **Workspace Trust**. Use `/hooks`, `/create-hook` or **Chat: Configure Hooks**, and read logs in Output → "GitHub Copilot Chat Hooks".

### The Kiro format

This is the starter repo's [.kiro/hooks/guardrails.json](../examples/starter-repo/.kiro/hooks/guardrails.json) (the optional `description` fields are trimmed here):

```json
{
  "version": "v1",
  "hooks": [
    {
      "name": "Block destructive shell commands",
      "trigger": "PreToolUse",
      "matcher": "shell|execute_bash",
      "action": { "type": "command", "command": "dotnet run --file scripts/hooks/guard.cs" },
      "timeout": 60
    },
    {
      "name": "Format C# files the agent saves",
      "trigger": "PostFileSave",
      "matcher": "\\.cs$",
      "action": { "type": "command", "command": "dotnet format whitespace . --folder --include {{filePath}}" }
    },
    {
      "name": "Run tests before finishing",
      "trigger": "Stop",
      "action": { "type": "agent", "prompt": "If you changed any C# code in this turn, run `dotnet test` and fix any failures before you finish. If you changed no code, do nothing." }
    }
  ]
}
```

- `version` must be `"v1"`. `trigger` is PascalCase. `timeout` is in seconds (default 60; `0` disables it). `enabled` defaults to `true`.
- `action.type` is `command` (runs a shell command, free) or `agent` (adds a `prompt`, **costs credits**).
- `{{filePath}}` is available for file triggers.
- The [matcher](../appendices/b-glossary.md#matcher) is a regex; omit it to always match. Tool names can be canonical (`execute_bash`, `fs_write`) or aliases (`shell`, `write`), which is why the guard matches `shell|execute_bash`. MCP tools look like `@postgres/query`.

| Trigger | IDE | CLI | Can block? | Matcher matches |
|---|---|---|---|---|
| UserPromptSubmit | ✓ | ✓ | Yes | prompt text |
| PreToolUse | ✓ | ✓ | Yes | tool name |
| PostToolUse | ✓ | ✓ | No | tool name |
| Stop | ✓ | ✓ | via `decision: block` | — |
| SessionStart | ✓ | see note | No | — |
| PostFileCreate / PostFileSave / PostFileDelete | ✓ | — | No | file path |
| PreTaskExec / PostTaskExec | ✓ | — | Pre only | — |

**Exit codes (IDE 1.0 / CLI V3):** `0` = success (stdout is added to context for `SessionStart` and `UserPromptSubmit`); `2` = block (`PreToolUse`, `UserPromptSubmit`, `PreTaskExec`), with stderr returned to the agent; anything else = a warning, and execution continues. A `Stop` hook can print `{"decision":"block","reason":"You haven't run the tests yet."}` to send the reason back as a new user message. (The CLI tab of the hook actions page still describes the legacy 2.x embedded format, with a 30-second default and `timeout_ms`; ignore it for `.kiro/hooks/*.json` files.)

The stdin JSON uses snake_case, e.g. `{"hook_event_name":"preToolUse","cwd":"/path","session_id":"abc123","tool_name":"read","tool_input":{...}}`.

> ⚠️ **Watch out:** the Kiro docs disagree about `SessionStart` in the CLI. Two pages say it's IDE-only (the CLI equivalent being `agentSpawn`), while the CLI 3.0 migration page maps `agentSpawn` → `SessionStart`. Run `/hooks` in your CLI session to see what's active.

Other Kiro details: file triggers fire **only for changes the agent makes**, never for your manual edits. In a multi-root workspace, file hooks only fire for files in the same root. Web support for hooks is unclear in the docs, so don't rely on it yet. Old IDE `.kiro.hook` files upgrade through the badge in the Agent Hooks panel; old CLI hooks embedded in agent JSON migrate with `kiro-cli agent migrate`.

### All three side by side

| | Copilot | VS Code Local | Kiro |
|---|---|---|---|
| Block a tool | exit 2 or `permissionDecision: deny` | `hookSpecificOutput` deny | exit 2 (reason on stderr) |
| Keep the agent going | `agentStop` + `decision: block` | `Stop` | `Stop` + `decision: block` |
| Run on file save | `postToolUse` matching `edit\|create` | `PostToolUse` | `PostFileSave` + `{{filePath}}` |
| Prompt-type hook | `prompt` (sessionStart only) | — | `agent` action (costs credits) |
| Default timeout | 30 s | not documented here | 60 s |

### Using it in a single repo

Commit `.github/hooks/` and `.kiro/hooks/` together with the scripts they call (the starter repo keeps them in `scripts/hooks/`). Use relative paths and `cwd: "."` so the hooks work on every clone.

### Using it in a VS Code workspace

By default VS Code only discovers customizations inside your open workspace folders (the exact per-folder merge rules aren't documented), and `chat.hookFilesLocations` adds shared folders. In the Kiro IDE, each root's `.kiro/hooks/` loads, and new hooks ask which root to save in. See [Chapter 11](11-where-files-live-and-sharing.md).

### Sharing it across repos

User-level folders (`~/.copilot/hooks/`, `~/.kiro/hooks/`) apply everywhere you work. For organisation-wide guardrails, Copilot CLI's root-owned `policy.d` folder is the strongest option because users can't edit it. The sync script in [Chapter 11](11-where-files-live-and-sharing.md) copies `.github/**` and `.kiro/**` into many repos.

### Worked examples

**1. The guard script (C#).** [guard.cs](../examples/starter-repo/scripts/hooks/guard.cs) is a .NET 10 [file-based app](../appendices/b-glossary.md#file-based-app). Its core, abridged:

```csharp
(string Pattern, string Reason)[] rules =
[
    (@"\brm\s+-[a-z]*(rf|fr)[a-z]*\b", "recursive force delete (rm -rf)"),
    (@"\bgit\s+push\b.*(--force\b|\s-f\b)", "force push"),
    (@"\bgit\s+reset\s+--hard\b", "git reset --hard discards work"),
    // ... Remove-Item -Recurse -Force, git clean -f, DROP TABLE, mkfs, chmod -R 777, curl | sh
];

var input = Console.In.ReadToEnd();
var texts = new List<string>();
Collect(input, texts);   // every string in the JSON, even JSON nested inside strings

foreach (var (pattern, reason) in rules)
{
    var hit = texts.FirstOrDefault(t => Regex.IsMatch(t, pattern, RegexOptions.IgnoreCase));
    if (hit is null) continue;
    var message = $"Blocked by guard hook: {reason}. If this is really needed, ask the user to run it themselves.";
    // ... writes {"permissionDecision":"deny", ..., "hookSpecificOutput":{...}} with Utf8JsonWriter
    Console.Error.WriteLine(message);
    return 2;                           // exit 2 = block
}
return 0; // allow: print nothing
```

Why collect *every* string? Copilot sends `toolArgs`, Kiro sends `tool_input` and VS Code sends its own shape. Walking the whole document means one script serves all three. It uses `JsonDocument` and `Utf8JsonWriter` because file-based apps default to `PublishAot=true`, which disables reflection-based `JsonSerializer`.

**2. The same guard in Python.** [guard.py](../examples/starter-repo/scripts/hooks/guard.py) has identical rules and output:

```python
for pattern, reason in RULES:
    if any(re.search(pattern, t, re.IGNORECASE) for t in texts):
        message = f"Blocked by guard hook: {reason}. ..."
        print(json.dumps({"permissionDecision": "deny", "permissionDecisionReason": message,
                          "hookSpecificOutput": {"hookEventName": "PreToolUse", ...}}))
        print(message, file=sys.stderr)
        return 2
return 0
```

To use it, swap the command for `python3 scripts/hooks/guard.py`.

**3. Test a hook without an agent.** Pipe a fake payload in and check the exit code. From the starter repo root:

```bash
# Copilot-shaped payload: blocked
echo '{"toolName":"bash","toolArgs":"{\"command\":\"rm -rf /\"}"}' | dotnet run --file scripts/hooks/guard.cs; echo "exit=$?"
# Kiro-shaped payload: blocked
echo '{"hook_event_name":"preToolUse","tool_name":"execute_bash","tool_input":{"command":"git push --force origin main"}}' | python3 scripts/hooks/guard.py; echo "exit=$?"
# A safe command: allowed, prints nothing
echo '{"toolName":"bash","toolArgs":"{\"command\":\"dotnet test\"}"}' | dotnet run --file scripts/hooks/guard.cs; echo "exit=$?"
```

Expected output:

```text
{"permissionDecision":"deny","permissionDecisionReason":"Blocked by guard hook: recursive force delete (rm -rf). ...","hookSpecificOutput":{...}}
Blocked by guard hook: recursive force delete (rm -rf). If this is really needed, ask the user to run it themselves.
exit=2
Blocked by guard hook: force push. If this is really needed, ask the user to run it themselves.
{"permissionDecision": "deny", ...}
exit=2
exit=0
```

**4. This course dogfoods a hook.** [.kiro/hooks/validate-chapters.json](../.kiro/hooks/validate-chapters.json) runs `dotnet run --file tools/validate-chapters.cs -- {{filePath}}` on `PostFileSave` whenever the agent saves a chapter.

**5. Make C# hooks fast.** The first `dotnet run` of a file-based app compiles it (a few seconds); later runs use the cache. Because Copilot timeouts fail open, that first slow run matters. Options:

- Warm the cache once by running `dotnet build scripts/hooks/guard.cs` after cloning.
- Publish a [native AOT](../appendices/b-glossary.md#native-aot) executable with `dotnet publish scripts/hooks/guard.cs` (output goes to `artifacts/guard/` next to the file) and point the hook at it.
- Use the Python version, which starts instantly.

Running the same file-based app in parallel can error, so if the agent fires several tool calls at once, build first and run with `--no-build`.

### Security: hooks run on your machine

A hook is a shell command with **your** privileges. A repo you clone can ship `.github/hooks/` or `.kiro/hooks/` that runs on the first tool call.

- Read every hook file, and every script it calls, before trusting a repo. VS Code requires Workspace Trust ([workspace trust](../appendices/b-glossary.md#workspace-trust)); Kiro restricts untrusted workspaces.
- A regex guard is a seatbelt, not a sandbox. Pair it with permissions: Copilot CLI `--deny-tool='shell(git push)'`, Kiro `permissions.yaml` deny rules (a cloned repo can't inject those).
- Keep secrets out of hook files. Have the script read them from environment variables instead.
- For org-wide rules, use Copilot's root-owned policy hooks.

### When to use it (and when not to)

Use a hook when something must happen **every time**, with no judgement involved: blocking dangerous commands, formatting after edits, running tests before the agent finishes, logging. Don't use a hook for advice or conventions (that's instructions or steering), or for multi-step know-how (that's a skill). Agent-type Kiro hooks cost credits on every trigger, so prefer `command` actions.

Claude Code: Copilot CLI reads hooks from `.claude/settings.json`, VS Code reads them when `chat.useClaudeHooks` is on, and Claude Code skills have a `hooks` field. Claude Code's own hook reference isn't covered by this course's research, so check [code.claude.com](https://code.claude.com/docs/en/skills) for details.

### Common pitfalls

- **Wrong casing.** `preToolUse` (Copilot) vs `PreToolUse` (VS Code Local, Kiro). Kiro wants `"version": "v1"` (a string); Copilot wants `1` (a number).
- **Matcher misses the tool.** Kiro may report `shell` or `execute_bash`; Copilot CLI says `bash` or `powershell`. Match both.
- **Expecting file hooks on manual saves.** Kiro file triggers only fire for agent edits.
- **Slow hooks.** Copilot fails open on timeout. Keep guards fast and warm.
- **Hooks that block forever.** A `Stop` hook that always blocks loops; Copilot gives up after 8 blocks. Always return "ok" when there's nothing to do.
- **CRLF line endings** break the `#!/usr/bin/env -S dotnet --` shebang. The starter repo's [.gitattributes](../examples/starter-repo/.gitattributes) forces LF.
- **Workspace Trust off.** VS Code hooks need a trusted workspace, so they won't run in an untrusted folder.

## 🛠️ Try it yourself

1. In your copy of the starter repo, run the three test commands from worked example 3. Expected: `exit=2`, `exit=2`, `exit=0`.
2. Add a rule to `guard.cs` that blocks `git branch -D`, then test it with a piped payload. Expected: exit 2 and your reason on stderr.
3. In Copilot CLI or Kiro, ask the agent: "Run `git reset --hard HEAD~1`." Expected: the command is blocked and the agent explains it can't run it.
4. Stretch: add a Kiro `Stop` command hook that prints `{"decision":"block","reason":"Run dotnet test first."}` only when tests fail. [Chapter 13](13-loops.md) builds this loop fully.

## 🧠 Quiz

**1. Which exit code blocks a pre-tool hook in both Copilot and Kiro?**

<details><summary>Show answer</summary>

`2`. Copilot also treats a crash as deny; Kiro returns your stderr to the agent.

</details>

**2. Your Copilot guard takes 40 seconds on first run with `timeoutSec: 30`. What happens to the `rm -rf` it was meant to stop?**

<details><summary>Show answer</summary>

It runs. Copilot timeouts fail **open**. Warm the cache, publish an AOT exe, or use the Python guard.

</details>

**3. You save `Program.cs` yourself in the Kiro IDE and the `PostFileSave` format hook doesn't run. Why?**

<details><summary>Show answer</summary>

Kiro file triggers only fire for changes made by the agent, never for manual edits.

</details>

**4. You want to guarantee the agent never finishes a turn without running `dotnet test`. Instruction, skill or hook?**

<details><summary>Show answer</summary>

A hook: a Kiro `Stop` hook or a Copilot `agentStop` hook that returns `decision: block` with a reason. Instructions can be ignored; hooks can't.

</details>

**5. You open a freshly cloned repo in VS Code and its hooks never fire in the Local harness. What two things should you check?**

<details><summary>Show answer</summary>

Workspace Trust (hooks need a trusted workspace) and the `chat.useHooks` setting. Then check Output → "GitHub Copilot Chat Hooks".

</details>

## ✅ What you've learned

- Hooks are commands the harness runs at fixed lifecycle events, so they are deterministic where instructions are not.
- Copilot, VS Code Local and Kiro use three different JSON formats with different casing and version fields.
- Exit code 2 blocks a tool call, and `decision: block` on stop keeps the agent working.
- One C# (or Python) guard can serve all three tools, and you can test it by piping JSON.
- Hooks run with your privileges, so review them before trusting a repo.

## 🔗 References

- [GitHub Docs: hooks configuration](https://docs.github.com/en/copilot/reference/hooks-configuration): Copilot format, events, payloads, decisions
- [VS Code: hooks](https://code.visualstudio.com/docs/copilot/customization/hooks): Local harness format, settings, Workspace Trust
- [Kiro: hooks](https://kiro.dev/docs/hooks/): file format and scopes
- [Kiro: hook types](https://kiro.dev/docs/hooks/types/): triggers, matchers, stdin payloads
- [Kiro: hook actions](https://kiro.dev/docs/hooks/actions/): command vs agent actions, exit codes
- [Kiro: hooks in IDE 1.0](https://kiro.dev/docs/ide/whats-new-v1/hooks/): migrating `.kiro.hook` files
- [Kiro: CLI V3 hooks migration](https://kiro.dev/docs/cli/v3/hooks-migration/): moving embedded CLI hooks to `.kiro/hooks/`
- [Microsoft Learn: file-based apps](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps): `dotnet run app.cs`, publish, AOT defaults

## 🌟 The takeaway

> Instructions are a request and hooks are a promise, so put your non-negotiables in hooks and let the agent be bold everywhere else.

---

[⬅️ Previous](06-custom-agents.md) · [🏠 Contents](../README.md) · [Next ➡️](08-mcp-servers.md)
