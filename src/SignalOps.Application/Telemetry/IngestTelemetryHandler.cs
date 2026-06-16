using Microsoft.Extensions.Logging;
using SignalOps.Application.Abstractions;
using SignalOps.Domain.Entities;
using SignalOps.Domain.Services;

namespace SignalOps.Application.Telemetry;

public sealed class IngestTelemetryHandler(
    ITelemetryStore store,
    ITelemetryPublisher publisher,
    ILogger<IngestTelemetryHandler> logger)
{
    private static readonly Action<ILogger, string, Exception?> DuplicateTelemetryMessage =
        LoggerMessage.Define<string>(
            LogLevel.Information,
            new EventId(1001, nameof(DuplicateTelemetryMessage)),
            "Duplicate telemetry message ignored. MessageId={MessageId}");

    public async Task<IngestTelemetryResult> HandleAsync(
        IngestTelemetryRequest request,
        CancellationToken cancellationToken)
    {
        if (await store.HasIngestionReceiptAsync(request.MessageId, cancellationToken))
        {
            DuplicateTelemetryMessage(logger, request.MessageId, null);
            return IngestTelemetryResult.Duplicate(request.MessageId);
        }

        var reading = TelemetryReading.Create(
            request.DeviceId,
            request.SensorType,
            request.Value,
            request.CapturedAt,
            request.MessageId);

        var rules = await store.GetRulesForDeviceAsync(
            request.DeviceId,
            request.SensorType,
            cancellationToken);

        var alerts = rules
            .Select(rule => AnomalyDetector.Evaluate(reading, rule))
            .OfType<AlertEvent>()
            .ToArray();

        await store.AddReadingAsync(reading, cancellationToken);

        foreach (var alert in alerts)
        {
            await store.AddAlertAsync(alert, cancellationToken);
        }

        await store.AddReceiptAsync(
            new IngestionReceipt(request.MessageId, reading.Id, DateTimeOffset.UtcNow),
            cancellationToken);

        await store.SaveChangesAsync(cancellationToken);

        await publisher.PublishAsync(
            new TelemetryIngestedMessage(
                reading.Id,
                reading.DeviceId,
                reading.SensorType,
                reading.Value,
                reading.CapturedAt,
                alerts.Length,
                reading.MessageId),
            cancellationToken);

        return IngestTelemetryResult.Accepted(reading.Id, alerts.Length);
    }
}
