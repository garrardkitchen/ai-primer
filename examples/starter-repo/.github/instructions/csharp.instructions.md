---
name: 'C# conventions'
description: 'C# style rules for all .cs files in this repo.'
applyTo: '**/*.cs'
---

# C# conventions

- Use `var` when the type is obvious from the right-hand side.
- Async methods end in `Async` and accept a `CancellationToken` when they do I/O.
- Use `Lock` (the .NET 9+ type) with `lock` statements rather than locking on `object`.
- Guard clauses first, happy path last. No nested `if` pyramids.
- XML doc comments (`///`) on every public type.
