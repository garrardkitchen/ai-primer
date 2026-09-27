# A2A example: the Upgrade Advisor agent

A tiny [Agent2Agent (A2A)](https://a2a-protocol.org/latest/specification/) agent with one skill, `classify-upgrade`. You send it a dependency upgrade such as `Newtonsoft.Json 12.0.3 -> 13.0.4` and it replies with the risk, using the same High/Medium/Low rule as the course's `dependency-age-check` skill:

| You send | Agent replies |
|---|---|
| `Newtonsoft.Json 12.0.3 -> 13.0.4` | `🔴 High: major upgrade (12 → 13). Read the migration guide before upgrading.` |
| `requests 2.31.0 -> 2.32.3` | `🟠 Medium: minor upgrade (2.31 → 2.32). New features; should be backward compatible.` |
| `serilog 3.1.0 -> 3.1.1` | `🟡 Low: patch upgrade (3.1.0 → 3.1.1). Bug fixes only; usually safe.` |
| `Polly 8.4.0 -> 8.4.0` | `✅ Already current (8.4.0). Nothing to do.` |
| `lodash 4.17.21 -> 4.17.20` | `⚠️ Downgrade (4.17.21 → 4.17.20). Did you swap the versions?` |
| `hello` | `❓ Sorry, I couldn't read that. Send one upgrade like: Newtonsoft.Json 12.0.3 -> 13.0.4` |

It is deterministic: no LLM and no API keys. The package name is optional, `→` works as well as `->`, a leading `v` is ignored, and pre-release tags such as `-preview2` are ignored when comparing (for example, `1.0.0-preview -> 1.0.0-preview2` is reported as a Low pre-release change).

The same agent exists twice, once in C# and once in Python. Any client can talk to either server because they both speak A2A 1.0.

```text
a2a/
├── csharp/server.cs     A2A server, ASP.NET Core + A2A.AspNetCore   (default port 5100)
├── csharp/client.cs     A2A client: read the Agent Card, send one message
├── python/server.py     A2A server, a2a-sdk + Starlette + uvicorn     (default port 5101)
├── python/client.py     A2A client: same behaviour as client.cs
└── python/requirements.txt   pinned versions for pip users
```

## Versions (verified together)

| Piece | Version |
|---|---|
| A2A protocol | 1.0 (sent as the `A2A-Version: 1.0` header) |
| .NET SDK | NuGet `A2A` and `A2A.AspNetCore` **1.0.0-preview2** (preview only), .NET SDK 10.0.200 |
| Python SDK | PyPI `a2a-sdk[http-server]` **1.1.5**, `uvicorn` 0.54.0, Python 3.14.2, uv 0.11.2 |

The C# files restore from nuget.org only, using [`../nuget.config`](../nuget.config), so private feeds on your machine can't break the restore.

## Run it

You need two terminals: one runs a server, the other runs a client.

**C# server** (needs the .NET 10 SDK):

```bash
cd csharp
dotnet run --file server.cs                  # http://localhost:5100
dotnet run --file server.cs -- --port 5200   # or: A2A_PORT=5200 dotnet run --file server.cs
```

**Python server** (needs [uv](https://docs.astral.sh/uv/), which reads the pinned dependencies from the script header):

```bash
cd python
uv run server.py                  # http://localhost:5101
uv run server.py --port 5201      # or: A2A_PORT=5201 uv run server.py
```

If you use pip instead of uv: `python -m venv .venv`, activate it, run `pip install -r requirements.txt`, then `python server.py`.

**Clients.** Both clients take two optional arguments: the agent's base URL (default `http://localhost:5100`) and the message to send (default `Newtonsoft.Json 12.0.3 -> 13.0.4`).

```bash
cd csharp && dotnet run --file client.cs -- http://localhost:5101 "requests 2.31.0 -> 2.32.3"
cd python && uv run client.py http://localhost:5100 "serilog 3.1.0 -> 3.1.1"
```

Stop a server with Ctrl+C.

## Cross-language matrix

Each cell was run on 27 Sep 2026, with the default message and both servers running at the same time.

| Client ↓ / Server → | C# server (:5100) | Python server (:5101) |
|---|---|---|
| **C# client** | ✅ | ✅ |
| **Python client** | ✅ | ✅ |

All four runs printed the same thing, apart from the port. Here is the C# client talking to the Python server, captured verbatim:

```text
$ dotnet run --file client.cs -- http://localhost:5101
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

I also sent 16 text inputs to both servers: the ones in the table above plus edge cases such as empty text, whitespace, a missing target version and five-part versions. The two servers gave identical replies to every input. A message that contained only a data part (no text) got the same `❓` reply from both.

## Under the hood: raw HTTP with curl

A2A is plain HTTP and JSON, so you can talk to either server with `curl`.

### 1. Discovery: fetch the Agent Card

Every A2A server publishes its Agent Card at `/.well-known/agent-card.json`:

```bash
curl -s http://localhost:5100/.well-known/agent-card.json
```

C# server (captured output):

```json
{"name":"Upgrade Advisor","description":"Classifies a dependency upgrade as High (major), Medium (minor) or Low (patch) risk. Deterministic: no LLM, no API keys.","version":"1.0.0","supportedInterfaces":[{"url":"http://localhost:5100/a2a","protocolBinding":"JSONRPC","protocolVersion":"1.0"}],"capabilities":{"streaming":true,"pushNotifications":false},"skills":[{"id":"classify-upgrade","name":"Classify upgrade","description":"Send '<package> <current> -> <target>' and get the upgrade risk: major = High, minor = Medium, patch = Low.","tags":["dependencies","semver","upgrades"],"examples":["Newtonsoft.Json 12.0.3 -> 13.0.4","requests 2.31.0 -> 2.32.3"]}],"defaultInputModes":["text/plain"],"defaultOutputModes":["text/plain"]}
```

Python server (`curl -s http://localhost:5101/.well-known/agent-card.json`), captured output. It has the same fields in a different order:

```json
{"name":"Upgrade Advisor","description":"Classifies a dependency upgrade as High (major), Medium (minor) or Low (patch) risk. Deterministic: no LLM, no API keys.","supportedInterfaces":[{"url":"http://localhost:5101/a2a","protocolBinding":"JSONRPC","protocolVersion":"1.0"}],"version":"1.0.0","capabilities":{"streaming":true,"pushNotifications":false},"defaultInputModes":["text/plain"],"defaultOutputModes":["text/plain"],"skills":[{"id":"classify-upgrade","name":"Classify upgrade","description":"Send '<package> <current> -> <target>' and get the upgrade risk: major = High, minor = Medium, patch = Low.","tags":["dependencies","semver","upgrades"],"examples":["Newtonsoft.Json 12.0.3 -> 13.0.4","requests 2.31.0 -> 2.32.3"]}]}
```

### 2. Send a message: JSON-RPC `SendMessage`

The card's `supportedInterfaces[0].url` tells you where to POST. The request body is JSON-RPC 2.0:

```bash
curl -s -X POST http://localhost:5100/a2a \
  -H 'Content-Type: application/json' -H 'A2A-Version: 1.0' \
  -d '{"jsonrpc":"2.0","id":1,"method":"SendMessage","params":{"message":{"role":"ROLE_USER","messageId":"msg-001","parts":[{"text":"requests 2.31.0 -> 2.32.3"}]}}}'
```

C# server response (captured; .NET escapes the emoji as `\uD83D\uDFE0`, which is valid JSON and decodes to 🟠):

```json
{"jsonrpc":"2.0","id":1,"result":{"message":{"role":"ROLE_AGENT","parts":[{"text":"\uD83D\uDFE0 Medium: minor upgrade (2.31 → 2.32). New features; should be backward compatible."}],"messageId":"82fcce99502049f8899a3069c3a0f3d0","contextId":"33497073d49248fead5cac99ed86ac1b"}}}
```

Python server response (same request sent to port 5101, captured):

```json
{"result":{"message":{"messageId":"c3b856d7-7ca4-40ad-8b80-47071f35bcf9","contextId":"7254cb5f-ce60-4c36-9597-1f643f4565af","role":"ROLE_AGENT","parts":[{"text":"🟠 Medium: minor upgrade (2.31 → 2.32). New features; should be backward compatible."}]}},"id":1,"jsonrpc":"2.0"}
```

The `result` is a Message rather than a Task. The job finishes instantly, so there is nothing to track, and the spec allows an agent to answer with either. Real clients should handle both, and the two clients here do.

### Gotchas we hit (and fixed)

- **Send the `A2A-Version: 1.0` header.** The Python 1.1.5 server treats a missing header as v0.3 and rejects the call with `{"error":{"code":-32009,"message":"A2A version '0.3' is not supported by this handler. Expected version '1.0'."...}}`. The .NET preview2 server accepts a call without the header. Both SDK clients send the header automatically.
- **v0.3 method names are gone.** `message/send` returns `-32601` (method not found) from both servers. Use `SendMessage`.
- **C# file-based apps turn on Native AOT by default** (`PublishAot=true`), which switches off reflection-based JSON. Without a fix, `GET /.well-known/agent-card.json` returned HTTP 500 (`JsonTypeInfo metadata for type 'A2A.AgentCard' was not provided`). `server.cs` fixes this by giving ASP.NET Core the SDK's source-generated serializers through `A2AJsonUtilities.DefaultOptions.TypeInfoResolver`. The other option is `#:property PublishAot=false`.

## Security note

These servers have **no authentication** and listen on `localhost` only, which is fine for learning. A real A2A agent should declare `securitySchemes` and `securityRequirements` in its Agent Card, check credentials on every request and run over HTTPS (spec §7).
