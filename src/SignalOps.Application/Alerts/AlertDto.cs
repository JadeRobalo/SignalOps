using SignalOps.Domain.Enums;

namespace SignalOps.Application.Alerts;

public sealed record AlertDto(
    Guid Id,
    Guid DeviceId,
    string DeviceName,
    string Site,
    SensorType SensorType,
    AlertSeverity Severity,
    decimal ObservedValue,
    decimal Threshold,
    string Summary,
    DateTimeOffset CreatedAt);
