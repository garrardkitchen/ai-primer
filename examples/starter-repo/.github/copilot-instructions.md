# Copilot instructions for TodoApi

These apply to every Copilot request in this repository. Build/test commands and boundaries live in `AGENTS.md`, which Copilot also reads.

## Coding standards

- Target .NET 10 and C# 14. Use file-scoped namespaces, primary constructors and collection expressions (`[]`).
- Keep endpoints in minimal-API style in `Program.cs`, grouped with `MapGroup`. Don't introduce MVC controllers.
- Return `Results.*` / `TypedResults.*`; validation failures use `Results.ValidationProblem(...)`.
- Models are `sealed record` types. Mutations use `with` expressions, never setters.
- Nullable reference types are on: never silence warnings with `!` unless you add a comment explaining why.

## Tests

- Every behaviour change gets an xUnit test in `tests/TodoApi.Tests`.
- Name tests `Method_Condition_ExpectedResult`.

## Style of answers

- Explain *why* in one sentence before showing code.
- Prefer small, reviewable changes over large rewrites.
