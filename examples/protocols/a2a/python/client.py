# /// script
# requires-python = ">=3.10"
# dependencies = [
#     "a2a-sdk==1.1.5",
# ]
# ///
"""A2A client: discover an agent from its Agent Card, then send it one message.

Run:  uv run client.py                                      (talks to http://localhost:5100)
      uv run client.py http://localhost:5101 "requests 2.31.0 -> 2.32.3"
"""

import asyncio
import sys

import httpx

from a2a.client import A2ACardResolver, A2AClientError, ClientConfig, create_client
from a2a.helpers import get_stream_response_text, new_text_message
from a2a.types import Role, SendMessageRequest


async def main(base_url: str, text: str) -> int:
    try:
        # 1. Discovery: GET {base_url}/.well-known/agent-card.json
        async with httpx.AsyncClient() as http:
            card = await A2ACardResolver(httpx_client=http, base_url=base_url).get_agent_card()

        print(f"Agent card from {base_url.rstrip('/')}/.well-known/agent-card.json")
        print(f"  Name:        {card.name}")
        print(f"  Description: {card.description}")
        print(f"  Version:     {card.version}")
        for i in card.supported_interfaces:
            print(f"  Endpoint:    {i.protocol_binding} {i.url} (protocol {i.protocol_version})")
        print("  Skills:")
        for skill in card.skills:
            print(f"    - {skill.id} ({skill.name}): {skill.description}")
            for example in skill.examples:
                print(f"      e.g. {example}")

        # 2. create_client picks a transport the card advertises (JSON-RPC here) and sends "SendMessage".
        client = await create_client(agent=card, client_config=ClientConfig(streaming=False))
        request = SendMessageRequest(message=new_text_message(text, role=Role.ROLE_USER))
        replies = []
        # 3. Each event is a StreamResponse holding a Message (quick reply) or a Task (tracked work).
        async for event in client.send_message(request):
            replies.append(get_stream_response_text(event) or "(empty response)")
        await client.close()

        print()
        print(f"You:   {text}")
        print(f"Agent: {chr(10).join(replies)}")
        return 0
    except (httpx.HTTPError, A2AClientError) as ex:
        print(f"Could not talk to the agent at {base_url}: {ex}", file=sys.stderr)
        return 1


if __name__ == "__main__":
    url = sys.argv[1] if len(sys.argv) > 1 else "http://localhost:5100"
    message = sys.argv[2] if len(sys.argv) > 2 else "Newtonsoft.Json 12.0.3 -> 13.0.4"
    sys.exit(asyncio.run(main(url, message)))
