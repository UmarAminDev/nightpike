![nightpike: SSH attack detection](docs/banner.jpg)

![Tests](https://github.com/UmarAminDev/nightpike/actions/workflows/tests.yml/badge.svg)

nightpike watches the SSH log on a Linux server and creates an alert when an IP address fails to log in 5 or more times within 2 minutes. Alerts show up on a React dashboard.

It's running on a small Azure server I set up as a honeypot. The first connection from an unknown IP came in less than a second after SSH started.

## Why I built it

I wanted to build a full-stack project that works with real activity instead of made-up data. Security analysts use tools that collect logs, spot attacks, and put them on a dashboard, so I built a small version of one to learn how that works from start to finish.

I started with SSH brute force because it happens to almost any server that's online. Putting my own server on the internet meant I could see who was actually trying to get in.

## How it works

```mermaid
flowchart LR
    subgraph Azure[Linux server on Azure]
        A[SSH log] --> B[Agent<br/>Python]
    end
    subgraph Local[My computer]
        C[API<br/>ASP.NET Core] --> D[(PostgreSQL)]
        C --> E[Detector]
        E -- alerts --> D
        F[Dashboard<br/>React] -- every 5 seconds --> C
    end
    B -- SSH tunnel --> C
```

- **Agent (Python):** follows the log, picks out failed logins, and sends each one to the API.
- **API (C#, ASP.NET Core):** checks each event, saves it, and runs the detector.
- **Detector:** counts recent failures from the same IP and decides whether to create or update an alert.
- **Database (PostgreSQL):** stores events and alerts.
- **Dashboard (React, TypeScript):** shows each attack on a 24 hour timeline and lets you resolve alerts.

The agent doesn't make any decisions. Detection happens in the API, so the server being watched never needs the database password.

## Severity

Severity is recalculated on every failed login, so an alert can go from low to high while an attack is happening.

| Failed logins | Severity |
|---|---|
| 5 to 19 | Low |
| 20 to 49 | Medium |
| 50 or more | High |

The dashboard links each alert to its MITRE ATT&CK technique, [T1110 Brute Force](https://attack.mitre.org/techniques/T1110/).

## Handling failures

- If the API is down, the agent retries the same event every 5 seconds. New attempts stay in the log until it gets through.
- If the agent restarts, it continues from its last saved position in the log. The position is saved after an event is sent, so a crash can cause a duplicate but not a missed event.
- If the dashboard can't reach the API, it shows a warning instead of the alert count.

## Honeypot setup

- Ubuntu 24.04 on an Azure B2ats_v2
- SSH accepts password attempts so they get logged, but no account on the server has a password. I log in with a key.
- The agent runs as a systemd service
- The agent reaches the API through a reverse SSH tunnel, so the API isn't exposed to the internet

## Run it yourself

You need [.NET 10](https://dotnet.microsoft.com/download), [Docker](https://www.docker.com/), [uv](https://docs.astral.sh/uv/), [Node.js](https://nodejs.org/), and `psql`. Replace `<password>` with one of your own.

```bash
# 1. Start the database and create the tables
docker run --name nightpike-db -e POSTGRES_PASSWORD=<password> -e POSTGRES_DB=nightpike -p 5433:5432 -d postgres:18
psql -h localhost -p 5433 -U postgres -d nightpike -f schema.sql

# 2. Give the API its connection string (stored outside the repo)
dotnet user-secrets set "ConnectionStrings:Nightpike" "Host=localhost;Port=5433;Database=nightpike;Username=postgres;Password=<password>" --project api

# 3. Start the API
dotnet run --project api

# 4. In a second terminal, start the dashboard
cd dashboard
npm install
npm run dev

# 5. In a third terminal, send the sample log
cd agent
echo 0 > agent.position   # start from the beginning of the file
uv run agent sample-logs/auth.log
```

Then open http://localhost:5173. The sample log has five failed logins from one IP and a single typo from another, so you should see one alert.

On a real server, run `uv run agent /var/log/auth.log`. With no saved position it starts at the end of the file, so only new attempts are sent.

## Tests

```bash
dotnet test tests
```

The tests use an in-memory database and run on every push with GitHub Actions. They check that:

- one failed login creates no alert
- five failed logins create one alert
- a sixth updates that alert instead of creating another
- twenty failed logins raise the severity to medium

## Known limits

- An attacker who tries slowly, or from many addresses, stays under the limit.
- The agent doesn't handle log rotation yet, so it stops seeing new attempts when Linux starts a new log file.
- The API doesn't check who is sending events.
- A successful login after many failures isn't flagged yet.

## Next

- [ ] Handle log rotation
- [ ] Alert when a login succeeds after many failures
- [ ] Start everything with Docker Compose
- [ ] Tests for the Python agent
