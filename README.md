![nightpike: SSH attack detection](docs/banner.jpg)

![Tests](https://github.com/UmarAminDev/nightpike/actions/workflows/tests.yml/badge.svg)

nightpike reads a server's SSH logs and raises an alert when someone is trying to guess their way in. If one IP address fails to log in 5 or more times within 2 minutes, it creates a single alert and keeps it updated as the attack continues.

## Why I built it

Servers connected to the internet start getting attacked by bots as soon as they're live: password guessing, port scans, and probes for weak spots. Security teams use monitoring tools to track this activity so analysts can focus on what matters. This project is a small version of those tools, built to learn how attacks appear in real logs and how detection works.

## How it works

```mermaid
flowchart LR
    A[SSH log] --> B[Agent<br/>Python]
    B -- failed logins --> C[API<br/>ASP.NET Core]
    C --> D[(PostgreSQL)]
    C --> E[Detector]
    E -- alerts --> D
```

- **Agent (Python):** reads the log, picks out failed logins, and sends each one to the API.
- **API (C#, ASP.NET Core):** checks each event, saves it, and runs the detector.
- **Detector:** counts recent failures from the same IP and decides whether to create or update an alert.
- **Database (PostgreSQL):** stores events and alerts.

The agent only collects, and the API decides. That keeps the detection rule in one place, and the watched server never needs the database password.

## Example

The sample log contains five password guesses in 12 seconds from one address, and one ordinary typo from another. `GET /api/alerts` returns one alert, and the typo is ignored:

```json
[
  {
    "id": 1,
    "attackType": "ssh_brute_force",
    "sourceIp": "45.83.64.12",
    "severity": "high",
    "status": "open",
    "firstSeen": "2026-11-19T08:14:22+00:00",
    "lastSeen": "2026-11-19T08:14:34+00:00",
    "eventCount": 5,
    "createdAt": "2026-12-23T00:23:32.982779+00:00"
  }
]
```

## Run it yourself

You need [.NET 10](https://dotnet.microsoft.com/download), [Docker](https://www.docker.com/), [uv](https://docs.astral.sh/uv/), and `psql`. Replace `<password>` with one of your own.

```bash
# 1. Start the database and create the tables
docker run --name nightpike-db -e POSTGRES_PASSWORD=<password> -e POSTGRES_DB=nightpike -p 5433:5432 -d postgres:18
psql -h localhost -p 5433 -U postgres -d nightpike -f schema.sql

# 2. Give the API its connection string (stored outside the repo)
dotnet user-secrets set "ConnectionStrings:Nightpike" "Host=localhost;Port=5433;Database=nightpike;Username=postgres;Password=<password>" --project api

# 3. Start the API
dotnet run --project api

# 4. In a second terminal, send it the sample log
cd agent
uv run agent
```

Then open http://localhost:5196/api/alerts.

## Tests

```bash
dotnet test tests
```

The tests run the real detector against an in-memory database, and GitHub Actions runs them on every push. They check that:

- one failed login creates no alert
- five failed logins create one alert
- a sixth updates that alert instead of creating another

## Known limits

- An attacker who tries slowly, or from many addresses, stays under the limit.
- The agent rereads the whole log each time, so running it twice sends the same events again.
- The API doesn't check who is sending events yet.

## Next

- [ ] React dashboard to view and resolve alerts
- [ ] Run the agent on a real Linux server
