import time
from pathlib import Path

BOOKMARK = Path("agent.position")


def follow(path: str):
    with open(path) as file:
        if BOOKMARK.exists():
            file.seek(int(BOOKMARK.read_text()))
        else:
            file.seek(0, 2)

        while True:
            line = file.readline()
            if not line:
                time.sleep(1)
                continue
            yield line
            BOOKMARK.write_text(str(file.tell()))
