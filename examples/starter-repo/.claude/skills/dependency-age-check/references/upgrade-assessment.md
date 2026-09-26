# Upgrade assessment for major versions

Use this guide for every **High** (major version behind) finding.

## 1. Research the breaking changes

- Find the official migration guide or release notes for **every** major version between the current version and the latest one. For example, going from 12.x to 14.x means reading both the 13.0 and 14.0 notes.
- Prefer official sources: the project's GitHub releases, its docs site, or the Microsoft Learn "breaking changes" pages for .NET packages.
- Search the codebase for the APIs that changed (`grep` for the type or method names).

## 2. Grade the impact

| Grade | Meaning |
|---|---|
| 🔴 High | Many call sites change, behaviour changes silently, or a data/config migration is needed |
| 🟠 Medium | A handful of mechanical changes (renames, new required parameters) |
| 🟢 Low | No code changes found; the upgrade only needs a version bump and a test run |

## 3. Show concrete before/after code

For every change you find in *this* codebase, show a short before/after snippet:

```csharp
// Before: Swashbuckle.AspNetCore generates the OpenAPI document
builder.Services.AddSwaggerGen();
app.UseSwagger();

// After: the Microsoft.AspNetCore.OpenApi package (.NET 9+) generates it instead
builder.Services.AddOpenApi();
app.MapOpenApi();
```

Only show replacements like this when you've confirmed them in official docs. Never guess an API; if you can't confirm it, say so.

## 4. Suggest an implementation order

1. **Low-impact upgrades first.** Quick wins that shrink the list.
2. **Shared foundations next.** Packages that other packages depend on (logging, serialization, the SDK itself).
3. **High-impact upgrades last.** One per branch or pull request, each with its tests green.

## 5. If the work is extensive, write a plan an AI agent can follow

When there are more than three High items, or any 🔴 High impact grade, produce a checklist like this:

```markdown
## Upgrade plan
- [ ] 1. PackageA 12 → 13: bump the version, run tests (impact: 🟢 Low)
- [ ] 2. PackageB 3 → 4: rename `OldMethod()` calls to `NewMethod()` (impact: 🟠 Medium)
      Files: src/Api/Program.cs
      Source: <link to the official migration guide>
- [ ] 3. PackageC 6 → 10: two majors of breaking changes; evaluate a replacement (impact: 🔴 High)
      Files: src/Api/Program.cs, src/Api/Api.csproj
      Verify: `dotnet test`, then smoke-test the affected endpoints
```

Each step names the files to touch, links to its source, and says how to verify it, so an agent (or a person) can work through the plan one box at a time.
