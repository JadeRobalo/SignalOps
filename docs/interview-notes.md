# Interview Notes

## Short Project Pitch

SignalOps is a .NET 9 telemetry platform I built as a public engineering sample. It ingests simulated infrastructure readings, evaluates threshold rules, creates operational alerts, stores the result in SQL Server, and exposes a React dashboard. The repo is shaped around the backend problems I want to work on more: async processing, idempotency, SQL performance, observability, and cloud packaging.

## Story 1: Idempotency

Question to expect: "What happens if the same telemetry message arrives twice?"

Answer:

The ingest request carries a `MessageId`. Before creating a reading, the handler checks `IngestionReceipts`. If the message has already been processed, the API returns duplicate/conflict and does not create another reading or alert. The SQL model also has a unique index on `TelemetryReadings.MessageId`, so the database backs up the application rule.

Tradeoff:

The current version checks and writes in the application flow. For higher concurrency, I would wrap this in a transaction and rely on the unique constraint as the final authority.

## Story 2: Async Processing

Question to expect: "Why not do everything inside the API request?"

Answer:

Ingestion should accept readings quickly and avoid doing slow downstream work inline. The first scaffold saves the core facts and publishes a `TelemetryIngestedMessage` through an interface. The next step is a transactional outbox so RabbitMQ publishing happens from a worker with retry/dead-letter behavior.

Tradeoff:

The current RabbitMQ adapter publishes after SQL commit, so there is a known lost-event risk. I left that visible in `docs/failure-modes.md` instead of hiding it.

## Story 3: SQL Performance

Question to expect: "Where would SQL performance matter here?"

Answer:

The hot paths are ingest-time rule lookup and dashboard reads. The scaffold indexes alert rules by device, sensor, and enabled state; telemetry readings by device, sensor, and capture time; and alert events by status, severity, and created time.

Next proof:

Add k6 ingestion tests and record before/after query-plan notes once the volume is non-trivial.

## Story 4: Service Boundaries

Question to expect: "Why is this not split into microservices?"

Answer:

The first version is a modular monolith because the boundaries are still changing. The code already separates domain rules, application use cases, infrastructure, API, worker, and dashboard. That gives me the option to split later without paying distributed-system cost upfront.

## CV Bullet

Built SignalOps, a public .NET 9 telemetry platform demonstrating ASP.NET Core, EF Core, SQL Server, RabbitMQ-based async processing, idempotent ingestion, real-time operations dashboarding, Docker/Kubernetes packaging, CI, tests, and observability.
