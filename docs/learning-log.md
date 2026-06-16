# Learning Log

## 2026-05-21

Initial scaffold created for Switzerland/Luxembourg .NET applications.

Decisions:

- Use .NET 9 because the target ads pointed at modern .NET rather than legacy ASP.NET MVC.
- Keep the first version as a modular monolith with clear boundaries.
- Model the problem as telemetry ingestion and alerting so it connects to current DNV Smart Cable Guard context without exposing employer code.
- Add RabbitMQ as an adapter seam, but keep logging publisher as the default local path.
- Put written tradeoffs in the repo from day one because that is a stronger senior signal than a larger pile of code.

Open learning items:

- Testcontainers for SQL Server and RabbitMQ.
- Transactional outbox implementation.
- OpenTelemetry traces and metrics in ASP.NET Core.
- k6 ingestion load test.
- Helm validation against a local cluster.
