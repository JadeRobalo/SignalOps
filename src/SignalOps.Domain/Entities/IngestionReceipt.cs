namespace SignalOps.Domain.Entities;

public sealed class IngestionReceipt
{
    private IngestionReceipt()
    {
    }

    public IngestionReceipt(string messageId, Guid telemetryReadingId, DateTimeOffset receivedAt)
    {
        if (string.IsNullOrWhiteSpace(messageId))
        {
            throw new ArgumentException("Message id is required.", nameof(messageId));
        }

        if (telemetryReadingId == Guid.Empty)
        {
            throw new ArgumentException("Telemetry reading id is required.", nameof(telemetryReadingId));
        }

        MessageId = messageId.Trim();
        TelemetryReadingId = telemetryReadingId;
        ReceivedAt = receivedAt;
    }

    public string MessageId { get; private set; } = string.Empty;

    public Guid TelemetryReadingId { get; private set; }

    public TelemetryReading? TelemetryReading { get; private set; }

    public DateTimeOffset ReceivedAt { get; private set; }
}
