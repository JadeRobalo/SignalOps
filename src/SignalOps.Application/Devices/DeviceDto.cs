namespace SignalOps.Application.Devices;

public sealed record DeviceDto(
    Guid Id,
    string Name,
    string Site,
    bool IsActive,
    DateTimeOffset? LastReadingAt);
