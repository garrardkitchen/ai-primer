# Chapter 09: Agent protocols: MCP, A2A and ACP

> **Level:** 🔴 Advanced · **Time:** ~50 min · **Applies to:** GitHub Copilot · Kiro · any agent (open standards) · C# and Python
>
> **Prerequisites:** [Chapter 06](06-custom-agents.md), [Chapter 08](08-mcp-servers.md). **Optional** after Practitioner core (Ch 02–05) — skip until you need agent↔agent or editor↔agent protocols.
>
> **Stage:** 🟠 Advanced ([stage guide](../stages/advanced/README.md))

In Chapter 08 you plugged tools into your agent with MCP. That's one of three protocols you'll keep hearing about. **[A2A](../appendices/b-glossary.md#a2a)** lets agents talk to *other agents*, and **[ACP](../appendices/b-glossary.md#acp)** lets your *editor* talk to an agent. This chapter sorts out which is which (including a confusing name clash), then you'll run a real A2A agent in C# and Python and poke a real coding agent over ACP.

> ⚠️ **Watch out:** This chapter is **not** on the critical path to "agent follows my repo rules". Finish Chapters 02–05 (and preferably 08) first; return here when protocols matter.

## 🎯 What you will learn

- You will be able to explain what MCP, A2A and ACP each connect, in one sentence each.
- You will be able to tell the two "ACP"s apart: the **Agent Client Protocol** (editor ↔ agent, active) and IBM's **Agent Communication Protocol** (merged into A2A in 2025).
- You will be able to describe A2A's building blocks: Agent Card, skills, messages, parts, tasks, artifacts, streaming and push notifications.
- You will be able to run an A2A agent and client in **C# and Python**, and prove they interoperate in all four combinations.
- You will be able to talk to `kiro-cli acp` and `copilot --acp` the way an editor does, and wire Kiro into an ACP editor.
- You will be able to pick the right protocol for a job, and avoid the common traps (version headers, preview SDKs, security).

## 💡 Why it's important

Without protocols, every connection is custom glue: a plugin for this editor, an adapter for that agent, a bespoke API for the other team's bot. Protocols make the pieces swappable. Write an MCP server once and every agent can use it. Expose an A2A agent once and any team's agent can delegate to it. Speak ACP and any editor can host your coding agent.

Before: "Can our release agent ask the platform team's deployment agent to check capacity?" means a meeting, an API design and a client library. After: the platform agent publishes an A2A **[Agent Card](../appendices/b-glossary.md#agent-card)**, and your agent reads it and sends a message. That's the difference a protocol makes.

## 📖 Content

### What it is

The one-line mental model:

> **MCP** = agent ↔ tools · **A2A** = agent ↔ agent · **ACP** = editor ↔ agent

```mermaid
flowchart LR
    subgraph You["Your machine"]
        ED["Editor<br/>(Zed, JetBrains, …)"] -- "ACP<br/>JSON-RPC over stdio" --> AG["Coding agent<br/>(kiro-cli, copilot)"]
        AG -- "MCP" --> T1["Tools & data<br/>(Microsoft Learn, GitLab, DB)"]
    end
    AG -- "A2A<br/>JSON-RPC over HTTPS" --> RA["Another team's agent<br/>(opaque, any vendor)"]
    RA -- "MCP" --> T2["Its own tools"]
```

The official A2A docs describe MCP as *vertical* (it gives one agent depth: tools, data) and A2A as *horizontal* (it connects agents across team and organisation boundaries). They're complementary: an agent typically uses MCP for its own tools *and* A2A to work with other agents. ACP sits on top: it's how a human's editor drives the agent in the first place.

> ⚠️ **Watch out: two protocols called "ACP".**
> - **Agent Client Protocol** (Zed, now governed jointly by Zed and JetBrains): editor ↔ coding agent. **Active.** This is what `kiro-cli acp` and `copilot --acp` speak, and what this course means by "ACP".
> - **Agent Communication Protocol** (IBM Research / BeeAI, March 2025): agent ↔ agent over REST. In **August 2025 it merged into A2A** under the Linux Foundation, and its GitHub repo is archived. If you read about it, treat it as history, and use A2A for new work.

#### The three protocols side by side

| | MCP | A2A (Agent2Agent) | ACP (Agent Client Protocol) |
|---|---|---|---|
| **Connects** | agent → tools, resources, prompts | agent → another (often opaque) agent | editor / UI → coding agent |
| **Transport** | [JSON-RPC](../appendices/b-glossary.md#json-rpc) 2.0 over stdio or Streamable HTTP | JSON-RPC 2.0 over HTTP(S), gRPC, or HTTP+JSON/REST; SSE for streaming; webhooks for push | JSON-RPC 2.0 over stdio (newline-delimited); Streamable HTTP is a draft |
| **Core objects** | tools, resources, prompts | Agent Card, Task, Message, Part, Artifact | session, prompt turn, `session/update`, tool calls, permission requests |
| **Typical use** | give an agent Microsoft Learn, GitLab or a database | a triage agent delegating to a billing agent in another team | using Kiro or Copilot inside Zed, JetBrains or Neovim |
| **Governance** | modelcontextprotocol.io | Linux Foundation A2A project (from Google); spec v1.0 | Zed + JetBrains (interim), Apache-2.0; v1 stable |
| **Covered in** | [Chapter 08](08-mcp-servers.md) | this chapter | this chapter |

#### A2A in six concepts

A2A was announced by Google in April 2025 and became a Linux Foundation project in June 2025. The current spec is **1.0**.

| Concept | What it is |
|---|---|
| **Agent Card** | A JSON "business card" the agent publishes at `/.well-known/agent-card.json`: name, description, version, `supportedInterfaces` (endpoint URL + binding + protocol version), `capabilities`, `skills`, and `securitySchemes` for auth |
| **Skill** | Something the agent can do: `id`, `name`, `description`, `tags`, optional `examples` |
| **Message** | One turn of conversation: `messageId`, `role` (`ROLE_USER` or `ROLE_AGENT`), `parts`; optional `contextId` to group a conversation |
| **Part** | One piece of content: `text`, `raw` (bytes), `url` or `data` (any JSON) |
| **Task** | Tracked, stateful work with states such as `TASK_STATE_WORKING`, `TASK_STATE_INPUT_REQUIRED`, `TASK_STATE_COMPLETED`, `TASK_STATE_FAILED` |
| **Artifact** | An output a task produces (a report, a file), made of parts |

A `SendMessage` call returns **either a Message** (a quick answer, nothing to track) **or a Task** (long-running work you can poll, stream with `SendStreamingMessage` over SSE, or get pushed to a webhook). The agent stays **opaque**: callers see its card and its answers, never its internal prompts, tools or memory.

```mermaid
sequenceDiagram
    participant C as A2A client (your agent)
    participant S as A2A server (remote agent)
    C->>S: GET /.well-known/agent-card.json
    S-->>C: Agent Card (skills, endpoint, auth)
    C->>S: POST /a2a  SendMessage (A2A-Version: 1.0)
    alt quick answer
        S-->>C: Message
    else tracked work
        S-->>C: Task (WORKING) → updates via SSE or webhook → COMPLETED + Artifacts
    end
```

> 💡 **Tip:** A2A 1.0 changed a lot from 0.3: method names are PascalCase (`SendMessage`, not `message/send`), enums are `SCREAMING_SNAKE_CASE`, and clients must send an `A2A-Version: 1.0` header. If an older tutorial's curl gets "Method not found", that's why.

#### ACP in one lifecycle

The editor starts the agent as a **child process** and they exchange newline-delimited JSON-RPC messages over stdin/stdout. The agent must write nothing else to stdout (logs go to stderr).

```mermaid
sequenceDiagram
    participant E as Editor (ACP client)
    participant A as Agent (kiro-cli acp / copilot --acp)
    E->>A: initialize (protocolVersion, clientCapabilities, clientInfo)
    A-->>E: protocolVersion, agentCapabilities, agentInfo, authMethods
    E->>A: session/new (cwd, mcpServers)
    A-->>E: sessionId (+ modes)
    E->>A: session/prompt (sessionId, prompt: ContentBlock[])
    A--)E: session/update … agent_message_chunk, tool_call, plan …
    A->>E: session/request_permission (may also call fs/* or terminal/*)
    E-->>A: selected option
    A-->>E: prompt result: stopReason (end_turn, cancelled, …)
```

Three details are worth knowing:

- **Capabilities are negotiated.** The agent may only call `fs/read_text_file` or `terminal/create` if the editor advertised those capabilities in `initialize`.
- **MCP rides along.** `session/new` carries an `mcpServers` list, so the editor can hand its MCP servers to the agent. ACP's content blocks also reuse MCP's format.
- **Permissions stay with the human.** When the agent wants to run a tool, it asks the editor with `session/request_permission`, and the options are `allow_once`, `allow_always`, `reject_once` and `reject_always`.

**Who speaks ACP?** The official lists include editors such as **Zed**, **JetBrains IDEs**, Neovim (through plugins) and Emacs, and agents such as **Kiro CLI**, **GitHub Copilot CLI** (public preview), Gemini CLI, Claude (through Zed's adapter) and Codex CLI (through an adapter).

#### How Copilot and Kiro relate to each protocol

| | MCP | A2A | ACP |
|---|---|---|---|
| **Kiro** | MCP client (`.kiro/settings/mcp.json`, `kiro-cli mcp …`) | No official A2A support found in Kiro's docs at the time of writing | ACP **agent**: `kiro-cli acp` (flags `--agent`, `--model`, `--trust-tools`, …) |
| **GitHub Copilot CLI** | MCP client (`~/.copilot/mcp-config.json`, `.mcp.json`, built-in GitHub MCP) | No official A2A support found in the CLI docs at the time of writing | ACP **agent**: `copilot --acp` (public preview; stdio by default, `--port` for TCP) |

So today your coding agents *are* ACP agents and MCP clients. To use an A2A agent from them, you bridge: wrap an A2A client in a skill script or an MCP tool (see [Example 4](#example-4-bridging-a2a-into-kiro-and-copilot)).

### Where it lives

| What | Where |
|---|---|
| An A2A agent's card | Served by the agent at `https://<host>/.well-known/agent-card.json` (not a file in your repo; our examples build it in code) |
| The course's A2A examples | [examples/protocols/a2a/](../examples/protocols/a2a/README.md): `csharp/server.cs`, `csharp/client.cs`, `python/server.py`, `python/client.py` |
| The course's ACP probe | [examples/protocols/acp/](../examples/protocols/acp/README.md): `csharp/acp-probe.cs`, `python/acp_probe.py` |
| JetBrains ACP agent list | `~/.jetbrains/acp.json` (from Kiro's ACP docs) |
| Zed ACP agent list | `agent_servers` in `~/.config/zed/settings.json` (from Kiro's ACP docs) |
| Kiro ACP sessions | `~/.kiro/sessions/cli/<id>.json` and `<id>.jsonl` |
| Copilot ACP sessions | `~/.copilot/session-state/<id>/` |
| Kiro CLI logs | `$TMPDIR/kiro-log/kiro-chat.log` (macOS), `$XDG_RUNTIME_DIR/kiro-log/kiro-chat.log` (Linux) |
| MCP config files | See [Chapter 08](08-mcp-servers.md#where-it-lives) |

On Windows, `~` means `%USERPROFILE%`. The editor-config paths above come from Kiro's docs, which only show the macOS/Linux form, so check your editor's own documentation for the Windows location.

### Using it in a single repo

Protocol *configuration* mostly lives outside the repo (editor settings, agent endpoints). What belongs in the repo:

- **A2A agents you build:** the agent code, like the examples, plus a test that fetches the card and sends one message.
- **Bridges:** a skill whose script calls a remote A2A agent ([Example 4](#example-4-bridging-a2a-into-kiro-and-copilot)).
- **MCP config** for the repo, as in [Chapter 08](08-mcp-servers.md).

The examples ship a [nuget.config](../examples/protocols/nuget.config) that only uses nuget.org, so they restore the same way on every machine.

### Using it in a VS Code workspace

VS Code's Copilot doesn't need ACP. Copilot is built into VS Code, and ACP exists for *other* editors to host agents. The official ACP client list shows VS Code support only through community extensions. Kiro's IDE is its own editor. Where ACP shines is **mixing and matching**: for example, JetBrains Rider driving `kiro-cli acp` (that's exactly what was running on the machine this course was tested on).

For A2A, workspaces don't matter: an A2A agent is a network service, found by URL.

### Sharing it across repos

- **A2A agents are shared by URL.** Deploy once, and any team's agent can read the card and call it. That's the point. Put it behind HTTPS and real auth (declared in the card's `securitySchemes`) before anyone outside your machine uses it.
- **ACP setups are per machine.** Each developer configures their editor to launch `kiro-cli acp` or `copilot --acp`. A short snippet in your team README is enough.
- **Bridge skills** travel like any other skill: sync them with the [sync script](../examples/sharing/sync-ai-config.cs) ([Chapter 11](11-where-files-live-and-sharing.md#example-1-syncing-a-shared-ai-config-repo)).

### Worked examples

#### Example 1: an A2A agent in C# and Python

The example agent is **Upgrade Advisor**. It has one skill, `classify-upgrade`: send `Newtonsoft.Json 12.0.3 -> 13.0.4` and it replies with the risk, using the same 🔴/🟠/🟡 scale as the [dependency-age-check skill](../examples/skills/dependency-age-check/SKILL.md). It's deterministic, with no LLM and no API keys, so you can focus on the protocol. Both servers expose the same card and give the same answers, so any client works with either.

| | C# | Python |
|---|---|---|
| SDK | NuGet `A2A.AspNetCore` / `A2A` **1.0.0-preview2** (preview only) | PyPI `a2a-sdk[http-server]` **1.1.5** + `uvicorn` |
| Server | [server.cs](../examples/protocols/a2a/csharp/server.cs), port 5100 | [server.py](../examples/protocols/a2a/python/server.py), port 5101 |
| Client | [client.cs](../examples/protocols/a2a/csharp/client.cs) | [client.py](../examples/protocols/a2a/python/client.py) |
| Run | `dotnet run --file server.cs` | `uv run server.py` (PEP 723 inline dependencies) or `pip install -r requirements.txt` |

**The C# server** (key lines). The agent is a class implementing `IAgentHandler`, and the card is plain C#:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:package A2A.AspNetCore@1.0.0-preview2
using A2A;
using A2A.AspNetCore;

var card = new AgentCard
{
    Name = "Upgrade Advisor",
    Version = "1.0.0",
    SupportedInterfaces = [new AgentInterface { Url = $"{baseUrl}/a2a", ProtocolBinding = ProtocolBindingNames.JsonRpc, ProtocolVersion = "1.0" }],
    Capabilities = new AgentCapabilities { Streaming = true, PushNotifications = false },
    Skills = [new AgentSkill { Id = "classify-upgrade", Name = "Classify upgrade", /* … */ }],
    // Description, DefaultInputModes, DefaultOutputModes … (see the file)
};

builder.Services.AddA2AAgent<UpgradeAdvisorAgent>(card);
var app = builder.Build();
app.MapA2A("/a2a");              // JSON-RPC endpoint
app.MapWellKnownAgentCard(card); // GET /.well-known/agent-card.json

sealed class UpgradeAdvisorAgent : IAgentHandler
{
    public async Task ExecuteAsync(RequestContext context, AgentEventQueue eventQueue, CancellationToken cancellationToken)
    {
        var reply = UpgradeClassifier.Classify(context.UserText);
        // Instant, stateless answer: reply with a Message rather than creating a Task.
        await new MessageResponder(eventQueue, context.ContextId).ReplyAsync(reply, cancellationToken);
    }
}
```

> ⚠️ **Watch out:** file-based apps default to native AOT, which turns off reflection-based JSON ([Chapter 04](04-agent-skills.md#writing-skill-scripts-as-c-file-based-apps)). Without a fix, the card endpoint returns HTTP 500. The server fixes it by giving ASP.NET Core the SDK's own source-generated serializers:
> `o.SerializerOptions.TypeInfoResolverChain.Insert(0, A2AJsonUtilities.DefaultOptions.TypeInfoResolver!)`.

**The Python server** (key lines). The agent is an `AgentExecutor`:

```python
class UpgradeAdvisorExecutor(AgentExecutor):
    async def execute(self, context: RequestContext, event_queue: EventQueue) -> None:
        reply = classify(context.get_user_input())
        await event_queue.enqueue_event(new_text_message(reply, context_id=context.context_id))

handler = DefaultRequestHandler(agent_executor=UpgradeAdvisorExecutor(),
                                task_store=InMemoryTaskStore(), agent_card=card)
routes = [*create_agent_card_routes(card),          # GET /.well-known/agent-card.json
          *create_jsonrpc_routes(handler, "/a2a")]  # POST /a2a
uvicorn.run(Starlette(routes=routes), host="localhost", port=port)
```

**The client** does three things: discover, pick an endpoint, send. In C#:

```csharp
var card = await new A2ACardResolver(new Uri(baseUrl)).GetAgentCardAsync();       // 1. discover
var endpoint = card.SupportedInterfaces.First(i => i.ProtocolBinding == ProtocolBindingNames.JsonRpc);
var response = await new A2AClient(new Uri(endpoint.Url)).SendMessageAsync(new SendMessageRequest   // 2. send
{
    Message = new Message { Role = Role.User, MessageId = Guid.NewGuid().ToString("N"), Parts = [Part.FromText(text)] },
});
var reply = response.PayloadCase == SendMessageResponseCase.Message                  // 3. Message or Task?
    ? TextOf(response.Message!.Parts) : TaskText(response.Task!);
```

**Run it.** Start both servers in two terminals, then try every combination:

```bash
cd examples/protocols/a2a/csharp && dotnet run --file server.cs     # terminal 1 → :5100
cd examples/protocols/a2a/python && uv run server.py                # terminal 2 → :5101

cd examples/protocols/a2a/csharp && dotnet run --file client.cs -- http://localhost:5101   # C# → Python
cd examples/protocols/a2a/python && uv run client.py http://localhost:5100                 # Python → C#
```

Real output (C# client → Python server):

```text
Agent card from http://localhost:5101/.well-known/agent-card.json
  Name:        Upgrade Advisor
  Description: Classifies a dependency upgrade as High (major), Medium (minor) or Low (patch) risk. Deterministic: no LLM, no API keys.
  Version:     1.0.0
  Endpoint:    JSONRPC http://localhost:5101/a2a (protocol 1.0)
  Skills:
    - classify-upgrade (Classify upgrade): Send '<package> <current> -> <target>' and get the upgrade risk: major = High, minor = Medium, patch = Low.
      e.g. Newtonsoft.Json 12.0.3 -> 13.0.4
      e.g. requests 2.31.0 -> 2.32.3

You:   Newtonsoft.Json 12.0.3 -> 13.0.4
Agent: 🔴 High: major upgrade (12 → 13). Read the migration guide before upgrading.
```

| Client ↓ / Server → | C# (:5100) | Python (:5101) |
|---|---|---|
| **C# client** | ✅ | ✅ |
| **Python client** | ✅ | ✅ |

All four combinations were verified, with 16 different inputs giving identical answers from both servers. That's the point of a protocol: the two SDKs share no code, only the spec.

**See the raw protocol with curl.** No SDK needed:

```bash
curl -s http://localhost:5101/.well-known/agent-card.json
curl -s -X POST http://localhost:5101/a2a -H 'Content-Type: application/json' -H 'A2A-Version: 1.0' \
  -d '{"jsonrpc":"2.0","id":1,"method":"SendMessage","params":{"message":{"role":"ROLE_USER","messageId":"msg-001","parts":[{"text":"requests 2.31.0 -> 2.32.3"}]}}}'
```

```text
{"result":{"message":{"messageId":"fa17c296-…","contextId":"9717dd50-…","role":"ROLE_AGENT",
  "parts":[{"text":"🟠 Medium: minor upgrade (2.31 → 2.32). New features; should be backward compatible."}]}},
 "id":1,"jsonrpc":"2.0"}
```

(The response is wrapped across lines and the IDs are shortened here; both are fresh random values on every call.)

Swap `SendMessage` for `SendStreamingMessage` and you get the same answer as a Server-Sent Events stream (`Content-Type: text/event-stream`). The [A2A example README](../examples/protocols/a2a/README.md) has every captured request and response.

#### Example 2: talk to a coding agent the way an editor does (ACP)

The [ACP probe](../examples/protocols/acp/README.md) is a tiny ACP client. It starts the agent as a child process, sends `initialize` (and, with `--new-session`, `session/new`), prints what the agent reports, then closes stdin to say goodbye. It **never sends `session/prompt`**, so no model runs and no credits are used.

| | C# | Python |
|---|---|---|
| File | [acp-probe.cs](../examples/protocols/acp/csharp/acp-probe.cs) (no packages) | [acp_probe.py](../examples/protocols/acp/python/acp_probe.py) (standard library only) |
| Run | `dotnet run --file csharp/acp-probe.cs -- --new-session` | `python3 python/acp_probe.py --new-session` |

The `initialize` exchange with `kiro-cli acp`, as logged with `--verbose`:

```text
--> {"jsonrpc":"2.0","id":0,"method":"initialize","params":{"protocolVersion":1,"clientCapabilities":{"fs":{"readTextFile":false,"writeTextFile":false},"terminal":false},"clientInfo":{"name":"acp-probe","title":"ACP Probe (AI Primer)","version":"1.0.0"}}}
<-- {"jsonrpc":"2.0","result":{"protocolVersion":1,"agentCapabilities":{"loadSession":true,"promptCapabilities":{"image":true,"audio":false,"embeddedContext":false},"mcpCapabilities":{"http":true,"sse":false},"sessionCapabilities":{},"auth":{}},"authMethods":[],"agentInfo":{"name":"Kiro CLI Agent","title":"Kiro CLI Agent","version":"2.24.1"}},"id":0}
```

The same probe against both agents (summaries from real runs, both agents logged in):

| | `kiro-cli acp` (2.24.1) | `copilot --acp` (1.0.89-5) |
|---|---|---|
| Protocol version | 1 | 1 |
| `loadSession` | true | true |
| Images in prompts | yes | yes |
| MCP over HTTP / SSE | yes / no | yes / yes |
| Auth methods | none advertised | `copilot-login` ("Run `copilot login` in the terminal") |
| `session/new` returns | session ID, modes (`kiro_default`, `kiro_planner`, `kiro_guide`), models | session ID, modes (agent, plan, autopilot), config options |
| Early notification | sometimes `_kiro.dev/subagent/list_update` | `available_commands_update` before the `session/new` reply |

That last row is a real-world lesson: **notifications can arrive before the response you're waiting for.** A client must read messages until it sees the one whose `id` matches its request. Both probes do exactly that.

#### Example 3: host Kiro in another editor

From Kiro's ACP docs. Use the **full path** to `kiro-cli`, because editors often don't inherit your shell's `PATH`.

**JetBrains** (`~/.jetbrains/acp.json`):

```json
{ "agent_servers": { "Kiro Agent": { "command": "/full/path/to/kiro-cli", "args": ["acp"] } } }
```

**Zed** (`agent_servers` in `~/.config/zed/settings.json`):

```json
"agent_servers": { "Kiro Agent": { "type": "custom", "command": "~/.local/bin/kiro-cli", "args": ["acp"], "env": {} } }
```

Add `"--agent", "reviewer"` to `args` to start with one of your custom agents ([Chapter 06](06-custom-agents.md)). Copilot's equivalent is `copilot --acp`. It's in public preview, and settings that `session/new` can't carry (such as `--available-tools` or `--effort`) must be passed when the server starts.

#### Example 4: bridging A2A into Kiro and Copilot

Neither Kiro nor Copilot CLI documents built-in A2A support at the time of writing. But they both run skills, and a skill can run a script, so **a skill is a perfectly good A2A bridge**. This is a course suggestion, not a vendor feature. The skill below reuses the example client unchanged:

```markdown
---
name: ask-upgrade-advisor
description: Ask the team's Upgrade Advisor agent (A2A) how risky a dependency upgrade is. Use when someone asks whether upgrading a package from one version to another is safe.
---
# Ask the Upgrade Advisor

1. Build the question as `<package> <current> -> <target>`, e.g. `Serilog 3.1.1 -> 4.0.0`.
2. Run `dotnet run --file scripts/client.cs -- $UPGRADE_ADVISOR_URL "<question>"`
   (or `uv run scripts/client.py $UPGRADE_ADVISOR_URL "<question>"`).
3. Report the agent's answer and say it came from the Upgrade Advisor.
```

Now your coding agent (MCP client, ACP agent) can delegate to a remote agent (A2A) through a skill ([Chapter 04](04-agent-skills.md)). That's all three protocols in one flow. It also turns the [agentic design patterns](16-agentic-design-patterns.md) into cross-team patterns: routing and orchestrator-workers work the same when some of the workers live behind A2A.

### When to use it (and when not to)

| You want to… | Use |
|---|---|
| Give an agent a tool, an API or data | **MCP** ([Chapter 08](08-mcp-servers.md)) |
| Let agents owned by **different teams, vendors or organisations** delegate to each other, without seeing each other's internals | **A2A** |
| Coordinate agents **inside one tool or process** | Neither: use sub-agents, handoffs or a workflow graph ([Chapter 14](14-agent-graphs.md)) |
| Use your coding agent from an editor it doesn't ship with (Zed, JetBrains, Neovim) | **ACP** |
| Build a new agent-to-agent REST API on IBM's Agent Communication Protocol | Don't: it merged into A2A. Use A2A |

A good rule of thumb: if you control both agents and they run in the same harness, A2A is overhead. A2A earns its keep at **boundaries**: across teams, across languages, across companies.

### Common pitfalls

| Pitfall | What happens | Fix |
|---|---|---|
| Mixing up the two ACPs | You read IBM REST docs while configuring Zed | Agent **Client** Protocol = editor ↔ agent; the other one is now A2A |
| Old A2A tutorials | `message/send` gets `-32601 Method not found` | A2A 1.0 uses `SendMessage`, `SendStreamingMessage`, … |
| Missing `A2A-Version` header | The Python server replies `-32009` "version '0.3' is not supported" | Send `A2A-Version: 1.0` (the SDK clients do it for you) |
| Assuming lenient servers are right | The .NET preview accepted calls with no version header; others won't | Code to the spec, not to one server's behaviour |
| Preview SDK drift | The .NET SDK is **1.0.0-preview2**, and its "list push configs" method name differs from the spec and Python | Pin versions; test across languages like the four-way matrix |
| AOT JSON in file-based apps | The agent card endpoint returns HTTP 500 | Insert the SDK's `TypeInfoResolver` (see Example 1) |
| No auth on a real A2A agent | Anyone who finds the URL can use it | HTTPS plus `securitySchemes` in the card; the server must authenticate every request |
| Unvalidated push-notification URLs | SSRF: your agent can be made to POST to internal hosts | The spec says to validate webhook URLs (for example, reject private IP ranges and localhost) |
| Printing to stdout in an ACP agent | The editor sees garbage instead of JSON-RPC | Only protocol messages go to stdout; logs go to stderr |
| Relying on docs examples for Kiro ACP | Kiro's docs mention `session/notification` and a `content` field; the spec says `session/update` and `prompt` | Follow the ACP spec, and verify with the probe's `--verbose` |

## 🛠️ Try it yourself

1. **Run the four-way matrix.** Start both A2A servers, then run both clients against both servers. **Expected:** four identical 🔴 High answers for `Newtonsoft.Json 12.0.3 -> 13.0.4`.
2. **Break the version header.** Repeat the curl `SendMessage` call against the Python server *without* `-H 'A2A-Version: 1.0'`. **Expected:** error `-32009`. Now try the C# server. What do you notice, and why is it risky to rely on it?
3. **Add a skill to the agent card.** In both servers, add a second skill, `explain-semver`, that explains major/minor/patch in one sentence. Restart and run a client. **Expected:** both cards list two skills, and the clients print them.
4. **Probe your agents.** Run `dotnet run --file csharp/acp-probe.cs -- --new-session` in `examples/protocols/acp`, then with `--agent-cmd "copilot --acp"`. Compare the capabilities with the table in Example 2.
5. **Stretch: build the bridge skill** from Example 4 in `.kiro/skills/` or `.github/skills/`, copy `client.cs` into its `scripts/` folder, and ask your agent: *"Is upgrading Serilog from 3.1.1 to 4.0.0 risky?"*

## 🧠 Quiz

**1. In one line each: what do MCP, A2A and ACP connect?**

<details><summary>Show answer</summary>

MCP: an agent to tools and data. A2A: an agent to another agent. ACP (Agent Client Protocol): an editor to a coding agent.

</details>

**2. A blog post says "ACP is a REST protocol for agents to talk to each other". Is it wrong?**

<details><summary>Show answer</summary>

It describes IBM's Agent **Communication** Protocol, which merged into A2A in August 2025 (its repo is archived). The ACP that `kiro-cli acp` and `copilot --acp` speak is the Agent **Client** Protocol: JSON-RPC over stdio between an editor and an agent. So the post is outdated rather than wrong, and today you'd use A2A for that job.

</details>

**3. Where does an A2A client look first to learn what a remote agent can do, and what does it find there?**

<details><summary>Show answer</summary>

`https://<host>/.well-known/agent-card.json`, the Agent Card. It has the name, description, version, `supportedInterfaces` (endpoint URL, binding such as `JSONRPC`, protocol version), `capabilities` (streaming, push notifications), `skills`, and `securitySchemes` for auth.

</details>

**4. Your A2A agent answers instantly. Should `SendMessage` return a Message or a Task?**

<details><summary>Show answer</summary>

A Message: it's a simple interaction with nothing to track. Return a Task for long-running or multi-step work, so the client can poll it, stream updates over SSE or get a push notification, and collect artifacts. The Upgrade Advisor returns a Message.

</details>

**5. Two agents in your own Kiro setup need to cooperate: a planner and a reviewer. Should you connect them with A2A?**

<details><summary>Show answer</summary>

No. Inside one tool, use sub-agents, handoffs or a graph ([Chapter 14](14-agent-graphs.md)). A2A earns its keep across boundaries: different teams, vendors, languages or organisations, where each agent stays opaque.

</details>

## ✅ What you've learned

- MCP connects agents to tools, A2A connects agents to agents, and ACP connects editors to agents. They're complementary layers.
- "ACP" is ambiguous: the Agent Client Protocol is active, and IBM's Agent Communication Protocol is now part of A2A.
- A2A's building blocks: the Agent Card at a well-known URL, skills, messages and parts, tasks and artifacts, with SSE streaming and push notifications.
- You ran the same A2A agent in C# and Python and proved all four client/server combinations interoperate.
- You spoke ACP to `kiro-cli acp` and `copilot --acp` like an editor does, and saw how to host Kiro in JetBrains or Zed.
- How to bridge A2A into your coding agent with a skill, and when *not* to use A2A at all.

## 🔗 References

- [A2A Protocol specification](https://a2a-protocol.org/latest/specification/): the v1.0 spec: Agent Card, tasks, messages, bindings, security
- [What's new in A2A v1.0](https://a2a-protocol.org/latest/whats-new-v1/): the breaking changes from 0.3 (method names, enums, `supportedInterfaces`)
- [A2A and MCP](https://a2a-protocol.org/latest/topics/a2a-and-mcp/): how the two protocols complement each other (vertical vs horizontal)
- [A2A SDKs](https://a2a-protocol.org/latest/sdk/): official SDKs, including Python and .NET
- [a2aproject on GitHub](https://github.com/a2aproject): spec, SDKs (`a2a-python`, `a2a-dotnet`) and samples
- [Linux Foundation launches the Agent2Agent project](https://www.linuxfoundation.org/press/linux-foundation-launches-the-agent2agent-protocol-project-to-enable-secure-intelligent-communication-between-ai-agents): governance and history
- [Agent Client Protocol: introduction](https://agentclientprotocol.com/get-started/introduction) and [protocol overview](https://agentclientprotocol.com/protocol/v1/overview): the editor ↔ agent protocol
- [ACP clients](https://agentclientprotocol.com/get-started/clients) and [ACP agents](https://agentclientprotocol.com/get-started/agents): who supports it
- [Kiro CLI and ACP](https://kiro.dev/docs/cli/acp/): `kiro-cli acp`, JetBrains and Zed setup, Kiro extensions
- [Copilot CLI ACP server](https://docs.github.com/en/copilot/reference/copilot-cli-reference/acp-server): `copilot --acp` (public preview), stdio and TCP modes
- [ACP joins forces with A2A (LF AI & Data)](https://lfaidata.foundation/communityblog/2025/08/29/acp-joins-forces-with-a2a-under-the-linux-foundations-lf-ai-data/): IBM's Agent Communication Protocol merging into A2A
- [MCP transports](https://modelcontextprotocol.io/specification/2025-06-18/basic/transports): stdio and Streamable HTTP, for comparison

## 🌟 The takeaway

> Tools, teammates and screens: MCP plugs in the tools, A2A lets agents work with other teams' agents, and ACP lets you drive any agent from any editor. Pick the right one, and your agents stop being islands.

---

[⬅️ Previous](08-mcp-servers.md) · [🏠 Contents](../README.md) · [Next ➡️](10-spec-driven-development.md)
