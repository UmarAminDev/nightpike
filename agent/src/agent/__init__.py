from agent.parser import parse_line
from agent.sender import send_event
from agent.follower import follow

LOG_FILE = "sample-logs/auth.log"


def main() -> None:
    print(f"Watching {LOG_FILE}")
    for line in follow(LOG_FILE):
        event = parse_line(line)
        if event is None:
            continue
        if send_event(event):
            print(f"Sent failed login from {event['sourceIp']}")