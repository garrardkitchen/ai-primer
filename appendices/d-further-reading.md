# Appendix D: Further reading

These are the sources the course was built from, grouped by tool and topic. Official documentation comes first, then community collections. These features change monthly, so when a chapter and the docs disagree, trust the docs (and check the date at the top of the page).

> 💡 **Tip:** Kiro publishes every doc page as Markdown. Add `.md` to a docs URL, or start from the index at [kiro.dev/llms.txt](https://kiro.dev/llms.txt). GitHub's docs have a raw Markdown API too: `https://docs.github.com/api/article/body?pathname=/en/...`.

## Start here

### Foundations (LLM basics)

Course chapters (thin, no deep maths): [F1 — What "AI" means here](../chapters/F1-what-ai-means-here.md), [F2 — Agent vs Chat](../chapters/F2-how-an-agent-differs-from-chat.md), [F3 — Prompting and evaluation](../chapters/F3-good-prompting-and-evaluation.md), [F4 — Evals, safety and trust](../chapters/F4-evals-safety-and-trust.md).

- [OpenAI — Text generation](https://platform.openai.com/docs/guides/text-generation): next-token / completion intuition
- [GitHub Copilot responsible use](https://docs.github.com/en/copilot/responsible-use-of-github-copilot-features): verification and safety habits at work
- [OWASP Top 10 for LLM Applications](https://owasp.org/www-project-top-10-for-large-language-model-applications/): prompt injection and related risks

### Customization and agents

- [Building effective agents (Anthropic)](https://www.anthropic.com/engineering/building-effective-agents): workflows vs agents, the augmented LLM and the six patterns (Dec 2024; the post itself notes the tooling has moved on)
- [GitHub Copilot customization cheat sheet](https://docs.github.com/en/copilot/reference/customization-cheat-sheet): which customization works on which Copilot surface
- [VS Code AI features cheat sheet](https://code.visualstudio.com/docs/agents/reference/ai-features-cheat-sheet): every chat and agent feature on one page
- [VS Code agent harnesses](https://code.visualstudio.com/docs/agents/concepts/agent-harnesses): Local vs Agent Host vs Cloud, and why customization support differs

## GitHub Copilot and VS Code

**Instructions and prompt files**

- [VS Code custom instructions](https://code.visualstudio.com/docs/copilot/customization/custom-instructions): `copilot-instructions.md`, `*.instructions.md`, AGENTS.md, CLAUDE.md and the settings that control them
- [VS Code customization overview](https://code.visualstudio.com/docs/copilot/customization/overview): the Agent Customizations editor, discovery and migration settings
- [VS Code prompt files](https://code.visualstudio.com/docs/copilot/customization/prompt-files): `*.prompt.md` and their deprecation for the Agent Host
- [Add repository instructions (GitHub)](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/add-custom-instructions/add-repository-instructions): repo, path-specific and AGENTS.md instructions on GitHub.com
- [Add organization instructions (GitHub)](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/add-custom-instructions/add-organization-instructions): org-wide instructions
- [Custom instructions support (GitHub)](https://docs.github.com/en/copilot/reference/custom-instructions-support): which instruction files each surface reads
- [Copilot CLI custom instructions](https://docs.github.com/en/copilot/how-tos/copilot-cli/customize-copilot/add-custom-instructions): CLI locations, `@` imports and `COPILOT_CUSTOM_INSTRUCTIONS_DIRS`

**Skills, agents and subagents**

- [VS Code agent skills](https://code.visualstudio.com/docs/copilot/customization/agent-skills): skill folders, frontmatter and loading (newer path: [agent-customization/agent-skills](https://code.visualstudio.com/docs/agent-customization/agent-skills))
- [About agent skills (GitHub)](https://docs.github.com/en/copilot/concepts/agents/about-agent-skills): skills across Copilot surfaces
- [VS Code custom agents](https://code.visualstudio.com/docs/copilot/customization/custom-agents): `.agent.md`, handoffs and `agents:`
- [Custom agents configuration (GitHub)](https://docs.github.com/en/copilot/reference/custom-agents-configuration): GitHub.com frontmatter and tool aliases
- [Create custom agents for the cloud agent](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/customize-cloud-agent/create-custom-agents): repo, org and enterprise agents
- [VS Code subagents](https://code.visualstudio.com/docs/copilot/agents/subagents): `runSubagent`, nesting and model selection
- [VS Code agent tools](https://code.visualstudio.com/docs/copilot/agents/agent-tools): tool sets and the tools picker

**Hooks, MCP and plugins**

- [Copilot hooks configuration](https://docs.github.com/en/copilot/reference/hooks-configuration): events, payloads, decisions and exit codes
- [VS Code hooks](https://code.visualstudio.com/docs/copilot/customization/hooks): the Local harness hook format
- [VS Code MCP servers](https://code.visualstudio.com/docs/copilot/customization/mcp-servers) and [MCP configuration reference](https://code.visualstudio.com/docs/copilot/reference/mcp-configuration): `.vscode/mcp.json`, inputs and trust
- [Copilot CLI: add MCP servers](https://docs.github.com/en/copilot/how-tos/copilot-cli/customize-copilot/add-mcp-servers): `~/.copilot/mcp-config.json` and `.mcp.json`
- [Configure MCP for the cloud agent](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/configure-mcp-servers): repo settings, required fields and `COPILOT_MCP_` secrets
- [VS Code agent plugins](https://code.visualstudio.com/docs/copilot/customization/agent-plugins): plugins, marketplaces and the Agent Plugins format

**Copilot CLI and autonomy**

- [Copilot CLI command reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-command-reference): every flag and slash command, including `/goal`, `/every` and `/delegate`
- [Copilot CLI autopilot](https://docs.github.com/en/copilot/concepts/agents/copilot-cli/autopilot): autopilot mode and continuation caps
- [Copilot CLI fleet](https://docs.github.com/en/copilot/concepts/agents/copilot-cli/fleet): parallel subagents with `/fleet`
- [Kick off a cloud agent task](https://docs.github.com/en/copilot/how-tos/copilot-on-github/use-copilot-agents/kick-off-a-task): assigning issues to Copilot
- [VS Code multi-root workspaces](https://code.visualstudio.com/docs/editing/workspaces/multi-root-workspaces): `.code-workspace` files
- [VS Code settings](https://code.visualstudio.com/docs/configure/settings): where user settings live on each OS

## Kiro

**Customization**

- [Configuration scopes](https://kiro.dev/docs/configuration/): every global and project path, and which scope wins
- [Steering](https://kiro.dev/docs/steering/): inclusion modes, foundation files and AGENTS.md
- [Skills](https://kiro.dev/docs/skills/): `.kiro/skills/`, activation and importing
- [Custom agents](https://kiro.dev/docs/custom-agents/), [configuration reference](https://kiro.dev/docs/custom-agents/configuration-reference/) and [built-in agents](https://kiro.dev/docs/custom-agents/built-in/): agent files and fields
- [Sub-agents](https://kiro.dev/docs/custom-agents/subagents/): isolation, DAGs and review loops
- [Hooks](https://kiro.dev/docs/hooks/), [hook types](https://kiro.dev/docs/hooks/types/) and [hook actions](https://kiro.dev/docs/hooks/actions/): the v1 format, triggers and exit codes
- [Permissions](https://kiro.dev/docs/permissions/): `permissions.yaml` rules
- [Slash commands](https://kiro.dev/docs/reference/slash-commands/): the full list

**Specs, MCP and Powers**

- [Specs](https://kiro.dev/docs/specs/), [feature specs](https://kiro.dev/docs/specs/feature-specs/), [bugfix specs](https://kiro.dev/docs/specs/bugfix-specs/) and [Quick Spec](https://kiro.dev/docs/specs/quick-spec/): spec types and EARS
- [Correctness properties](https://kiro.dev/docs/specs/correctness/) and [Analyze Requirements](https://kiro.dev/docs/specs/analyze-requirements/): property-based tests and requirement checks
- [MCP](https://kiro.dev/docs/mcp/), [MCP configuration](https://kiro.dev/docs/mcp/configuration/), [MCP security](https://kiro.dev/docs/mcp/security/) and [Tool Search](https://kiro.dev/docs/mcp/tool-search/): servers, priorities and safety
- [Powers](https://kiro.dev/docs/powers/) and [creating powers](https://kiro.dev/docs/powers/create/): bundles that activate on keywords

**CLI, autonomy and the web**

- [CLI V3](https://kiro.dev/docs/cli/v3/), [V3 new features](https://kiro.dev/docs/cli/v3/new-features/) and [hooks migration](https://kiro.dev/docs/cli/v3/hooks-migration/): the new engine and what changed
- [/goal](https://kiro.dev/docs/cli/chat/goal/): goal-driven loops
- [Headless mode](https://kiro.dev/docs/cli/headless/): unattended runs and `KIRO_API_KEY`
- [Cloud sessions](https://kiro.dev/docs/cloud-sessions/): `kiro-cli --cloud`
- [Web automations](https://kiro.dev/docs/web/automations/): hosted schedules that open PRs
- [Configuration Sync](https://kiro.dev/docs/web/cloud-configuration/): uploading `~/.kiro` folders to Kiro Web
- [Multi-root workspaces](https://kiro.dev/docs/ide/editor/multi-root-workspaces/): how each root's `.kiro/` is loaded
- [Kiro Crew](https://kiro.dev/docs/crew/), [workflows](https://kiro.dev/docs/crew/features/workflows/) and [cron](https://kiro.dev/docs/crew/features/cron/): the personal agent runtime
- [CLI changelog](https://kiro.dev/changelog/cli/) and [IDE changelog](https://kiro.dev/changelog/ide/): what changed this month

## Claude Code

- [Claude Code skills](https://code.claude.com/docs/en/skills): `.claude/skills/`, extra frontmatter fields, argument substitution and plugin skills

## Open standards

- [Agent Skills](https://agentskills.io/home) and its [specification](https://agentskills.io/specification): the portable SKILL.md format
- [Using scripts in skills](https://agentskills.io/skill-creation/using-scripts): rules for scripts agents can run safely
- [Agent Skills clients](https://agentskills.io/clients): tools that support the standard
- [AGENTS.md](https://agents.md): the cross-agent instruction file
- [Agent Plugins](https://agent-plugins.org): the plugin format used by VS Code agent plugins and Kiro Powers

## .NET, graphs and automation

- [.NET file-based apps](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps) and [dotnet run](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-run): directives, shebangs and running single `.cs` files
- [dotnet package list](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-package-list) and [NuGet auditing](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages): finding outdated and vulnerable packages
- [Microsoft Agent Framework](https://learn.microsoft.com/en-us/agent-framework/overview/), [workflows](https://learn.microsoft.com/en-us/agent-framework/concepts/workflows/) and [edges](https://learn.microsoft.com/en-us/agent-framework/concepts/workflows/edges): agent graphs in C#
- [LangGraph](https://docs.langchain.com/oss/python/langgraph/overview): the Python (and JS) alternative for stateful agent graphs
- [GitLab pipeline schedules](https://docs.gitlab.com/ci/pipelines/schedules/) and [job rules](https://docs.gitlab.com/ci/jobs/job_rules/): scheduled pipelines and `CI_PIPELINE_SOURCE`
- [GitLab MCP server](https://docs.gitlab.com/user/gitlab_duo/model_context_protocol/mcp_server/): the official (Beta) GitLab MCP server
- [GitHub Actions events](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows): the `schedule` trigger
- [Dependabot options](https://docs.github.com/en/code-security/dependabot/working-with-dependabot/dependabot-options-reference) and [Renovate](https://docs.renovatebot.com/): dependency bots for GitHub and GitLab
- [systemd.timer](https://www.freedesktop.org/software/systemd/man/latest/systemd.timer.html), [schtasks /create](https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/schtasks-create) and [Register-ScheduledTask](https://learn.microsoft.com/en-us/powershell/module/scheduledtasks/register-scheduledtask): schedulers on Linux and Windows
- [npm audit](https://docs.npmjs.com/cli/v11/commands/npm-audit), [pip-audit](https://github.com/pypa/pip-audit) and [OSV-Scanner](https://google.github.io/osv-scanner/usage/): vulnerability scanners

## Agent protocols

- [A2A Protocol](https://a2a-protocol.org/latest/specification/) and [A2A and MCP](https://a2a-protocol.org/latest/topics/a2a-and-mcp/): the agent-to-agent standard and how it complements MCP
- [a2aproject on GitHub](https://github.com/a2aproject): official SDKs (`a2a-dotnet`, `a2a-python`, …) and samples
- [Agent Client Protocol](https://agentclientprotocol.com/get-started/introduction): the editor-to-agent protocol behind `kiro-cli acp` and `copilot --acp`
- [Kiro CLI and ACP](https://kiro.dev/docs/cli/acp/) and [Copilot CLI ACP server](https://docs.github.com/en/copilot/reference/copilot-cli-reference/acp-server): using each agent over ACP
- [ACP joins forces with A2A](https://lfaidata.foundation/communityblog/2025/08/29/acp-joins-forces-with-a2a-under-the-linux-foundations-lf-ai-data/): what happened to IBM's Agent Communication Protocol

## Agentic design patterns

- [Building effective agents (Anthropic)](https://www.anthropic.com/engineering/building-effective-agents): workflows vs agents and the six core patterns
- [AI agent orchestration patterns (Microsoft)](https://learn.microsoft.com/en-us/azure/architecture/ai-ml/guide/ai-agent-design-patterns): sequential, concurrent, group chat, maker-checker, handoff and magentic, plus human participation
- [Agentic Design Patterns (DeepLearning.AI)](https://www.deeplearning.ai/the-batch/agentic-design-patterns-part-2-reflection/): Andrew Ng's reflection, tool use, planning and multi-agent collaboration
- [RAG and generative AI (Azure AI Search)](https://learn.microsoft.com/en-us/azure/search/retrieval-augmented-generation-overview) and [agentic RAG (Azure Architecture Center)](https://learn.microsoft.com/en-us/azure/architecture/ai-ml/guide/rag/rag-agentic): retrieval-augmented generation, classic and agentic
- [Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks](https://arxiv.org/abs/2005.11401): the original RAG paper
- [Kiro knowledge management](https://kiro.dev/docs/cli/experimental/knowledge-management/) and [How Copilot understands your workspace](https://code.visualstudio.com/docs/copilot/reference/workspace-context): the retrieval features built into each tool

## Community collections

- [awesome-copilot](https://github.com/github/awesome-copilot): community skills, agents, instructions and prompts (also a default VS Code plugin marketplace)
- [anthropics/skills](https://github.com/anthropics/skills): example skills from Anthropic
- [Kiro Crew on GitHub](https://github.com/kirodotdev/KiroCrew): the open-source source code and releases

---

[⬅️ Previous](c-troubleshooting.md) · [🏠 Contents](../README.md)
