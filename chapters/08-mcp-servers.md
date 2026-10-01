# Chapter 08: MCP servers

> **Level:** 🟡 Intermediate · **Time:** ~45 min · **Applies to:** GitHub Copilot (VS Code, CLI, cloud agent) · Kiro · Claude Code (partial)
>
> **Prerequisites:** [Chapter 06](06-custom-agents.md), [Chapter 07](07-hooks.md)
>
> **Stage:** 🟠 Advanced ([stage guide](../stages/advanced/README.md))

Your agent can read your repo, but it can't read the latest .NET docs, your GitLab issues or a running browser. MCP servers plug those in, and in this chapter you'll connect the Microsoft Learn docs server to Copilot and Kiro with a few lines of JSON.

## 🎯 What you will learn

- You will be able to explain what MCP is: servers, tools, resources, prompts, and the stdio vs HTTP transports.
- You will be able to configure the same server in VS Code, Copilot CLI, the GitHub cloud agent and Kiro, side by side.
- You will be able to add, approve, limit and disable MCP tools in each tool.
- You will be able to pick useful servers for a C# developer (Microsoft Learn, GitHub, GitLab, Playwright).
- You will be able to keep MCP secure: secrets, privileges and least-privilege tool lists.

## 💡 Why it's important

Before: you ask "What's the recommended way to add rate limiting in ASP.NET Core on .NET 10?" and the model answers from training data that may be a year old. After: the agent calls the Microsoft Learn MCP server, reads the current docs page, and answers with a link. Same for "Pick up GitLab issue 42": with the GitLab server connected, the agent reads the issue itself instead of you pasting it in.

## 📖 Content

### What it is

