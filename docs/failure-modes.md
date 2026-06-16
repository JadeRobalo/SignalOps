# Failure Modes

## Duplicate Telemetry Messages

Risk: retries or upstream replays send the same reading twice.

Current handling: `IngestionReceipts` stores `MessageId`; duplicate messages return conflict instead of creating a second reading and second alert.

Next test: integration test that posts the same `MessageId` twice against SQL Server.

## Broker Down After SQL Commit

Risk: the API saves a reading and alerts, then RabbitMQ publish fails.

Current handling: none beyond surfacing the error.

Correct fix: transactional outbox table, worker polling, publish retry, dead-letter path after max attempts.

## SQL Server Unavailable

Risk: API and worker cannot start or query.

Current handling: Docker Compose restarts API/worker. The app still needs proper retry/backoff at startup.

Correct fix: SQL health checks, startup retry policy, clear readiness probe.

## Alert Storm

Risk: a noisy device floods the system with critical alerts.

Current handling: none.

Correct fix: per-device throttling, alert grouping, dedupe window, and a severity escalation policy.

## Stale Dashboard Data

Risk: the dashboard looks current but the API is unreachable or delayed.

Current handling: the dashboard shows an API error state.

Correct fix: include `generatedAt`, last successful refresh time, and eventually SignalR/WebSocket updates with reconnect state.

## Bad Threshold Configuration

Risk: a critical threshold is lower than a warning threshold.

Current handling: `AlertRule` constructor rejects it.

Next test: add validation at API boundary when alert-rule management endpoints exist.

## Migration Drift

Risk: local schema and deployed schema diverge.

Current handling: not solved.

Correct fix: EF migrations in source control, CI migration script generation, and a deployment step that applies migrations deliberately.
