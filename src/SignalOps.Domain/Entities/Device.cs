namespace SignalOps.Domain.Entities;

public sealed class Device
{
    private Device()
    {
    }

    public Device(Guid id, string name, string site)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Device id is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Device name is required.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(site))
        {
            throw new ArgumentException("Site is required.", nameof(site));
        }

        Id = id;
        Name = name.Trim();
        Site = site.Trim();
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Site { get; private set; } = string.Empty;

    public bool IsActive { get; private set; } = true;

    public ICollection<TelemetryReading> Readings { get; } = new List<TelemetryReading>();

    public ICollection<AlertRule> AlertRules { get; } = new List<AlertRule>();

    public void Deactivate() => IsActive = false;
}
