using SignalOps.Application.Abstractions;

namespace SignalOps.Worker;

public sealed class Worker(
    IServiceProvider serviceProvider,
    ILogger<Worker> logger) : BackgroundService
{
    private static readonly Action<ILogger, int, int, int, int, Exception?> OperationsSnapshot =
        LoggerMessage.Define<int, int, int, int>(
            LogLevel.Information,
            new EventId(3001, nameof(OperationsSnapshot)),
            "Operations snapshot. ActiveDevices={ActiveDevices} OpenAlerts={OpenAlerts} CriticalAlerts={CriticalAlerts} ReadingsLastHour={ReadingsLastHour}");

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = serviceProvider.CreateScope();
            var store = scope.ServiceProvider.GetRequiredService<ITelemetryStore>();
            var summary = await store.GetOperationalSummaryAsync(stoppingToken);

            OperationsSnapshot(
                logger,
                summary.ActiveDevices,
                summary.OpenAlerts,
                summary.CriticalAlerts,
                summary.ReadingsLastHour,
                null);

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
