# Appendix C: Troubleshooting

Something isn't loading, firing or finishing? Find the symptom below, check the likely cause, and apply the fix. Most problems come down to three things: the file isn't where the tool looks, the file is there but a setting or typo stops it from loading, or a script is waiting for input nobody will give it.

## First aid: what is actually loaded?

Before you debug a file, ask the tool what it sees.

| Tool | Command |
|---|---|
| Kiro CLI | `/context show` (steering, skills, AGENTS.md), `/hooks`, `/mcp`, `kiro-cli mcp status`, `kiro-cli agent validate` |
| Kiro IDE | Agent Steering & Skills panel, Agent Hooks panel, **Kiro: Open workspace MCP config (JSON)** |
| Copilot CLI | `/instructions`, `/skills list`, `/skills reload`, `/mcp`, `/agent` |
| VS Code (Copilot) | Agent Customizations editor (`Chat: Open Customizations`), `Developer: Open Agent Debug Logs`, `/hooks`, `MCP: List Servers`, Output → "GitHub Copilot Chat Hooks" |
| Any hook script | Pipe a sample payload in by hand: `echo '{"toolName":"bash","toolArgs":"{\"command\":\"rm -rf /\"}"}' \| dotnet run --file scripts/hooks/guard.cs; echo $?` |

## Skills not loading

