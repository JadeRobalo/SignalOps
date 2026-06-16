using SignalOps.Domain.Enums;

namespace SignalOps.Application.Telemetry;

public sealed record TelemetryIngestedMessage(
    Guid ReadingId,
    Guid DeviceId,
    SensorType SensorType,
    decimal Value,
    DateTimeOffset CapturedAt,
    int AlertsCreated,
    string MessageId);
