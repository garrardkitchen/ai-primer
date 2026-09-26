You are running an unattended, read-only security scan of this repository as a scheduled job.

1. Run `dotnet package list --vulnerable --include-transitive --format json` (and `pip-audit` / `npm audit --json` if Python or Node projects exist).
2. Review the code for: secrets in code or config, unvalidated input reaching business logic, string-built shell commands, and missing authorization.
3. Write your findings to `security-report.md` as a table with Severity (Critical/High/Medium/Low), Location, Issue and Recommended fix.
4. If you find nothing, write "No findings" plus the list of checks you ran.

Do not modify any other file. Do not commit, push or open merge requests.
