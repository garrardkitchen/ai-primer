You are implementing GitLab issue #{{iid}} in this repository, running unattended as a scheduled job.

## The user story

**{{title}}**

{{description}}

Source: {{url}}

## How to work

1. Read `AGENTS.md` and the steering/instruction files first, and follow them.
2. If the story is ambiguous or too big for one merge request, **do not guess**. Write your questions to a file called `AI_QUESTIONS.md` at the repository root and stop.
3. Otherwise implement it in small steps, adding tests for every acceptance criterion.
4. Run `dotnet test` and make sure it passes before you finish.
5. Do **not** run `git commit`, `git push` or any `glab`/`gh` commands. The automation script handles those after checking your work.

When you finish, reply with a short summary of what you changed. It becomes the merge request description.
