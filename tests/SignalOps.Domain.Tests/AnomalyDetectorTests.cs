using SignalOps.Domain.Entities;
using SignalOps.Domain.Enums;
using SignalOps.Domain.Services;

namespace SignalOps.Domain.Tests;

public sealed class AnomalyDetectorTests
{
    [Fact]
    public void EvaluateReturnsCriticalAlertWhenReadingExceedsCriticalThreshold()
    {
        var deviceId = Guid.NewGuid();
        var reading = TelemetryReading.Create(
            deviceId,
            SensorType.TemperatureCelsius,
            91.3m,
            DateTimeOffset.UtcNow,
            "msg-critical");
        var rule = new AlertRule(
            Guid.NewGuid(),
            deviceId,
            SensorType.TemperatureCelsius,
            warningThreshold: 70m,
            criticalThreshold: 85m);

        var alert = AnomalyDetector.Evaluate(reading, rule);

        Assert.NotNull(alert);
        Assert.Equal(AlertSeverity.Critical, alert.Severity);
        Assert.Equal(91.3m, alert.ObservedValue);
        Assert.Equal(85m, alert.Threshold);
    }

    [Fact]
    public void EvaluateReturnsWarningAlertWhenReadingExceedsWarningThresholdOnly()
    {
        var deviceId = Guid.NewGuid();
        var reading = TelemetryReading.Create(
            deviceId,
            SensorType.VibrationMmPerSecond,
            9.5m,
            DateTimeOffset.UtcNow,
            "msg-warning");
        var rule = new AlertRule(
            Guid.NewGuid(),
            deviceId,
            SensorType.VibrationMmPerSecond,
            warningThreshold: 8m,
            criticalThreshold: 12m);

        var alert = AnomalyDetector.Evaluate(reading, rule);

        Assert.NotNull(alert);
        Assert.Equal(AlertSeverity.Warning, alert.Severity);
        Assert.Equal(8m, alert.Threshold);
    }

    [Fact]
    public void EvaluateReturnsNoAlertWhenReadingIsInsideThresholds()
    {
        var deviceId = Guid.NewGuid();
        var reading = TelemetryReading.Create(
            deviceId,
            SensorType.Voltage,
            231m,
            DateTimeOffset.UtcNow,
            "msg-normal");
        var rule = new AlertRule(
            Guid.NewGuid(),
            deviceId,
            SensorType.Voltage,
            warningThreshold: 240m,
            criticalThreshold: 260m);

        var alert = AnomalyDetector.Evaluate(reading, rule);

        Assert.Null(alert);
    }
}
