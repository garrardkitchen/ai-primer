# ADR 0001: Keep to-dos in an in-memory store

- **Status:** Accepted
- **Date:** 2026-09-01

## Context

TodoApi is a teaching project. Readers must be able to clone it and run `dotnet test` with nothing else installed: no database server, no Docker, no connection strings.

## Decision

Store to-dos in `TodoStore`, a thread-safe in-memory dictionary registered as a singleton. It guards every read and write with a `System.Threading.Lock`.

## Consequences

- ✅ Zero setup, and tests are fast (each `WebApplicationFactory` starts its own app with its own store).
- ⚠️ Data is lost when the process stops. That's acceptable for a teaching project, but not for production.
- If persistence is ever needed, add an `ITodoStore` interface and an EF Core implementation behind it. Endpoints must not change.