The [Model Context Protocol (MCP)](../appendices/b-glossary.md#mcp) is an open, client-server protocol for giving agents extra capabilities. Your agent (Copilot, Kiro, Claude Code) is the **client**. An [MCP server](../appendices/b-glossary.md#mcp-server) is a small program or web endpoint that offers:

| Capability | What it is | Example |
|---|---|---|
| **Tools** | Actions the model can call | `search_docs`, `get_issue` |
| **Resources** | Data you can attach as context | a file, a schema, a record |
| **Prompts** | Reusable prompt templates | in VS Code: `/<server>.<prompt>` |

Servers talk over one of two transports:

- **[stdio](../appendices/b-glossary.md#stdio)**: your tool launches a local process (`npx`, `uvx`, `dotnet`, …) and talks to it over stdin/stdout. It runs on your machine with your privileges.
- **HTTP**: your tool calls a remote URL. The starter repo's servers are both remote HTTP endpoints, so there's nothing to install.

```mermaid
flowchart LR
  A[Agent<br/>MCP client] -->|stdio| L[Local server<br/>npx / uvx process]
  A -->|HTTPS| R1[Microsoft Learn<br/>learn.microsoft.com/api/mcp]
  A -->|HTTPS + OAuth| R2[GitLab<br/>gitlab.com/api/v4/mcp]
```

MCP is how you build Anthropic's [augmented LLM](../appendices/b-glossary.md#augmented-llm) (a model plus retrieval, tools and memory) from [Chapter 06](06-custom-agents.md).

### Where it lives

| Scope | Tool | Windows | macOS / Linux |
|---|---|---|---|
| Repo | VS Code (Local) | `.vscode\mcp.json` | `.vscode/mcp.json` |
| Repo | Portable (VS Code, Copilot CLI, Agent Host) | `.mcp.json` at the root | `.mcp.json` at the root |
| Repo | Copilot CLI | `.github\mcp.json` | `.github/mcp.json` |
| Repo | Kiro | `.kiro\settings\mcp.json` | `.kiro/settings/mcp.json` |
| Repo | GitHub cloud agent | repo **Settings → Copilot → MCP servers** | same |
| User | VS Code | **MCP: Open User Configuration** (profile `mcp.json`) | same |
| User | Copilot CLI / Agent Host | `%USERPROFILE%\.copilot\mcp-config.json` | `~/.copilot/mcp-config.json` |
| User | Kiro | `%USERPROFILE%\.kiro\settings\mcp.json` (inferred) | `~/.kiro/settings/mcp.json` |
| Agent | Copilot | `mcp-servers` in an `.agent.md` | same |
| Agent | Kiro | `mcpServers` in the agent JSON | same |

> ⚠️ **Watch out:** Copilot CLI does **not** read `.vscode/mcp.json`. The VS Code Agent Host only sees `.vscode/mcp.json` servers that VS Code forwards (not ones using `${input:...}`); natively it reads `.mcp.json` and `~/.copilot/mcp-config.json`.

### Configuring it, tool by tool

The formats are close but not identical. The biggest trap is the top-level key.

| | VS Code `.vscode/mcp.json` | `.mcp.json`, Copilot CLI, cloud agent | Kiro `mcp.json` |
|---|---|---|---|
| Top-level key | `servers` | `mcpServers` | `mcpServers` |
| Transport | `type`: `stdio` or `http` | `type`: `local`/`stdio`, `http`, `sse` (**required** on the cloud agent) | no `type` field: `command` for a local server, `url` for a remote one |
| Secrets | `inputs` + `${input:id}`, `envFile` | `env`; cloud agent: `COPILOT_MCP_` secrets | `env` with `${ENV_VAR}` |
| Limit tools | **Configure Tools**; an agent's `tools` list | `tools` list (**required** on the cloud agent) | `disabledTools`, `autoApprove` |
| Turn off | remove the entry | remove the entry | `"disabled": true` |

**VS Code.** stdio servers take `command`, `args`, `cwd`, `env`, `envFile`; HTTP servers take `url`, `headers`, `oauth`. `inputs` prompt you for secrets once, so nothing sensitive lands in the file:

```json
{
  "inputs": [{ "type": "promptString", "id": "api-key", "description": "API key", "password": true }],
  "servers": {
    "memory": { "type": "stdio", "command": "npx", "args": ["-y", "@modelcontextprotocol/server-memory"],
                "env": { "API_KEY": "${input:api-key}" } }
  }
}
```

Useful commands: **MCP: Add Server**, **MCP: List Servers**, **MCP: Reset Trust**, and the `@mcp` gallery in the Extensions view. `chat.mcp.autostart` (`never`, `onlyNew`, `newAndOutdated` default) controls restarts, and `chat.mcp.discovery.enabled` imports servers from Claude Desktop, Copilot CLI, Cursor and Windsurf. Attach resources with **Add Context → MCP Resources**. Workspace servers inherit Workspace Trust.

**Copilot CLI.** Fields are `type`, `command`, `args`, `tools` (`["*"]` for all), `env`, `cwd`, `timeout`, `url`, `headers`. It reads `.mcp.json` (from cwd up to the git root), `.github/mcp.json` and `~/.copilot/mcp-config.json`; priority is `--additional-mcp-config` > plugins > workspace > user.

```bash
copilot mcp add memory -- npx -y @modelcontextprotocol/server-memory   # add a stdio server
copilot -p "..." --allow-all-tools --deny-tool='MyMCP(denied_tool)'     # headless, but block one MCP tool
```

Inside a session, `/mcp [list|add|edit|auth|search]` manages servers. A GitHub MCP server is built in (`--disable-builtin-mcps` turns it off; `--add-github-mcp-toolset` and `--enable-all-github-mcp-tools` widen it). Workspace MCP needs folder trust; for `-p` runs in an untrusted folder you'd need `GITHUB_COPILOT_PROMPT_MODE_WORKSPACE_MCP=true`.

**GitHub cloud agent (and code review).** Paste JSON in repo **Settings → Copilot → MCP servers** and click "Save MCP configuration". `type` and `tools` are required, and secrets must be Agents secrets or variables prefixed `COPILOT_MCP_` (e.g. `$COPILOT_MCP_API_KEY`). The GitHub and Playwright servers are on by default (GitHub with a read-only token for the current repo). Know the limits:

- Tools only: no resources or prompts.
- No OAuth remote servers.
- Tools run **without approval**, so allow-list read-only tools rather than `"*"`.
- Code review needs `annotations.readOnlyHint: true` on each tool.
- Extra dependencies go in `.github/workflows/copilot-setup-steps.yml`; check the "Start MCP Servers" step in the session log.

To convert a `.vscode/mcp.json`: add `tools`, and replace `inputs`/`envFile` with `env`.

**Kiro.** Workspace and user files merge (workspace wins); an agent's own `mcpServers` beat both. Same-name servers override; different names add up. An agent's `includeMcpJson` decides whether it sees `mcp.json` at all.

```json
{"mcpServers": {
  "local":  {"command": "uvx", "args": ["mcp-server-fetch"], "env": {"TOKEN": "${GITHUB_TOKEN}"},
             "disabled": false, "autoApprove": ["tool_a"], "disabledTools": ["tool_b"]},
  "remote": {"url": "https://example.com/mcp", "headers": {"Authorization": "Bearer ..."},
             "oauth": {"clientId": "...", "redirectUri": "127.0.0.1:7778"}, "oauthScopes": ["read"]}
}}
```

- `autoApprove: ["*"]` approves every tool from that server (use sparingly).
- Remote servers need HTTPS (plain HTTP only for localhost).
- Agent-level entries also accept `timeout` (stdio handshake, default 60000 ms) and `requestTimeout` (default 120000 ms).

```bash
kiro-cli mcp add --name fetch --scope workspace --command uvx --args mcp-server-fetch   # or --url for HTTP
kiro-cli mcp list        # also remove | import | status
kiro-cli mcp add --name microsoft-learn --url https://learn.microsoft.com/api/mcp --agent planner   # one agent only
```

`/mcp` shows server status in chat. In the IDE, use **Kiro: Open workspace MCP config (JSON)** or **Kiro: Open user MCP config (JSON)**; saving reconnects. Headless runs can add `--require-mcp-startup`, which exits with code 3 if a server fails. In agent JSON, reference MCP tools as `@server` or `@server/tool` in `tools` and `allowedTools`.

**Claude Code.** The starter repo ships a root `.mcp.json` because it's the portable `mcpServers` format that VS Code documents and Copilot CLI reads. This course's research didn't cover Claude Code's MCP docs, so check the Claude Code documentation on code.claude.com before assuming it reads the same file.

### Using it in a single repo

The starter repo ships three configs, one per format.

[.vscode/mcp.json](../examples/starter-repo/.vscode/mcp.json) (VS Code Local):

```json
{
  "servers": {
    "microsoft-learn": { "type": "http", "url": "https://learn.microsoft.com/api/mcp" },
    "gitlab": {
      "type": "http",
      "url": "https://gitlab.com/api/v4/mcp",
      "headers": { "X-Gitlab-Mcp-Server-Tool-Name-Prefix": "gitlab_" }
    }
  }
}
```

[.kiro/settings/mcp.json](../examples/starter-repo/.kiro/settings/mcp.json) (Kiro) has the same two servers under `mcpServers`, with no `type`, and GitLab switched off until you need it:

```json
"gitlab": {
  "url": "https://gitlab.com/api/v4/mcp",
  "headers": { "X-Gitlab-Mcp-Server-Tool-Name-Prefix": "gitlab_" },
  "disabled": true
}
```

[.mcp.json](../examples/starter-repo/.mcp.json) (Copilot CLI and Agent Host) only has Microsoft Learn, with `"type": "http"` and `"tools": ["*"]`.

No secrets appear in any of them: Microsoft Learn needs no auth, and GitLab uses OAuth in the browser. That's what makes them safe to commit.

> 💡 **Tip:** to reuse a VS Code config in Copilot CLI, convert it: `jq '{mcpServers: .servers}' .vscode/mcp.json > .mcp.json`.

### Using it in a VS Code workspace

In the Kiro IDE, all roots' servers start at launch, the last root wins a name clash, and every server's working directory is the first root. Prefix server names per root (`frontend-github`, `api-github`) to avoid clashes. VS Code discovery rules for multi-root are in [Chapter 11](11-where-files-live-and-sharing.md).

### Sharing it across repos

Put servers you want everywhere in your user config (`~/.copilot/mcp-config.json`, `~/.kiro/settings/mcp.json`, or VS Code's user `mcp.json`, which Settings Sync can roam under "MCP Servers"). Kiro **Powers** bundle MCP servers with skills and steering and activate on keywords, so their tools don't load up front; installed powers live in `~/.kiro/powers/`. For org-wide options, see [Chapter 11](11-where-files-live-and-sharing.md).

### Worked examples

**1. Ask the docs.** With `microsoft-learn` running, ask either tool:

```text
Using the Microsoft Learn MCP server, find the current guidance for rate limiting
in ASP.NET Core minimal APIs and propose a change to src/TodoApi/Program.cs. Cite the page.
```

Expected: the agent calls a Microsoft Learn tool (you'll see the tool call and may be asked to approve it), then proposes a change with a learn.microsoft.com link.

**2. Turn on GitLab.** The official GitLab MCP server is **Beta**. Before it works:

- An owner must enable "Allow access to the MCP server" on the top-level group (GitLab.com) or the instance (self-managed).
- Auth is OAuth 2.0 Dynamic Client Registration, so the first call opens a browser sign-in.
- The `X-Gitlab-Mcp-Server-Tool-Name-Prefix: gitlab_` header prefixes every tool name, which keeps them distinct from GitHub's.
- In Kiro, set `"disabled": false`. In VS Code it's already on.

Then try: "Using GitLab, summarise issue 42 in group/project and list its acceptance criteria." [Chapter 12](12-automations.md) automates the rest of the story workflow. The cloud agent can't use GitLab's server, because it doesn't support OAuth remote servers.

**3. Useful servers for a C# developer.**

| Server | Transport | Auth | Where it helps |
|---|---|---|---|
| Microsoft Learn (`https://learn.microsoft.com/api/mcp`) | HTTP | none | current .NET, Azure and C# docs |
| GitHub | built into Copilot CLI and the cloud agent | GitHub token | issues, PRs, code search |
| GitLab (`https://gitlab.com/api/v4/mcp`) | HTTP | OAuth | issues, MRs, pipelines (Beta) |
| Playwright | on by default in the cloud agent | — | driving a browser to test your UI |

GitLab's default toolsets are `core`, `merge_requests`, `work_items`, `repository` and `ci`. From GitLab 19.5 you can choose toolsets with the `X-Gitlab-Enabled-Mcp-Server-Toolsets` header (behind a feature flag). `glab mcp serve` also exists, but it's marked experimental.

### Keeping tool counts sane

Every tool's name and description costs [tokens](../appendices/b-glossary.md#token) in every request, and too many similar tools confuse the model. VS Code allows at most **128 tools per request**. Ways to trim:

| Tool | How |
|---|---|
| VS Code | turn tools off in **Configure Tools**; list only what you need in an agent's `tools` (`<server>/*` for all of one server) |
| Copilot CLI / cloud agent | `tools` list per server; `--deny-tool`; `--disable-builtin-mcps` |
| Kiro | `disabledTools`; per-agent `tools`; Powers (keyword activation); **Tool Search** (CLI only) |

Kiro Tool Search is switched on with `kiro-cli settings toolSearch.enabled true`, with thresholds `toolSearch.minPct` (5) and `toolSearch.minTokens` (50000).

### Security

- **stdio servers run with your privileges.** In Kiro they run outside the tool sandbox, and Kiro doesn't vet them. Only install servers you trust.
- **Never commit tokens.** Use `${input:...}` (VS Code), `${ENV_VAR}` (Kiro) or `COPILOT_MCP_` secrets (cloud agent).
- **Kiro CLI 2.24.0 stopped auto-loading project `.env` files**, so export the variables in your shell first.
- **Least privilege.** Prefer read-only tools, keep `autoApprove` short, and never auto-approve write tools on the cloud agent (it runs tools without asking).
- **Trust.** VS Code workspace servers follow Workspace Trust; Copilot CLI needs folder trust. Kiro Configuration Sync uploads literal `env` values from `mcp.json`, so keep secrets out of it.

### When to use it (and when not to)

Use MCP when the agent needs **live external data or actions**: docs, issue trackers, databases, browsers, cloud APIs. Don't use MCP for knowledge that fits in a file (put it in steering, instructions or a skill's `references/`), or for a one-off script (a skill with a `scripts/` file is simpler and costs no tokens until it's used).

MCP connects an agent to *tools*. When the thing on the other end is another *agent* (owned by another team, reasoning for itself), that's A2A instead, and driving an agent from an editor is ACP. [Chapter 09](09-agent-protocols.md) compares all three.

### Common pitfalls

- **`servers` vs `mcpServers`.** VS Code's `.vscode/mcp.json` uses `servers`; everything else uses `mcpServers`.
- **Expecting Copilot CLI to read `.vscode/mcp.json`.** It doesn't. Add `.mcp.json`.
- **Missing `type` or `tools` on the cloud agent.** Both are required there.
- **Secrets in `.env`.** Kiro CLI no longer loads them; the server starts without its token.
- **Server fails silently in a pipeline.** Use `kiro-cli ... --require-mcp-startup` so the run fails with exit code 3.
- **Tool name clashes.** Prefix names (the GitLab header does this) and prefix server names in multi-root workspaces.
- **Too many servers.** Disable what you're not using; the context cost is real.

## 🛠️ Try it yourself

1. Open your copy of the starter repo in VS Code. Run **MCP: List Servers** and start `microsoft-learn`. Expected: it shows as running with its tools listed.
2. In Kiro, open **Kiro: Open workspace MCP config (JSON)**, or run `/mcp` in `kiro-cli chat`. Expected: `microsoft-learn` connected and `gitlab` disabled.
3. Ask both tools the prompt from worked example 1. Expected: a Microsoft Learn tool call and an answer with a learn.microsoft.com link.
4. Run `jq '{mcpServers: .servers}' .vscode/mcp.json` and compare it with `.mcp.json`. Expected: the same shape, apart from `tools` and the extra GitLab entry.
5. Stretch: add `"disabledTools"` for one Microsoft Learn tool in Kiro (use a name from `/mcp`) and confirm it disappears.

## 🧠 Quiz

**1. What are the three things an MCP server can offer?**

<details><summary>Show answer</summary>

Tools (actions), resources (data to attach) and prompts (templates). The GitHub cloud agent only supports tools.

</details>

**2. You added a server to `.vscode/mcp.json`, but Copilot CLI can't see it. Why, and what's the fix?**

<details><summary>Show answer</summary>

Copilot CLI doesn't read `.vscode/mcp.json`. Add it to `.mcp.json` (or `~/.copilot/mcp-config.json`); `jq '{mcpServers: .servers}' .vscode/mcp.json > .mcp.json` converts it.

</details>

**3. The same server name is defined in a Kiro agent, the workspace `mcp.json` and your global `mcp.json`. Which wins?**

<details><summary>Show answer</summary>

The agent's `mcpServers`, then workspace, then global.

</details>

**4. You want the Copilot cloud agent to read GitLab issues through the official GitLab MCP server. Will it work?**

<details><summary>Show answer</summary>

No. The cloud agent doesn't support OAuth remote servers, and GitLab's server uses OAuth. Use it from VS Code, Copilot CLI or Kiro instead.

</details>

**5. After upgrading Kiro CLI, your stdio server starts without its `GITHUB_TOKEN`, which lives in the repo's `.env`. What changed?**

<details><summary>Show answer</summary>

Kiro CLI 2.24.0 stopped loading project `.env` files automatically. Export the variable in your shell and reference it as `${GITHUB_TOKEN}`.

</details>

## ✅ What you've learned

- MCP connects agents to servers that offer tools, resources and prompts over stdio or HTTP.
- VS Code, Copilot CLI, the cloud agent and Kiro each have their own config file and small format differences, above all `servers` vs `mcpServers`.
- You can add, approve, limit and disable tools per tool, per server and per agent.
- Microsoft Learn, GitHub, GitLab and Playwright are useful starting servers for a C# developer.
- stdio servers run with your privileges, so keep secrets out of files and tool lists short.

## 🔗 References

- [Model Context Protocol](https://modelcontextprotocol.io): the open protocol and its concepts
- [VS Code: MCP servers](https://code.visualstudio.com/docs/copilot/customization/mcp-servers): `.vscode/mcp.json`, `.mcp.json`, commands, trust
- [VS Code: MCP configuration reference](https://code.visualstudio.com/docs/copilot/reference/mcp-configuration): every field and input type
- [GitHub Docs: add MCP servers to Copilot CLI](https://docs.github.com/en/copilot/how-tos/copilot-cli/customize-copilot/add-mcp-servers): `mcp-config.json`, `.mcp.json`, priority
- [GitHub Docs: configure MCP servers for the cloud agent](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/configure-mcp-servers): repo settings, `COPILOT_MCP_` secrets, limits
- [GitHub Docs: Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): `/mcp` and permission patterns
- [Kiro: MCP](https://kiro.dev/docs/mcp/): overview and IDE commands
- [Kiro: MCP configuration](https://kiro.dev/docs/mcp/configuration/): fields, scopes, priority
- [Kiro: MCP security](https://kiro.dev/docs/mcp/security/): privileges, secrets
- [Kiro: Tool Search](https://kiro.dev/docs/mcp/tool-search/): loading tools on demand in the CLI
- [Kiro: Powers](https://kiro.dev/docs/powers/): bundles of MCP, skills and steering
- [GitLab: MCP server](https://docs.gitlab.com/user/model_context_protocol/mcp_server/): setup, OAuth, toolsets

## 🌟 The takeaway

> MCP turns your agent from a well-read colleague into one who can actually look things up and act, so connect the few servers that matter and keep the rest switched off.

---

[⬅️ Previous](07-hooks.md) · [🏠 Contents](../README.md) · [Next ➡️](09-agent-protocols.md)
