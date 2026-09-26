# AGENTS.md

Instructions for AI coding agents working in this repo. GitHub Copilot and Kiro both read this file, as do other tools that support the [AGENTS.md](https://agents.md) convention.

## Project

TodoApi: a small ASP.NET Core minimal API (.NET 10) used as the practice project for the AI Primer course.

- `src/TodoApi/`: the API (`Program.cs` holds the endpoints, `Todos.cs` holds the models and the in-memory store)
- `tests/TodoApi.Tests/`: xUnit integration tests using `WebApplicationFactory<Program>`
- `scripts/hooks/`: hook scripts (C# file-based apps plus Python equivalents)

## Commands

| Task | Command |
|---|---|
| Build | `dotnet build` |
| Test | `dotnet test` |
| Run | `dotnet run --project src/TodoApi` |
| Format | `dotnet format` |

Always run `dotnet test` before saying a task is done.

## Boundaries

- ✅ Always: add or update tests for every behaviour change.
- ⚠️ Ask first: adding NuGet packages, changing public API routes, touching `scripts/hooks/`.
- 🚫 Never: commit secrets, force-push, or edit files under `bin/` or `obj/`.
