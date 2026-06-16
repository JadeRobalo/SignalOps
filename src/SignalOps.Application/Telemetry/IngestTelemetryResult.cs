namespace SignalOps.Application.Telemetry;

public sealed record IngestTelemetryResult(
    string Status,
    Guid? ReadingId,
    string? MessageId,
    int AlertsCreated)
{
    public static IngestTelemetryResult Accepted(Guid readingId, int alertsCreated) =>
        new("accepted", readingId, null, alertsCreated);

    public static IngestTelemetryResult Duplicate(string messageId) =>
        new("duplicate", null, messageId, 0);
}
