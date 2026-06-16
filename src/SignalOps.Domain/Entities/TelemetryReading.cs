using SignalOps.Domain.Enums;

namespace SignalOps.Domain.Entities;

public sealed class TelemetryReading
{
    private TelemetryReading()
    {
    }

    private TelemetryReading(
        Guid id,
        Guid deviceId,
        SensorType sensorType,
        decimal value,
        DateTimeOffset capturedAt,
        DateTimeOffset ingestedAt,
        string messageId)
    {
        Id = id;
        DeviceId = deviceId;
        SensorType = sensorType;
        Value = value;
        CapturedAt = capturedAt;
        IngestedAt = ingestedAt;
        MessageId = messageId;
    }

    public Guid Id { get; private set; }

    public Guid DeviceId { get; private set; }

    public Device? Device { get; private set; }

    public SensorType SensorType { get; private set; }

    public decimal Value { get; private set; }

    public DateTimeOffset CapturedAt { get; private set; }

    public DateTimeOffset IngestedAt { get; private set; }

    public string MessageId { get; private set; } = string.Empty;

    public static TelemetryReading Create(
        Guid deviceId,
        SensorType sensorType,
        decimal value,
        DateTimeOffset capturedAt,
        string messageId,
        DateTimeOffset? ingestedAt = null)
    {
        if (deviceId == Guid.Empty)
        {
            throw new ArgumentException("Device id is required.", nameof(deviceId));
        }

        if (string.IsNullOrWhiteSpace(messageId))
        {
            throw new ArgumentException("Message id is required for idempotency.", nameof(messageId));
        }

        return new TelemetryReading(
            Guid.NewGuid(),
            deviceId,
            sensorType,
            value,
            capturedAt,
            ingestedAt ?? DateTimeOffset.UtcNow,
            messageId.Trim());
    }
}
