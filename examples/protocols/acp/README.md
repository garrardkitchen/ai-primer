# ACP probe: talk to a coding agent the way an editor does

The [Agent Client Protocol](https://agentclientprotocol.com) (ACP) is how editors such as Zed and JetBrains IDEs drive coding agents such as `kiro-cli` and GitHub Copilot CLI. The editor starts the agent as a child process and they exchange JSON-RPC 2.0 messages over stdin/stdout, one JSON object per line.

This example is a small ACP client in two languages that behave identically:

| File | Runtime |
|------|---------|
| [`csharp/acp-probe.cs`](csharp/acp-probe.cs) | .NET 10 file-based app, no NuGet packages |
| [`python/acp_probe.py`](python/acp_probe.py) | Python 3, standard library only |

The probe:

1. starts the agent command (default `kiro-cli acp`),
2. sends `initialize` and prints the agent's protocol version, `agentInfo`, `agentCapabilities` and `authMethods`,
3. with `--new-session`, sends `session/new` (with `cwd` set to the current directory and `mcpServers: []`) and prints the session ID,
4. closes the agent's stdin, which is how a stdio client says goodbye. If the agent is still running after 3 seconds, the probe kills it.

It never sends `session/prompt`, so no model is called and no credits are used.

> This is the Agent **Client** Protocol (Zed and JetBrains, editor to agent). It is a different protocol from IBM's Agent **Communication** Protocol, which was also called ACP and was merged into A2A in August 2025.

## Run it

You need a logged-in agent (`kiro-cli login` or `copilot login`). For C# you need the .NET 10 SDK. For Python you need Python 3 (tested with 3.14).

```bash
cd examples/protocols/acp

# C#
dotnet run --file csharp/acp-probe.cs
dotnet run --file csharp/acp-probe.cs -- --new-session
dotnet run --file csharp/acp-probe.cs -- --agent-cmd "copilot --acp" --new-session --verbose

# Python
python3 python/acp_probe.py
python3 python/acp_probe.py --new-session
python3 python/acp_probe.py --agent-cmd "copilot --acp" --new-session --verbose
```

| Option | Meaning |
|--------|---------|
| `--agent-cmd "CMD ARGS"` | The agent command line. Default `kiro-cli acp`. The probe splits it like a POSIX shell but does not run a shell. |
| `--new-session` | Also call `session/new`. |
| `--timeout SECONDS` | How long to wait for each response. Default 30. |
| `--verbose` | Log every JSON-RPC line (`-->` sent, `<--` received) and the agent's stderr to stderr. |

Exit codes: `0` success, `1` protocol or agent error (for example a JSON-RPC error response, a timeout, a line that isn't JSON, or the agent exiting early), `2` bad arguments.

The summary goes to stdout and the `--verbose` log goes to stderr, so `2>/dev/null` hides the traffic.

## Captured output

These are real runs from 27 September 2026 on macOS, using kiro-cli 2.24.1, GitHub Copilot CLI 1.0.89-5, .NET SDK 10.0.200 and Python 3.14.2. The C# and Python versions printed identical stdout for all four runs (compared with `diff`, ignoring the session ID, which is new every time). Both agents were already logged in.

### `kiro-cli acp`, initialize only

```text
Agent command    : kiro-cli acp
Protocol version : 1 (client asked for 1)
Agent            : Kiro CLI Agent "Kiro CLI Agent" 2.24.1
Agent capabilities:
  loadSession = true
  promptCapabilities.image = true
  promptCapabilities.audio = false
  promptCapabilities.embeddedContext = false
  mcpCapabilities.http = true
  mcpCapabilities.sse = false
  sessionCapabilities = {}
  auth = {}
Auth methods     : 0
Notifications    : 0
```

### `kiro-cli acp --new-session`

```text
Agent command    : kiro-cli acp
Protocol version : 1 (client asked for 1)
Agent            : Kiro CLI Agent "Kiro CLI Agent" 2.24.1
Agent capabilities:
  loadSession = true
  promptCapabilities.image = true
  promptCapabilities.audio = false
  promptCapabilities.embeddedContext = false
  mcpCapabilities.http = true
  mcpCapabilities.sse = false
  sessionCapabilities = {}
  auth = {}
Auth methods     : 0
Session ID       : e981c7fc-b4ff-4c7f-b4cc-0c30cb21b6ab
Modes            : current=kiro_default; available=kiro_default, kiro_planner, kiro_guide
Models           : current=gpt-5.6-sol; available=20
Notifications    : 1
  _kiro.dev/subagent/list_update x1
```

### `copilot --acp`, initialize only

```text
Agent command    : copilot --acp
Protocol version : 1 (client asked for 1)
Agent            : Copilot "Copilot" 1.0.89-5
Agent capabilities:
  loadSession = true
  mcpCapabilities.http = true
  mcpCapabilities.sse = true
  promptCapabilities.image = true
  promptCapabilities.audio = false
  promptCapabilities.embeddedContext = true
  sessionCapabilities.close = {}
  sessionCapabilities.list = {}
Auth methods     : 1
  [agent] copilot-login: Log in with Copilot CLI - Run `copilot login` in the terminal
Notifications    : 0
```

### `copilot --acp --new-session`

```text
Agent command    : copilot --acp
Protocol version : 1 (client asked for 1)
Agent            : Copilot "Copilot" 1.0.89-5
Agent capabilities:
  loadSession = true
  mcpCapabilities.http = true
  mcpCapabilities.sse = true
  promptCapabilities.image = true
  promptCapabilities.audio = false
  promptCapabilities.embeddedContext = true
  sessionCapabilities.close = {}
  sessionCapabilities.list = {}
Auth methods     : 1
  [agent] copilot-login: Log in with Copilot CLI - Run `copilot login` in the terminal
Session ID       : 2a3f6492-40bb-4c1a-bd93-637e137c03c3
Modes            : current=https://agentclientprotocol.com/protocol/session-modes#agent; available=https://agentclientprotocol.com/protocol/session-modes#agent, https://agentclientprotocol.com/protocol/session-modes#plan, https://agentclientprotocol.com/protocol/session-modes#autopilot
Config options   : 3
  mode = "https://agentclientprotocol.com/protocol/session-modes#agent"
  agent = ""
  allow_all = "off"
Notifications    : 1
  session/update (available_commands_update) x1
```

### What the wire traffic looks like (`--verbose`)

The `initialize` exchange with `kiro-cli acp`, exactly as logged:

```text
--> {"jsonrpc":"2.0","id":0,"method":"initialize","params":{"protocolVersion":1,"clientCapabilities":{"fs":{"readTextFile":false,"writeTextFile":false},"terminal":false},"clientInfo":{"name":"acp-probe","title":"ACP Probe (AI Primer)","version":"1.0.0"}}}
<-- {"jsonrpc":"2.0","result":{"protocolVersion":1,"agentCapabilities":{"loadSession":true,"promptCapabilities":{"image":true,"audio":false,"embeddedContext":false},"mcpCapabilities":{"http":true,"sse":false},"sessionCapabilities":{},"auth":{}},"authMethods":[],"agentInfo":{"name":"Kiro CLI Agent","title":"Kiro CLI Agent","version":"2.24.1"}},"id":0}
[probe] agent exited with code 0
```

With `copilot --acp --new-session`, a `session/update` notification arrives before the `session/new` response. Both probes handle this by reading messages until the one with the matching `id` arrives. The log below is trimmed (`…`), and the local install path in `_meta` has been replaced with `<path>`:

```text
<-- {"jsonrpc":"2.0","id":0,"result":{…,"authMethods":[{"id":"copilot-login","name":"Log in with Copilot CLI","description":"Run `copilot login` in the terminal","_meta":{"terminal-auth":{"command":"<path>/copilot","args":["login"],"label":"Copilot Login"}}}]}}
--> {"jsonrpc":"2.0","id":1,"method":"session/new","params":{"cwd":"/Users/…/examples/protocols/acp","mcpServers":[]}}
<-- {"jsonrpc":"2.0","method":"session/update","params":{"sessionId":"…","update":{"sessionUpdate":"available_commands_update","availableCommands":[{"name":"add-dir",…},…]}}}
<-- {"jsonrpc":"2.0","id":1,"result":{"configOptions":[…],"modes":{…},"sessionId":"…"}}
```

## How the code works

Both versions have the same structure:

- **Transport.** Messages are written to the agent's stdin as UTF-8 JSON, one per line, ending in `\n` (with no byte-order mark, which matters in C#). A background reader turns each stdout line into a queue item (`queue.Queue` in Python, `Channel<string?>` in C#). Stderr is always drained, so the agent can't block on a full pipe, and it is only shown with `--verbose`.
- **Requests.** Each request gets an incrementing `id`. The probe then reads messages until the response with that `id` arrives, or until the timeout expires. Along the way it sorts every message into one of three kinds:
  - a **notification** (`method`, no `id`): recorded and counted,
  - a **request from the agent** (`method` and `id`): answered straight away, because a JSON-RPC peer must reply to every request. `session/request_permission` gets the `cancelled` outcome, and anything else gets error `-32601`. The probe advertises no `fs` or `terminal` capabilities, so a well-behaved agent never sends it `fs/*` or `terminal/*` calls,
  - a **response**: an `error` becomes exit code 1, and a `result` is returned.
- **Version check.** If the agent answers with a `protocolVersion` other than 1, the probe exits with code 1. The spec says a client that doesn't support the agent's version should close the connection.
- **Shutdown.** The probe closes stdin and waits 3 seconds. If the agent is still running, it stops the whole process tree: SIGTERM then SIGKILL to the process group in Python, `Process.Kill(entireProcessTree: true)` in C#. `kiro-cli acp` starts a `kiro-cli-chat acp` child process, so killing the tree matters.

## Things to know

- **`session/new` has side effects.** Each session is saved by the agent: Kiro writes `~/.kiro/sessions/cli/<id>.json` and `<id>.jsonl`, and Copilot writes `~/.copilot/session-state/<id>/`. That's why initialize-only is the default.
- **Authentication.** Both agents were logged in, so `session/new` succeeded. Kiro advertises no `authMethods` and relies on `kiro-cli login`. Copilot advertises `copilot-login`, which tells the user to run `copilot login` in a terminal. What each agent returns from `session/new` when you are *not* logged in was not tested.
- **Notification counts depend on timing.** Kiro sometimes sent `_kiro.dev/subagent/list_update` before the `session/new` response and sometimes didn't, so the count was 0 in one run and 1 in another. Agents also send notifications after `session/new` (for example Kiro's documented `_kiro.dev/commands/available`), but the probe has already disconnected by then.
- **Copilot updates itself.** During testing, the version reported by `copilot --acp` changed from 1.0.64-1 to 1.0.89-5, and `sessionCapabilities.close` appeared. Your output will reflect your installed versions.
- **Bad-argument messages** come from `argparse` in Python and a hand-written parser in C#. The wording is the same, but the program name and line wrapping in the usage line differ.

## Further reading

- ACP specification: [overview](https://agentclientprotocol.com/protocol/v1/overview), [initialization](https://agentclientprotocol.com/protocol/v1/initialization), [session setup](https://agentclientprotocol.com/protocol/v1/session-setup), [transports](https://agentclientprotocol.com/protocol/v1/transports)
- Kiro: [Agent Client Protocol (ACP)](https://kiro.dev/docs/cli/acp/)
- GitHub Copilot: [Copilot CLI ACP server](https://docs.github.com/en/copilot/reference/copilot-cli-reference/acp-server)
- Official SDKs (Kotlin, Java, Python, Rust, TypeScript) and community .NET libraries: [agentclientprotocol.com/libraries](https://agentclientprotocol.com/libraries/community)