| Symptom | Likely cause | Fix |
|---|---|---|
| Skill never appears, no error anywhere | `name` doesn't match the folder name (VS Code: invalid names fail silently) | Make `name` exactly equal to the parent folder name |
| Same, and the names *do* match | Invalid characters: uppercase, `.`, `/`, `:`, a namespace prefix, a leading/trailing hyphen or `--`, or more than 64 characters | Use lowercase letters, digits and single hyphens only. Plugins add their own `/plugin:skill` prefix |
| Skill is listed but never triggers automatically | `description` is vague or only says *what*, not *when* | Say what it does **and** when to use it, with the words users actually type (max 1024 characters). Test it with `/skill-name` |
| Skill runs, but the agent ignores its script or reference file | The file isn't referenced from `SKILL.md`, so it's never loaded | Link it with a relative Markdown link, e.g. `[scripts/dep-age.cs](scripts/dep-age.cs)`, one level deep, `/` separators |
| Works in Copilot, missing in Kiro | Kiro reads only `.kiro/skills/` and `~/.kiro/skills/`, not `.github/`, `.claude/` or `.agents/skills/` | Copy or sync the folder into `.kiro/skills/` (see [sync-ai-config.cs](../examples/sharing/sync-ai-config.cs)) |
| Missing inside a Kiro custom agent | The docs conflict on whether custom agents inherit skills | Add `"resources": ["skill://.kiro/skills/*/SKILL.md"]` to the agent (issue #11515) |
| Missing in the Copilot CLI after an edit | The session loaded the old list | `/skills reload`, or start a new session |
| `context: fork` does nothing in VS Code | The skill tool is off | Enable `github.copilot.chat.skillTool.enabled` |
| Upload to claude.ai or the Skills API fails | Claude-only fields (`when_to_use`, `model`, …) outside Claude Code | Keep portable skills to the spec fields: `name`, `description`, `license`, `compatibility`, `metadata` |
| Kiro auto-loads a skill you only want on request | Kiro has no `disable-model-invocation` equivalent (issue #10985) | Narrow the description so it only matches deliberate requests |

## Copilot instructions ignored

| Symptom | Likely cause | Fix |
|---|---|---|
| `.github/copilot-instructions.md` ignored in VS Code | Local harness setting off | Enable `github.copilot.chat.codeGeneration.useInstructionFiles` |
| `AGENTS.md` ignored | Setting off, or it's a nested file | `chat.useAgentsMdFile`; nested files also need `chat.useNestedAgentsMdFiles` (default off) |
| `CLAUDE.md` ignored in VS Code | Setting off | `chat.useClaudeMdFile` |
| Path-specific file never applies | Wrong `applyTo` glob | Globs are relative to the workspace root; separate several with commas (`"**/*.ts,**/*.tsx"`); `**` = all files |
| Claude rule file never applies | Using `applyTo` in `.claude/rules/*.md` | Claude rules use `paths:` (an array of globs) |
| User-level instructions work in one session type but not another | Local harness vs Agent Host | Agent Host reads `~/.copilot/…` (and `~/.claude/…`); the Local harness reads VS Code profile storage. Create the file in the place your harness reads |
| Prompt files stopped working | Deprecated for the Agent Host | Migrate them to skills |
| Extra folders in `chat.instructionsFilesLocations` ignored | Deprecated; Agent Host ignores these settings | Use the standard folders, or `COPILOT_CUSTOM_INSTRUCTIONS_DIRS` for the CLI |
| CLI doesn't pick up an edit | Instructions load at session start | Start or resume a new session; check with `/instructions` |
| CLI subagent ignores repo rules | Subagents get no repo instructions by default | Set `include-custom-instructions: true` in the agent's frontmatter |
| Path-specific rules ignored on GitHub.com chat | On GitHub.com they only apply to the cloud agent and code review | Expected behaviour; put must-have rules in the repo-wide file |
| Code review ignores your new rule | Review reads instructions from the PR's **head** branch | Commit the rule on the branch being reviewed |
| Two rules contradict each other and results flip | No guaranteed precedence (VS Code is additive; the CLI defines none) | Remove the conflict; don't rely on file order |

## Kiro steering not applied

| Symptom | Likely cause | Fix |
|---|---|---|
| Inclusion settings ignored | Front matter isn't the first content (a blank line or text before `---`) | Put `---` on line 1 |
| `auto` file never loads | Missing `name` or `description`, or a typo such as `descroption:` | Both keys are required for `auto`; check spelling (a typo is harmless with `always`, but silently breaks `auto`) |
| `fileMatch` file never loads | Pattern doesn't match, or the file is in another multi-root root | Check `fileMatchPattern` (string or array); in multi-root, it only matches files in the same root |
| Kiro CLI loads *every* steering file | Docs conflict: the steering page says the CLI ignores inclusion modes; the V3 page says it supports them (with `auto` decided by the engine) | Assume V2 loads everything; test V3 (`kiro-cli --v3`) with `/context show` |
| Custom agent ignores steering | Docs conflict on inheritance | Add `"resources": ["file://.kiro/steering/**/*.md"]` (issue #11515) |
| Global rule loses to a workspace rule | By design: workspace wins | Move the rule to the workspace, or remove the conflict |
| Steering missing on Kiro Web | Web never reads `~/.kiro` | Commit it to `.kiro/steering/`, or upload it with Configuration Sync |

## Hooks not firing

| Symptom | Likely cause | Fix |
|---|---|---|
| No VS Code hooks run at all | Workspace not trusted, or `chat.useHooks` off | Trust the workspace; `chat.useHooks` is on by default |
| `.claude/settings.json` hooks ignored in VS Code | `chat.useClaudeHooks` is off by default (and matchers are ignored) | Enable it, or move the hook to `.github/hooks/` |
| Hook file ignored, or your script can't find the fields it expects | Formats or event casing mixed up | Copilot: `"version": 1` and camelCase events (`preToolUse`) give a camelCase payload; PascalCase names (`PreToolUse`) give the snake_case "VS Code compatible" payload. Kiro: `"version": "v1"`, PascalCase `trigger` values and a `hooks` **array** |
| Hook fires for the wrong tools, or never | Matcher regex doesn't match the tool name | Kiro: `shell\|execute_bash` (aliases or canonical names); Copilot: `bash\|powershell`. Omitting the matcher matches everything |
| Kiro `PostFileSave` doesn't fire when *you* save | File triggers fire only for **agent** changes | Expected; run the command yourself or use your editor's format-on-save |
| Kiro file hook silent in a multi-root workspace | File hooks only fire for files in the same root as the hook | Put the hook in the root that owns the files |
| Copilot guard sometimes lets things through | A timeout is **fail-open**; the default is 30 s, and a C# file-based app compiles on first run | Raise `timeoutSec`, `dotnet publish` the script to native AOT, or use the Python version |
| Kiro hook warning, but the action still ran | Only exit code `2` blocks; other codes just warn | Exit with `2` and write the reason to stderr |
| Kiro `SessionStart` never fires in the CLI | Docs conflict: some pages say IDE only (CLI uses `agentSpawn`), the V3 migration maps `agentSpawn` → `SessionStart` | Test on your engine version; use `/hooks` to list what's active |
| Old Kiro hooks gone after upgrading | `.kiro.hook` (IDE 0.x) or embedded agent `hooks` (CLI 2.x) are legacy formats | IDE: click the upgrade badge in the Agent Hooks panel. CLI: `kiro-cli agent migrate` |
| Copilot Stop hook loop ends early | The `agentStop` runaway guard stops after 8 consecutive blocks | Expected; fix the underlying failure or hand over to a human |
| Hooks don't run on the Copilot cloud agent | It only reads `.github/hooks/*.json` in the cloned repo, runs on Linux and honours only `bash`/`command` | Provide a `bash` entry; no `powershell`-only hooks |
| All hooks suddenly off | `"disableAllHooks": true` somewhere | Search the hook files and repo `settings.json` |

## MCP problems

| Symptom | Likely cause | Fix |
|---|---|---|
| Server shows as failed | Bad command, missing runtime, or wrong URL | Kiro: `/mcp` or `kiro-cli mcp status`; VS Code: `MCP: List Servers`; Copilot CLI: `/mcp`. Remote servers need HTTPS (except localhost in Kiro) |
| GitLab MCP won't authenticate | "Allow access to the MCP server" isn't enabled on the top-level group or instance | Ask a group owner to enable it; GitLab MCP uses OAuth and is in Beta |
| Headless job runs without its MCP tools | A server failed quietly | Kiro: add `--require-mcp-startup` (exit code 3 if MCP fails) |
| Token env var empty in Kiro CLI 2.24+ | Project `.env` files are no longer loaded automatically | `export` the variable in your shell or scheduler |
| Copilot CLI ignores `.vscode/mcp.json` | The CLI doesn't read it | Create `.mcp.json`: `jq '{mcpServers: .servers}' .vscode/mcp.json > .mcp.json` |
| Copilot CLI `-p` skips workspace MCP | Folder not trusted | Trust the folder, or set `GITHUB_COPILOT_PROMPT_MODE_WORKSPACE_MCP=true` |
| Server missing in an Agent Host session | VS Code doesn't forward servers that use `${input:…}` | Use `.mcp.json` or `~/.copilot/mcp-config.json` with env vars |
| Cloud agent config rejected | `type` and `tools` are required; secrets must be `COPILOT_MCP_`-prefixed; OAuth remote servers aren't supported | Fix the JSON; check the "Start MCP Servers" step in the session log |
| A Kiro custom agent doesn't see your servers | `includeMcpJson` is off for that agent | Set `"includeMcpJson": true` or add `mcpServers` to the agent |
| Wrong server wins in a Kiro multi-root workspace | Same name in two roots: the last root wins | Prefix names, e.g. `frontend-github` |
| Agent gets worse after adding servers | Too many tools in context (VS Code max 128 per request) | Disable unused tools (`disabledTools`, `tools` lists), use Kiro Tool Search (CLI only) or Powers |

## Custom agents

| Symptom | Likely cause | Fix |
|---|---|---|
| Kiro Markdown agent fails `kiro-cli agent validate` | The Markdown format is for IDE 1.0 / CLI V3; the default V2 engine rejects it | Use JSON (as the starter repo does), or use the Markdown file with the V3 engine (`kiro-cli --v3`) |
| Kiro workspace agent missing | Workspace not trusted, or a same-name global agent | Trust the workspace; the workspace agent wins a name clash (with a warning) |
| Kiro sub-agent fails immediately in a headless run | It needed approval and non-interactive runs fail fast | List it in `toolsSettings.subagent.trustedAgents` |
| Copilot orchestrator can't call subagents | `agents:` needs `agent` in `tools` | Add `agent` to `tools` |
| Old `.chatmode.md` file ignored | Legacy format | Rename it to `.agent.md` |
| `allowedTools: ["*"]` has no effect in Kiro | A bare `"*"` isn't supported | List the tools, or use `*`/`?` globs on specific tool names |

## .NET file-based apps

| Symptom | Likely cause | Fix |
|---|---|---|
| `./app.cs` fails: "Could not execute because the specified command or file was not found" | CRLF line endings (or a BOM) break the shebang | Save with LF; add `*.cs text eol=lf` to `.gitattributes`. `dotnet app.cs` still works |
| `Reflection-based serialization has been disabled for this application` | `PublishAot=true` is the default, even under `dotnet run` | Use a source-generated `JsonSerializerContext` (or `JsonDocument`/`Utf8JsonWriter`), or add `#:property PublishAot=false` |
| `error: Unrecognized directive 'include'` | `#:include` needs SDK 10.0.300 or later | Update the .NET 10 SDK |
| `dotnet run app.cs` runs the wrong thing | A `.csproj` in the current folder: it runs the project and passes `app.cs` as an argument | Use `dotnet run --file app.cs` (the course's SKILL.md files and hook configs all do) |
| Script hangs until the agent times out | In a non-TTY agent shell, `Console.IsInputRedirected` can be true with nothing piped, so `ReadToEnd()` blocks | Run it with `</dev/null`, or read stdin only behind an explicit flag |
| `--help` shows dotnet's help, not yours | dotnet consumes its own flags | Pass app args after `--`: `dotnet run --file app.cs -- --help` |
| Errors when two agents run the same script at once | Parallel builds of the same app collide | `dotnet build app.cs` first, then `dotnet run app.cs --no-build` |
| Hook or skill feels slow the first time | The first run compiles; later runs are cached | Accept it, `dotnet publish app.cs` for a native exe, or use the Python version |
| `#:package Foo` without a version fails | Versionless packages need central package management | Pin it: `#:package Foo@1.2.3` |
| `dotnet package list --file app.cs` fails | `package list` has no `--file` option (SDK 10.0.200) | Read the `#:package` lines yourself, or `dotnet project convert app.cs` first |

## Automations

| Symptom | Likely cause | Fix |
|---|---|---|
| Job works in your terminal, fails under cron | cron's `PATH` is minimal | Set `PATH=` at the top of the crontab or use absolute paths (see [crontab.txt](../examples/automations/schedules/crontab.txt)) |
| Kiro job fails to log in under cron, but works in your terminal | `KIRO_API_KEY` isn't in cron's environment | Keep `export KIRO_API_KEY=...` in `~/.ai-automations/env` (`chmod 600`) and start each job with `. $HOME/.ai-automations/env &&`, as crontab.txt does. Never paste the key into the crontab |
| cron job fails straight away with "No such file or directory" | The log folder in the `>>` redirect doesn't exist yet | `mkdir -p ~/.ai-automations/logs` once, before installing the crontab |
| Nightly job never ran on your laptop | cron skips jobs while the machine sleeps | macOS: launchd (runs missed jobs on wake); Linux: a systemd timer with `Persistent=true` (plus `loginctl enable-linger` to run while logged out) |
| Job hangs forever | The agent is waiting for input | Close stdin (`</dev/null`), add `--no-ask-user` (Copilot) or `--no-interactive` (Kiro) |
| CI job is green even though the agent failed | `agent … \| tee agent.log` returns `tee`'s exit code | Turn on `pipefail`: `set -o pipefail;` in GitLab, `shell: bash` in GitHub Actions (both example CI files do this) |
| `run-agent.sh` / `.ps1` exits 1 and no MR appears | `AI_VERIFY` (default `dotnet test`) failed, so nothing was committed or pushed | Read the log in `~/.ai-automations/logs/`; the `ai/…` branch is kept locally for you to inspect |
| A story is relabelled `ai-needs-info` and has no MR | The agent wrote `AI_QUESTIONS.md`; implement-story posted it as an issue note, deleted the file and stopped | Answer on the issue, then relabel it `ai-ready` so the next run picks it up |
| Copilot `-p` stops at the first tool | Non-interactive mode needs tool permission | Add `--allow-all-tools` plus `--deny-tool` rules, e.g. `--deny-tool='shell(git push)'` |
| Kiro headless login fails | `KIRO_API_KEY` is missing, or your plan doesn't include it (Pro, Pro+, Pro Max and Power only) | CI: set it as a masked variable or secret. Local schedulers: load it from a file only you can read (see the cron row above) |
| `git push` or `glab mr create` fails with 403 | Token scopes or role too small | Use a project access token with the role and scopes your job needs (the example CI file uses Developer with `api` + `write_repository`) |
| GitLab schedule stopped running | The schedule owner lost access; schedules run with the owner's permissions | "Take ownership" of the schedule, ideally with a bot account |
| GitHub Actions schedule never runs, or runs late | Runs only from the default branch; delayed under load; disabled after 60 days of inactivity on public repos | Commit the workflow to the default branch, avoid minute 0, keep the repo active |
| Autopilot keeps going and going | No cap, and the docs disagree on the default | Always pass `--max-autopilot-continues N` (and `--max-ai-credits` for `/goal`) |
| An empty or noisy MR every week | The prompt doesn't allow "nothing to do" | Tell the agent to do nothing when there's no work, and have the wrapper skip commits when `git status --porcelain` is empty (as [run-agent.sh](../examples/automations/run-agent.sh) does) |
| Kiro Crew cron job stops at a permission prompt | Cron runs never get per-run auto-approve trust | Keep cron prompts to work that doesn't need approval; check the Crew cron docs before relying on anything else |

## References

- [VS Code custom instructions](https://code.visualstudio.com/docs/copilot/customization/custom-instructions): settings that turn instruction files on or off
- [VS Code customization overview](https://code.visualstudio.com/docs/copilot/customization/overview): harnesses, discovery and debug logs
- [VS Code agent skills](https://code.visualstudio.com/docs/copilot/customization/agent-skills): naming rules and silent failures
- [VS Code hooks](https://code.visualstudio.com/docs/copilot/customization/hooks): Local harness hooks and Workspace Trust
- [VS Code MCP servers](https://code.visualstudio.com/docs/copilot/customization/mcp-servers): MCP commands and trust
- [Copilot hooks configuration](https://docs.github.com/en/copilot/reference/hooks-configuration): events, exit codes and fail-open timeouts
- [Copilot CLI: add MCP servers](https://docs.github.com/en/copilot/how-tos/copilot-cli/customize-copilot/add-mcp-servers): CLI MCP config and trust
- [Copilot cloud agent MCP](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/configure-mcp-servers): required fields and secrets
- [Kiro steering](https://kiro.dev/docs/steering/), [Kiro skills](https://kiro.dev/docs/skills/) and [Kiro hooks](https://kiro.dev/docs/hooks/): loading rules and caveats
- [Kiro MCP security](https://kiro.dev/docs/mcp/security/) and [Kiro CLI changelog](https://kiro.dev/changelog/cli/): stdio privileges and the `.env` change
- [Kiro headless mode](https://kiro.dev/docs/cli/headless/): `KIRO_API_KEY` and `--require-mcp-startup`
- [.NET file-based apps](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps): directives, shebangs and caching
- [GitLab pipeline schedules](https://docs.gitlab.com/ci/pipelines/schedules/): schedule ownership
- [GitHub Actions events](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows): `schedule` limits

---

[⬅️ Previous](b-glossary.md) · [🏠 Contents](../README.md) · [Next ➡️](d-further-reading.md)
