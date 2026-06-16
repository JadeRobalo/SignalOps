using SignalOps.Domain.Entities;
using SignalOps.Domain.Enums;

namespace SignalOps.Domain.Services;

public sealed class AnomalyDetector
{
    public static AlertEvent? Evaluate(TelemetryReading reading, AlertRule rule)
    {
        if (!rule.AppliesTo(reading))
        {
            return null;
        }

        if (reading.Value >= rule.CriticalThreshold)
        {
            return AlertEvent.Create(reading, AlertSeverity.Critical, rule.CriticalThreshold);
        }

        if (reading.Value >= rule.WarningThreshold)
        {
            return AlertEvent.Create(reading, AlertSeverity.Warning, rule.WarningThreshold);
        }

        return null;
    }
}
