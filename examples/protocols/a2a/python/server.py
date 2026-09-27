# /// script
# requires-python = ">=3.10"
# dependencies = [
#     "a2a-sdk[http-server]==1.1.5",
#     "uvicorn==0.54.0",
# ]
# ///
"""Upgrade Advisor: a deterministic A2A agent (no LLM, no API keys).

Run:  uv run server.py                 (listens on http://localhost:5101)
      uv run server.py --port 5201     or   A2A_PORT=5201 uv run server.py
"""

import argparse
import os
import re

import uvicorn
from starlette.applications import Starlette

from a2a.helpers import new_text_message
from a2a.server.agent_execution import AgentExecutor, RequestContext
from a2a.server.events import EventQueue
from a2a.server.request_handlers import DefaultRequestHandler
from a2a.server.routes import create_agent_card_routes, create_jsonrpc_routes
from a2a.server.tasks import InMemoryTaskStore
from a2a.types import AgentCapabilities, AgentCard, AgentInterface, AgentSkill

# ---------------------------------------------------------------------------
# The classifier: a pure function, mirrors csharp/server.cs exactly.
# ---------------------------------------------------------------------------
USAGE = "❓ Sorry, I couldn't read that. Send one upgrade like: Newtonsoft.Json 12.0.3 -> 13.0.4"
_VERSION = r"[0-9]{1,9}(?:\.[0-9]{1,9}){0,3}(?:[-+][0-9A-Za-z.+-]*)?"
# Optional package name, then "<from> -> <to>" (or →).
UPGRADE_PATTERN = re.compile(
    rf"^\s*(?:\S+\s+)?v?(?P<from>{_VERSION})\s*(?:->|→)\s*v?(?P<to>{_VERSION})\s*$"
)


def _core(version: str) -> list[int]:
    """'12.0.3-beta' -> [12, 0, 3, 0] (missing parts are 0, pre-release/build suffix ignored)."""
    parts = [int(p) for p in re.split(r"[-+]", version)[0].split(".")]
    return parts + [0] * (4 - len(parts))


def classify(text: str | None) -> str:
    m = UPGRADE_PATTERN.match(text or "")
    if not m:
        return USAGE
    old, new = m["from"], m["to"]
    a, b = _core(old), _core(new)

    if a > b:
        return f"⚠️ Downgrade ({old} → {new}). Did you swap the versions?"
    if a == b:
        if old == new:
            return f"✅ Already current ({new}). Nothing to do."
        return f"🟡 Low: pre-release/build change ({old} → {new}). Check the release notes."
    if a[0] != b[0]:
        return f"🔴 High: major upgrade ({a[0]} → {b[0]}). Read the migration guide before upgrading."
    if a[1] != b[1]:
        return (
            f"🟠 Medium: minor upgrade ({a[0]}.{a[1]} → {b[0]}.{b[1]}). "
            "New features; should be backward compatible."
        )
    return f"🟡 Low: patch upgrade ({old} → {new}). Bug fixes only; usually safe."


# ---------------------------------------------------------------------------
# The A2A wiring: an AgentExecutor plus an Agent Card, served by Starlette.
# ---------------------------------------------------------------------------
class UpgradeAdvisorExecutor(AgentExecutor):
    async def execute(self, context: RequestContext, event_queue: EventQueue) -> None:
        reply = classify(context.get_user_input())
        # A stateless reply: a Message, not a Task (the job finishes instantly, so there is nothing to track).
        await event_queue.enqueue_event(new_text_message(reply, context_id=context.context_id))

    async def cancel(self, context: RequestContext, event_queue: EventQueue) -> None:
        raise NotImplementedError("Nothing to cancel: replies are instant.")


def build_card(base_url: str) -> AgentCard:
    # The Agent Card is the agent's public "business card": who it is, where to call it, what it can do.
    return AgentCard(
        name="Upgrade Advisor",
        description=(
            "Classifies a dependency upgrade as High (major), Medium (minor) or Low (patch) risk. "
            "Deterministic: no LLM, no API keys."
        ),
        version="1.0.0",
        supported_interfaces=[
            AgentInterface(url=f"{base_url}/a2a", protocol_binding="JSONRPC", protocol_version="1.0")
        ],
        default_input_modes=["text/plain"],
        default_output_modes=["text/plain"],
        capabilities=AgentCapabilities(streaming=True, push_notifications=False),
        skills=[
            AgentSkill(
                id="classify-upgrade",
                name="Classify upgrade",
                description=(
                    "Send '<package> <current> -> <target>' and get the upgrade risk: "
                    "major = High, minor = Medium, patch = Low."
                ),
                tags=["dependencies", "semver", "upgrades"],
                examples=["Newtonsoft.Json 12.0.3 -> 13.0.4", "requests 2.31.0 -> 2.32.3"],
            )
        ],
    )


def main() -> None:
    parser = argparse.ArgumentParser(description="Upgrade Advisor A2A server (Python)")
    parser.add_argument("--port", type=int, default=int(os.environ.get("A2A_PORT", "5101")))
    port = parser.parse_args().port
    base_url = f"http://localhost:{port}"

    card = build_card(base_url)
    handler = DefaultRequestHandler(
        agent_executor=UpgradeAdvisorExecutor(),
        task_store=InMemoryTaskStore(),
        agent_card=card,
    )
    routes = [
        *create_agent_card_routes(card),  # GET /.well-known/agent-card.json
        *create_jsonrpc_routes(handler, "/a2a"),  # POST /a2a (JSON-RPC 2.0)
    ]

    print(f"Upgrade Advisor (Python) listening on {base_url}")
    print(f"  Agent Card: {base_url}/.well-known/agent-card.json")
    print(f"  JSON-RPC:   {base_url}/a2a", flush=True)
    uvicorn.run(Starlette(routes=routes), host="localhost", port=port, log_level="warning")


if __name__ == "__main__":
    main()
