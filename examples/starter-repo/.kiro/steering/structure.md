---
inclusion: always
---

# Project structure

```
src/TodoApi/            API: Program.cs (endpoints), Todos.cs (models + in-memory store)
tests/TodoApi.Tests/    xUnit integration tests
scripts/hooks/          Hook scripts (guard.cs / guard.py)
docs/                   Architecture decision records (docs/adr/) and the API guide
.kiro/                  Kiro steering, hooks, agents, specs, MCP settings
.github/                Copilot instructions, agents, hooks
```

- New endpoints go in `Program.cs` under the `/todos` `MapGroup`.
- New tests go in `tests/TodoApi.Tests/`, one test class per endpoint group.
