# Architecture

SignalOps uses a modular monolith first. The point is to make boundaries visible without forcing service distribution before the domain deserves it.

## Runtime Components

| Component | Responsibility |
|---|---|
| `SignalOps.Api` | HTTP boundary, request validation, endpoint composition |
| `SignalOps.Application` | Use cases, DTOs, ports for storage and publishing |
| `SignalOps.Domain` | Entities and anomaly detection rules |
| `SignalOps.Infrastructure` | SQL Server persistence, seed data, RabbitMQ/logging publishers |
| `SignalOps.Worker` | Background process scaffold for later queue/outbox processing |
| `dashboard` | Operations view over summary, devices, and alerts |

## Data Flow

1. A telemetry reading enters through `/api/telemetry` or the simulation endpoint.
2. `IngestTelemetryHandler` checks whether the message id already exists.
3. A `TelemetryReading` is created in the domain model.
4. Matching `AlertRule` rows are loaded for the device and sensor.
5. `AnomalyDetector` creates `AlertEvent` rows when thresholds are crossed.
6. `IngestionReceipt` stores the message id so the same reading cannot create duplicate alerts.
7. The publisher emits a `TelemetryIngestedMessage` through logging or RabbitMQ.
8. The dashboard reads operational state from API query endpoints.

## SQL Model

Core tables:

- `Devices`
- `TelemetryReadings`
- `AlertRules`
- `AlertEvents`
- `IngestionReceipts`

Useful indexes already defined in EF Core mapping:

- `TelemetryReadings.MessageId` unique index for idempotency.
- `TelemetryReadings.DeviceId + SensorType + CapturedAt` for time-window reads.
- `AlertRules.DeviceId + SensorType + IsEnabled` for ingest-time rule lookup.
- `AlertEvents.Status + Severity + CreatedAt` for operations dashboard queries.

## Boundary Choices

The API depends on application and infrastructure. The application layer depends only on domain and abstractions. Domain has no infrastructure dependency.

RabbitMQ is behind `ITelemetryPublisher`. The first working path defaults to a logging publisher so the API can run before RabbitMQ is configured. Docker Compose switches the provider to RabbitMQ.

## Planned Sequence

The next technical step is a transactional outbox:

```mermaid
sequenceDiagram
    participant API
    participant SQL
    participant Worker
    participant Rabbit

    API->>SQL: Save reading, alerts, receipt, outbox message
    Worker->>SQL: Poll pending outbox messages
    Worker->>Rabbit: Publish telemetry event
    Worker->>SQL: Mark outbox message as published
```

That removes the current post-commit publish risk without forcing the API to own broker reliability.
