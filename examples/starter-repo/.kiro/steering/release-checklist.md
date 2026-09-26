---
inclusion: manual
---

# Release checklist

Only loaded when you ask for it: type `#release-checklist` (or `/release-checklist`) in chat.

1. `dotnet test` passes on a clean clone.
2. `dotnet package list --vulnerable --include-transitive` reports nothing.
3. Release notes drafted with the `release-notes` skill and reviewed by a human.
4. Version bumped in `src/TodoApi/TodoApi.csproj` (`<Version>`).
5. Tag created by a human: `git tag vX.Y.Z` (agents never tag or push).
