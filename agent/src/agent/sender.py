#Send an event to API
import httpx
import time

API_URL = "http://localhost:5196/api/events"


def send_event(event: dict) -> bool:
    while True:
        try:
            response = httpx.post(API_URL, json=event, timeout=5.0)
            break
        except httpx.RequestError:
            print("Could not reach API. Trying again in 5 seconds.")
            time.sleep(5)
    if response.status_code == 201:
        return True

    print(f"API rejected event ({response.status_code}): {response.text}")
    return False