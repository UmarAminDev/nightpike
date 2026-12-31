import time
from pathlib import Path
import os

BOOKMARK = Path("agent.position")


def follow(path: str):
    with open(path) as file:
        if BOOKMARK.exists():
            position = int(BOOKMARK.read_text())
            if position > os.path.getsize(path):
                position = 0
            file.seek(position)
        else:
            file.seek(0, 2)

        while True:
            line = file.readline()
            if not line:
                if (
                    os.path.exists(path)
                    and os.stat(path).st_ino != os.fstat(file.fileno()).st_ino
                ):
                    file.close()
                    file = open(path)
                    BOOKMARK.write_text("0")
                    continue
                time.sleep(1)
                continue
            yield line
            BOOKMARK.write_text(str(file.tell()))
