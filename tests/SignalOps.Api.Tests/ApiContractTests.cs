using System.Text.Json;
using SignalOps.Application.Telemetry;
using SignalOps.Domain.Enums;

namespace SignalOps.Api.Tests;

public sealed class ApiContractTests
{
    [Fact]
    public void IngestTelemetryRequestSerializesThePublicContract()
    {
        var request = new IngestTelemetryRequest(
            Guid.Parse("91e2e57b-e064-4cf5-8f9e-68741a5370e5"),
            SensorType.TemperatureCelsius,
            86.4m,
            new DateTimeOffset(2026, 5, 21, 8, 30, 0, TimeSpan.Zero),
            "demo-message-001");

        var json = JsonSerializer.Serialize(request);

        Assert.Contains("\"DeviceId\"", json);
        Assert.Contains("\"SensorType\"", json);
        Assert.Contains("\"Value\":86.4", json);
        Assert.Contains("\"MessageId\"", json);
    }
}
