using SignalOps.Application.Telemetry;

namespace SignalOps.Application.Abstractions;

public interface ITelemetryPublisher
{
    Task PublishAsync(TelemetryIngestedMessage message, CancellationToken cancellationToken);
}
