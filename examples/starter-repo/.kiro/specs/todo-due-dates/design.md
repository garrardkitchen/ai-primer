# Design Document

## Overview

Add an optional `DueDate` (`DateTimeOffset?`) to `Todo` and a new `GET /todos/overdue` endpoint. "Now" comes from an injected `TimeProvider`, so tests can control the clock with `FakeTimeProvider` instead of sleeping or relying on the real time.

## Architecture

No new projects or layers. Changes stay inside the existing minimal-API structure:

```mermaid
flowchart LR
    Client -->|POST /todos| Endpoints[Program.cs endpoints]
    Client -->|GET /todos/overdue| Endpoints
    Endpoints --> Store[TodoStore]
    Endpoints --> Clock[TimeProvider]
    Store --> Clock
```

## Components and Interfaces

| Component | Change |
|---|---|
| `Todo` record | Add `DateTimeOffset? DueDate` as the last positional parameter |
| `NewTodo` record | Add `DateTimeOffset? DueDate` |
| `TodoStore` | Take `TimeProvider` in the constructor; `Add(title, dueDate)`; new `Overdue()` method |
| `Program.cs` | Register `TimeProvider.System`; validate `dueDate` on `POST /todos`; map `GET /todos/overdue` |

`GET /todos/overdue` must be mapped **before** `GET /todos/{id:int}`. The `:int` constraint already prevents a clash, but ordering them this way keeps the intent obvious.

## Data Models

```csharp
public sealed record Todo(int Id, string Title, bool IsComplete, DateTimeOffset? DueDate = null);
public sealed record NewTodo(string? Title, DateTimeOffset? DueDate = null);
```

## Error Handling

| Case | Response |
|---|---|
| `dueDate` earlier than now | `400` ValidationProblem with key `dueDate` |
| `dueDate` not a valid date | `400` (the framework's JSON binding failure) |

## Correctness Properties

1. For any set of to-dos, every item returned by `Overdue()` is incomplete and has `DueDate < now`. *(Req 2.1, 3.1)*
2. For any set of to-dos, `Overdue()` is sorted by `DueDate` ascending. *(Req 2.2)*
3. Completing a to-do never changes its `DueDate`. *(Req 3.2)*

## Testing Strategy

- Integration tests through `WebApplicationFactory<Program>`, replacing `TimeProvider` with `FakeTimeProvider` (package `Microsoft.Extensions.TimeProvider.Testing`).
- One test per acceptance criterion; the test name references the criterion, for example `Overdue_ExcludesCompleted_Req3_1`.
