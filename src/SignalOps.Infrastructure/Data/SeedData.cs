using Microsoft.EntityFrameworkCore;
using SignalOps.Domain.Entities;
using SignalOps.Domain.Enums;

namespace SignalOps.Infrastructure.Data;

public static class SeedData
{
    public static readonly Guid FeederNorthId = Guid.Parse("91e2e57b-e064-4cf5-8f9e-68741a5370e5");

    public static readonly Guid FeederSouthId = Guid.Parse("7a0a4201-15a5-4774-b6d1-284117f8e51a");

    public static async Task EnsureSeededAsync(
        SignalOpsDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (await dbContext.Devices.AnyAsync(cancellationToken))
        {
            return;
        }

        var feederNorth = new Device(FeederNorthId, "Feeder North", "Rotterdam pilot yard");
        var feederSouth = new Device(FeederSouthId, "Feeder South", "Luxembourg substation");

        dbContext.Devices.AddRange(feederNorth, feederSouth);

        dbContext.AlertRules.AddRange(
            new AlertRule(Guid.NewGuid(), FeederNorthId, SensorType.TemperatureCelsius, 70m, 85m),
            new AlertRule(Guid.NewGuid(), FeederNorthId, SensorType.VibrationMmPerSecond, 8m, 12m),
            new AlertRule(Guid.NewGuid(), FeederSouthId, SensorType.SignalNoiseRatio, 55m, 72m),
            new AlertRule(Guid.NewGuid(), FeederSouthId, SensorType.Voltage, 240m, 260m));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
