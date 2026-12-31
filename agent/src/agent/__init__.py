import sys

from agent.follower import follow
from agent.parser import parse_line
from agent.sender import send_event


def main() -> None:
    if len(sys.argv) < 2:
        print("Usage: uv run agent <log file>")
        return
    path = sys.argv[1]
    print(f"Watching {path}")
    for line in follow(path):
        event = parse_line(line)
        if event is None:
            continue
        if send_event(event):
            print(f"Sent failed login from {event['sourceIp']}")
