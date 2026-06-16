# Roadmap

## Milestone 1 - Scaffold

- [x] Solution structure.
- [x] Domain entities and anomaly detection.
- [x] API ingest/query endpoints.
- [x] SQL Server EF Core mapping.
- [x] Worker process scaffold.
- [x] React dashboard.
- [x] Docker/CI/Helm assets.
- [x] Baseline docs.

## Milestone 2 - Reliability

- [ ] Add EF migrations.
- [ ] Add transactional outbox table.
- [ ] Move RabbitMQ publishing into the worker.
- [ ] Add retry count, next-attempt time, and dead-letter status.
- [ ] Add duplicate-message integration test.

## Milestone 3 - Observability

- [ ] Add OpenTelemetry traces for ingest, rule evaluation, SQL save, publish.
- [ ] Add metrics for readings accepted, duplicates, alerts created, publish failures.
- [ ] Add health/readiness endpoints that check SQL and RabbitMQ.
- [ ] Add dashboard last-refresh state.

## Milestone 4 - Performance

- [ ] Add k6 ingestion test.
- [ ] Add seed script for bulk devices/readings.
- [ ] Capture query plan notes for alert dashboard reads.
- [ ] Add before/after index notes.

## Milestone 5 - Portfolio Finish

- [ ] Add screenshots or a short GIF.
- [ ] Add a 3-minute demo script.
- [ ] Add architecture decision records.
- [ ] Add `v1.0` release notes once the reliability path is implemented.
