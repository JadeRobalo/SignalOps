# SignalOps Telemetry Platform

SignalOps is a public .NET engineering lab for telemetry ingestion, async processing, SQL-backed alerting, and operational dashboards.

The hiring story is direct: this repo shows the backend shape I want to be judged on for Switzerland/Luxembourg .NET roles. It is close enough to real telemetry work to be credible, without copying employer code or private domain knowledge.

## What It Shows

- .NET 9, ASP.NET Core, EF Core, SQL Server.
- Idempotent telemetry ingestion through message ids and ingestion receipts.
- Alert threshold evaluation in a domain layer that can be tested without infrastructure.
- SQL schema design with useful indexes for device/time/status queries.
- Worker process for background operational snapshots.
- RabbitMQ publisher adapter behind an application interface.
- React/TypeScript dashboard for devices, open alerts, and live operations summary.
- Docker Compose, Dockerfiles, GitHub Actions, and Helm scaffold.

## Current Status

This is a scaffold, not a pretend finished product.

Working now:

- Solution builds on .NET 9.
- Domain tests pass.
- Dashboard production build passes.
- API exposes telemetry, devices, open alerts, summary, and simulation endpoints.
- SQL/RabbitMQ/API/worker can be started through Docker Compose after images are built.

Next real implementation work:

- Add EF migrations instead of `EnsureCreated`.
- Add a real message consumer and outbox worker.
- Add Testcontainers integration tests for SQL and RabbitMQ.
- Add OpenTelemetry traces and metrics export.
- Add load test notes for ingestion throughput.

## Architecture

```mermaid
flowchart LR
    Simulator["Sensor simulator or API caller"] --> Api["SignalOps.Api"]
    Api --> App["Application handlers"]
    App --> Domain["Domain rules"]
    App --> Store["ITelemetryStore"]
    Store --> Sql["SQL Server"]
    App --> Publisher["ITelemetryPublisher"]
    Publisher --> Rabbit["RabbitMQ queue"]
    Worker["SignalOps.Worker"] --> Store
    Dashboard["React dashboard"] --> Api
```

Project layout:

| Path | Purpose |
|---|---|
| `src/SignalOps.Domain` | Entities, enums, anomaly detection rules |
| `src/SignalOps.Application` | Use cases, DTOs, store/publisher ports |
| `src/SignalOps.Infrastructure` | EF Core, SQL mappings, seed data, RabbitMQ/logging publishers |
| `src/SignalOps.Api` | Minimal API endpoints and app composition |
| `src/SignalOps.Worker` | Background process scaffold |
| `dashboard` | React/TypeScript operations dashboard |
| `deploy/helm/signalops` | Kubernetes packaging scaffold |
| `docs` | Architecture notes, tradeoffs, failure modes, interview prep |

## Local Run

Prerequisites:

- .NET SDK 9.
- Node 22.
- Docker Desktop.

Start dependencies:

```powershell
docker compose up -d sql rabbitmq
```

Run the API:

```powershell
dotnet run --project src/SignalOps.Api
```

Seeded device ids:

- `91e2e57b-e064-4cf5-8f9e-68741a5370e5` - Feeder North.
- `7a0a4201-15a5-4774-b6d1-284117f8e51a` - Feeder South.

Create a demo alert:

```powershell
Invoke-RestMethod -Method Post "http://localhost:5204/api/devices/91e2e57b-e064-4cf5-8f9e-68741a5370e5/simulate/TemperatureCelsius?value=91.4"
```

Run the dashboard:

```powershell
Set-Location dashboard
npm run dev
```

Dashboard URL:

```text
http://localhost:5173
```

API endpoints:

| Method | Path | Purpose |
|---|---|---|
| `GET` | `/health` | Process health |
| `GET` | `/api/devices` | Device list and last-reading times |
| `GET` | `/api/alerts/open?limit=25` | Latest open alerts |
| `GET` | `/api/operations/summary` | Dashboard counters |
| `POST` | `/api/telemetry` | Idempotent telemetry ingest |
| `POST` | `/api/devices/{deviceId}/simulate/{sensorType}?value=91.4` | Demo data path |

## Verification

```powershell
dotnet build SignalOps.sln
dotnet test SignalOps.sln
Set-Location dashboard
npm run build
```

## Portfolio Proof Checklist

- [x] Production-shaped solution structure.
- [x] Tested domain rule.
- [x] SQL-backed persistence model.
- [x] Idempotency receipt table.
- [x] RabbitMQ adapter seam.
- [x] API and worker split.
- [x] React dashboard.
- [x] Docker Compose and Dockerfiles.
- [x] CI workflow.
- [x] Helm scaffold.
- [ ] EF migrations.
- [ ] SQL/Rabbit Testcontainers tests.
- [ ] k6 ingestion load test.
- [ ] OpenTelemetry traces and metrics.
- [ ] Demo screenshots or GIF.

## Application Tie-In

Resume bullet after v1:

> Built SignalOps, a public .NET 9 telemetry platform demonstrating ASP.NET Core, EF Core, SQL Server, RabbitMQ-based async processing, idempotent ingestion, real-time operations dashboarding, Docker/Kubernetes packaging, CI, tests, and observability.

Interview angles:

- Why telemetry ingestion should not rely only on synchronous request/response.
- How message ids and ingestion receipts prevent duplicate alert creation.
- Where SQL indexes matter for alert and device dashboard queries.
- Why the first version stays a modular monolith instead of splitting services too early.
- Where RabbitMQ, an outbox, and OpenTelemetry would be added next.
