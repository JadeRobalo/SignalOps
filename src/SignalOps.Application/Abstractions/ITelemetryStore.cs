using SignalOps.Application.Alerts;
using SignalOps.Application.Devices;
using SignalOps.Application.Telemetry;
using SignalOps.Domain.Entities;
using SignalOps.Domain.Enums;

namespace SignalOps.Application.Abstractions;

public interface ITelemetryStore
{
    Task<bool> HasIngestionReceiptAsync(string messageId, CancellationToken cancellationToken);

    Task<IReadOnlyList<AlertRule>> GetRulesForDeviceAsync(
        Guid deviceId,
        SensorType sensorType,
        CancellationToken cancellationToken);

    Task AddReadingAsync(TelemetryReading reading, CancellationToken cancellationToken);

    Task AddAlertAsync(AlertEvent alert, CancellationToken cancellationToken);

    Task AddReceiptAsync(IngestionReceipt receipt, CancellationToken cancellationToken);

    Task<IReadOnlyList<AlertDto>> GetOpenAlertsAsync(int limit, CancellationToken cancellationToken);

    Task<IReadOnlyList<DeviceDto>> GetDevicesAsync(CancellationToken cancellationToken);

    Task<OperationalSummary> GetOperationalSummaryAsync(CancellationToken cancellationToken);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
