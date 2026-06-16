namespace SignalOps.Application.Telemetry;

public sealed record OperationalSummary(
    int ActiveDevices,
    int OpenAlerts,
    int CriticalAlerts,
    int ReadingsLastHour,
    DateTimeOffset GeneratedAt);
