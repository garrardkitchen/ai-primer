---
name: 'Python scripts'
description: 'Rules for the Python helper scripts (hooks, skills).'
applyTo: '**/*.py'
---

# Python scripts

- Python 3.10+, standard library only, so scripts run anywhere without `pip install`.
- Start with `#!/usr/bin/env python3` and a module docstring that shows example usage.
- Use `argparse`; never prompt for input (agents can't answer prompts).
- Run subprocesses with an argument list, never `shell=True`.
- Exit codes: `0` success, `1` runtime error, `2` bad arguments. Diagnostics go to stderr.
