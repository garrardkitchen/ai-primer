---
inclusion: always
---

# Tech stack

- .NET 10 SDK, C# 14, ASP.NET Core minimal APIs
- xUnit v3 + `Microsoft.AspNetCore.Mvc.Testing` for integration tests, run on Microsoft.Testing.Platform (opted in via `global.json`)
- Helper scripts: .NET 10 file-based apps (`dotnet run --file x.cs`) with Python 3.10+ equivalents
- Package source: nuget.org only (see `nuget.config`)

## Commands

- Build: `dotnet build`
- Test: `dotnet test` (always run before saying a task is done)
- Format: `dotnet format`

## Rules

- Ask before adding a NuGet package. Pin exact versions.
- Models are `sealed record` types; mutate with `with` expressions.
