You are running an unattended "evergreening" job on this repository.

1. Use the `dependency-age-check` skill to produce the dependency age report.
2. Apply **only** the 🟡 Low (patch) and 🟠 Medium (minor) upgrades. Update one package at a time and run `dotnet test` after each; revert any upgrade that breaks the tests.
3. For each 🔴 High (major) item, do **not** upgrade it. Follow the skill's upgrade-assessment guide and write the assessment to `UPGRADE_PLAN.md`.
4. If nothing is outdated, do nothing and reply "Nothing to update".

Do not commit or push. Reply with a summary table of what you upgraded, what you skipped, and why.
