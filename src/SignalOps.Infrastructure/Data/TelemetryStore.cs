using Microsoft.EntityFrameworkCore;
using SignalOps.Application.Abstractions;
using SignalOps.Application.Alerts;
using SignalOps.Application.Devices;
using SignalOps.Application.Telemetry;
using SignalOps.Domain.Entities;
using SignalOps.Domain.Enums;

namespace SignalOps.Infrastructure.Data;

public sealed class TelemetryStore(SignalOpsDbContext dbContext) : ITelemetryStore
{
    public Task<bool> HasIngestionReceiptAsync(string messageId, CancellationToken cancellationToken) =>
        dbContext.IngestionReceipts.AnyAsync(receipt => receipt.MessageId == messageId, cancellationToken);

    public async Task<IReadOnlyList<AlertRule>> GetRulesForDeviceAsync(
        Guid deviceId,
        SensorType sensorType,
        CancellationToken cancellationToken) =>
        await dbContext.AlertRules
            .Where(rule => rule.DeviceId == deviceId && rule.SensorType == sensorType && rule.IsEnabled)
            .ToListAsync(cancellationToken);

    public async Task AddReadingAsync(TelemetryReading reading, CancellationToken cancellationToken) =>
        await dbContext.TelemetryReadings.AddAsync(reading, cancellationToken);

    public async Task AddAlertAsync(AlertEvent alert, CancellationToken cancellationToken) =>
        await dbContext.AlertEvents.AddAsync(alert, cancellationToken);

    public async Task AddReceiptAsync(IngestionReceipt receipt, CancellationToken cancellationToken) =>
        await dbContext.IngestionReceipts.AddAsync(receipt, cancellationToken);

    public async Task<IReadOnlyList<AlertDto>> GetOpenAlertsAsync(
        int limit,
        CancellationToken cancellationToken) =>
        await dbContext.AlertEvents
            .AsNoTracking()
            .Where(alert => alert.Status == AlertStatus.Open)
            .OrderByDescending(alert => alert.CreatedAt)
            .Take(Math.Clamp(limit, 1, 200))
            .Select(alert => new AlertDto(
                alert.Id,
                alert.DeviceId,
                alert.Device == null ? "Unknown device" : alert.Device.Name,
                alert.Device == null ? "Unknown site" : alert.Device.Site,
                alert.SensorType,
                alert.Severity,
                alert.ObservedValue,
                alert.Threshold,
                alert.Summary,
                alert.CreatedAt))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<DeviceDto>> GetDevicesAsync(CancellationToken cancellationToken) =>
        await dbContext.Devices
            .AsNoTracking()
            .Select(device => new DeviceDto(
                device.Id,
                device.Name,
                device.Site,
                device.IsActive,
                dbContext.TelemetryReadings
                    .Where(reading => reading.DeviceId == device.Id)
                    .Max(reading => (DateTimeOffset?)reading.CapturedAt)))
            .ToListAsync(cancellationToken);

    public async Task<OperationalSummary> GetOperationalSummaryAsync(CancellationToken cancellationToken)
    {
        var since = DateTimeOffset.UtcNow.AddHours(-1);

        var activeDevices = await dbContext.Devices.CountAsync(device => device.IsActive, cancellationToken);
        var openAlerts = await dbContext.AlertEvents.CountAsync(alert => alert.Status == AlertStatus.Open, cancellationToken);
        var criticalAlerts = await dbContext.AlertEvents.CountAsync(
            alert => alert.Status == AlertStatus.Open && alert.Severity == AlertSeverity.Critical,
            cancellationToken);
        var readingsLastHour = await dbContext.TelemetryReadings.CountAsync(
            reading => reading.CapturedAt >= since,
            cancellationToken);

        return new OperationalSummary(
            activeDevices,
            openAlerts,
            criticalAlerts,
            readingsLastHour,
            DateTimeOffset.UtcNow);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
