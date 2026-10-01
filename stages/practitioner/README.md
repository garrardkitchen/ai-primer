# 🟡 Practitioner stage

**Goal:** teach **one** agent your project conventions, then ship a small reusable skill. Finish with a **mini-capstone** before deeper tooling.

Stay on the **same** tool you picked in the Beginner stage. Second-tool sections are optional callouts.

## Path

### Core (do these in order)

| Step | Chapter | You'll… |
|---|---|---|
| 1 | [02 — Copilot instruction files](../../chapters/02-instruction-files.md) | Write always-on and path-specific rules (`copilot-instructions.md`, `*.instructions.md`, `AGENTS.md`) |
| 2 | [03 — Kiro steering](../../chapters/03-kiro-steering.md) | Use inclusion modes and live file references (read if you chose Kiro; skim the Copilot↔Kiro table if you chose Copilot) |
| 3 | [04 — Agent Skills](../../chapters/04-agent-skills.md) | Build one portable skill (C# + Python scripts) |
| 4 | [05 — Instructions vs Skills](../../chapters/05-instructions-vs-skills.md) | Choose the right layer; complete the **mini-capstone** |

> After Chapter 05 you have **core complete** (Practitioner Ch **02–05**). Protocols (Ch 09) and Master-stage chapters (**12–17**) stay optional until you need them.

### One hook, one MCP (taste — not the whole chapters yet)

| Step | Chapter | Practitioner scope |
|---|---|---|
| 5 | [07 — Hooks](../../chapters/07-hooks.md) | Run the starter `guard` hook once; understand rule vs guarantee. Defer writing custom hook graphs. |
| 6 | [08 — MCP servers](../../chapters/08-mcp-servers.md) | Enable **one** docs or GitHub MCP server and ask one question. Defer multi-server and Tool Search. |

Custom agents (Ch 06) and the rest of hooks/MCP sit in the [Advanced stage](../advanced/README.md).

## Done when

- [ ] Always-on instructions (or steering) match how *your* TodoApi should be written
- [ ] One skill runs and produces useful output
- [ ] You finished the Chapter 05 mini-capstone
- [ ] You saw one hook block a dangerous command **or** one MCP answer grounded in a tool

## Next

→ [Advanced stage](../advanced/README.md) (personas, fuller hooks/MCP, protocols, specs, sharing)
