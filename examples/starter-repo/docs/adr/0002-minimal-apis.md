# ADR 0002: Minimal APIs, not MVC controllers

- **Status:** Accepted
- **Date:** 2026-09-01

## Context

The API has a handful of endpoints. MVC controllers add ceremony (base classes, attributes, filters) that distracts from the course topic.

## Decision

Use ASP.NET Core minimal APIs in `Program.cs`, grouped with `MapGroup("/todos")`. Return `Results.*` / `TypedResults.*`. Validation failures return `Results.ValidationProblem(...)`.

## Consequences

- ✅ The whole API surface is visible in one file.
- ✅ Integration tests hit real HTTP endpoints through `WebApplicationFactory<Program>`.
- ⚠️ If the API grows past roughly 20 endpoints, split the groups into extension methods (`MapTodoEndpoints()`) rather than switching to controllers.
