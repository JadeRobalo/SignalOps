using SignalOps.Domain.Enums;

namespace SignalOps.Domain.Entities;

public sealed class AlertEvent
{
    private AlertEvent()
    {
    }

    private AlertEvent(
        Guid id,
        Guid deviceId,
        Guid telemetryReadingId,
        SensorType sensorType,
        AlertSeverity severity,
        decimal observedValue,
        decimal threshold,
        string summary,
        DateTimeOffset createdAt)
    {
        Id = id;
        DeviceId = deviceId;
        TelemetryReadingId = telemetryReadingId;
        SensorType = sensorType;
        Severity = severity;
        ObservedValue = observedValue;
        Threshold = threshold;
        Summary = summary;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public Guid DeviceId { get; private set; }

    public Device? Device { get; private set; }

    public Guid TelemetryReadingId { get; private set; }

    public TelemetryReading? TelemetryReading { get; private set; }

    public SensorType SensorType { get; private set; }

    public AlertSeverity Severity { get; private set; }

    public AlertStatus Status { get; private set; } = AlertStatus.Open;

    public decimal ObservedValue { get; private set; }

    public decimal Threshold { get; private set; }

    public string Summary { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? ResolvedAt { get; private set; }

    public static AlertEvent Create(
        TelemetryReading reading,
        AlertSeverity severity,
        decimal threshold,
        DateTimeOffset? createdAt = null)
    {
        var summary = $"{severity} {reading.SensorType} anomaly: observed {reading.Value}, threshold {threshold}.";

        return new AlertEvent(
            Guid.NewGuid(),
            reading.DeviceId,
            reading.Id,
            reading.SensorType,
            severity,
            reading.Value,
            threshold,
            summary,
            createdAt ?? DateTimeOffset.UtcNow);
    }

    public void Acknowledge()
    {
        if (Status == AlertStatus.Open)
        {
            Status = AlertStatus.Acknowledged;
        }
    }

    public void Resolve(DateTimeOffset? resolvedAt = null)
    {
        Status = AlertStatus.Resolved;
        ResolvedAt = resolvedAt ?? DateTimeOffset.UtcNow;
    }
}
