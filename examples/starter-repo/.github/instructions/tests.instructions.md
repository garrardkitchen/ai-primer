---
name: 'Test conventions'
description: 'How to write xUnit tests for TodoApi.'
applyTo: 'tests/**/*.cs'
---

# Test conventions

- Integration tests use `WebApplicationFactory<Program>` through `IClassFixture<>`.
- One behaviour per test. Arrange / Act / Assert, separated by a blank line.
- Use `[Theory]` + `[InlineData]` for input variations instead of copy-pasted tests.
- Never use `Thread.Sleep` or real clocks; inject `TimeProvider` and use `FakeTimeProvider` in tests.
