using SignalOps.Domain.Enums;

namespace SignalOps.Domain.Entities;

public sealed class AlertRule
{
    private AlertRule()
    {
    }

    public AlertRule(
        Guid id,
        Guid deviceId,
        SensorType sensorType,
        decimal warningThreshold,
        decimal criticalThreshold)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Rule id is required.", nameof(id));
        }

        if (deviceId == Guid.Empty)
        {
            throw new ArgumentException("Device id is required.", nameof(deviceId));
        }

        if (criticalThreshold < warningThreshold)
        {
            throw new ArgumentException("Critical threshold must be greater than or equal to warning threshold.");
        }

        Id = id;
        DeviceId = deviceId;
        SensorType = sensorType;
        WarningThreshold = warningThreshold;
        CriticalThreshold = criticalThreshold;
    }

    public Guid Id { get; private set; }

    public Guid DeviceId { get; private set; }

    public Device? Device { get; private set; }

    public SensorType SensorType { get; private set; }

    public decimal WarningThreshold { get; private set; }

    public decimal CriticalThreshold { get; private set; }

    public bool IsEnabled { get; private set; } = true;

    public bool AppliesTo(TelemetryReading reading) =>
        IsEnabled &&
        reading.DeviceId == DeviceId &&
        reading.SensorType == SensorType;
}
