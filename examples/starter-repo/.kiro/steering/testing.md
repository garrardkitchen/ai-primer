---
inclusion: fileMatch
fileMatchPattern: ["tests/**/*.cs", "**/*Tests.cs"]
---

# Testing standards

Loaded only when Kiro is working on test files.

- Integration tests use `WebApplicationFactory<Program>` through `IClassFixture<>`.
- One behaviour per test, named `Method_Condition_ExpectedResult`.
- Use `[Theory]` + `[InlineData]` for input variations.
- Never use real clocks or `Thread.Sleep`; inject `TimeProvider` and use `FakeTimeProvider`.
