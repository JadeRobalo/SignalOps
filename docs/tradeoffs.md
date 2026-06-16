# Tradeoffs

## Modular Monolith First

I chose a modular monolith instead of separate API, ingest, alerting, and query services.

Reason: the important hiring signal is boundary discipline, not container count. Splitting services too early would add deployment noise before the data model and failure model are stable.

Cut line: split alert processing into a separate service only after queue-backed ingestion and outbox publishing are real.

## `EnsureCreated` Before Migrations

The scaffold uses `Database.EnsureCreatedAsync()` for fast local startup.

Reason: this is still a local skeleton. Migrations should be added once the schema has survived the first implementation pass.

Cut line: before publishing the repo, add EF migrations and remove `EnsureCreated` from the normal run path.

## Logging Publisher Default

The API defaults to `LoggingTelemetryPublisher`; Docker Compose sets `Messaging__Provider=rabbitmq`.

Reason: local development should not require every dependency for every code path. The application boundary still proves that publishing is not welded into the handler.

Risk: the current handler saves to SQL and then publishes. If RabbitMQ is down after the save, the event can be lost.

Fix: add a transactional outbox and let the worker publish pending events.

## RabbitMQ Connection Per Publish

The RabbitMQ adapter opens a connection per publish.

Reason: it keeps the scaffold small and obvious.

Fix: use a long-lived connection/channel factory or a maintained messaging library once publishing volume matters.

## React Dashboard Scope

The dashboard is deliberately plain: summary metrics, device list, open alerts, and a refresh button.

Reason: the target jobs care more about backend reliability, SQL, messaging, and operations than a polished marketing interface.

Cut line: add charts only after the API has time-series query endpoints worth charting.

## Helm Scaffold

The Helm chart is a packaging skeleton, not a proven cluster deployment.

Reason: it shows how the API and worker would be parameterized in Kubernetes without pretending secrets, ingress, SQL, and RabbitMQ are production-ready.

Fix: add chart tests and a local kind/minikube verification note if Kubernetes becomes a repeated requirement in target ads.
