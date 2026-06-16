using SignalOps.Domain.Enums;

namespace SignalOps.Application.Telemetry;

public sealed record IngestTelemetryRequest(
    Guid DeviceId,
    SensorType SensorType,
    decimal Value,
    DateTimeOffset CapturedAt,
    string MessageId);
