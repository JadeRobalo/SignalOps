using Microsoft.Extensions.Logging;
using SignalOps.Application.Abstractions;
using SignalOps.Application.Telemetry;

namespace SignalOps.Infrastructure.Messaging;

public sealed class LoggingTelemetryPublisher(ILogger<LoggingTelemetryPublisher> logger) : ITelemetryPublisher
{
    private static readonly Action<ILogger, Guid, int, Exception?> TelemetryEventPublished =
        LoggerMessage.Define<Guid, int>(
            LogLevel.Information,
            new EventId(2001, nameof(TelemetryEventPublished)),
            "Telemetry event published to logging sink. ReadingId={ReadingId} AlertsCreated={AlertsCreated}");

    public Task PublishAsync(TelemetryIngestedMessage message, CancellationToken cancellationToken)
    {
        TelemetryEventPublished(logger, message.ReadingId, message.AlertsCreated, null);

        return Task.CompletedTask;
    }
}
