using System.Text.Json.Serialization;
using SignalOps.Application.Abstractions;
using SignalOps.Application.Telemetry;
using SignalOps.Domain.Enums;
using SignalOps.Infrastructure;
using SignalOps.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddSignalOpsInfrastructure(builder.Configuration);
builder.Services.AddScoped<IngestTelemetryHandler>();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("dashboard", policy =>
    {
        policy
            .WithOrigins(builder.Configuration.GetSection("Dashboard:AllowedOrigins").Get<string[]>() ?? [])
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("dashboard");

if (app.Configuration.GetValue<bool>("Database:EnsureCreated"))
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<SignalOpsDbContext>();
    await dbContext.Database.EnsureCreatedAsync();

    if (app.Configuration.GetValue<bool>("Database:Seed"))
    {
        await SeedData.EnsureSeededAsync(dbContext, CancellationToken.None);
    }
}

app.MapHealthChecks("/health");

app.MapGet("/", () => Results.Redirect("/openapi/v1.json"))
    .ExcludeFromDescription();

app.MapPost(
        "/api/telemetry",
        async (
            IngestTelemetryRequest request,
            IngestTelemetryHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.Status == "duplicate"
                ? Results.Conflict(result)
                : Results.Accepted($"/api/telemetry/{result.ReadingId}", result);
        })
    .WithName("IngestTelemetry");

app.MapGet(
        "/api/alerts/open",
        async (int? limit, ITelemetryStore store, CancellationToken cancellationToken) =>
            Results.Ok(await store.GetOpenAlertsAsync(limit ?? 50, cancellationToken)))
    .WithName("GetOpenAlerts");

app.MapGet(
        "/api/devices",
        async (ITelemetryStore store, CancellationToken cancellationToken) =>
            Results.Ok(await store.GetDevicesAsync(cancellationToken)))
    .WithName("GetDevices");

app.MapGet(
        "/api/operations/summary",
        async (ITelemetryStore store, CancellationToken cancellationToken) =>
            Results.Ok(await store.GetOperationalSummaryAsync(cancellationToken)))
    .WithName("GetOperationalSummary");

app.MapPost(
        "/api/devices/{deviceId:guid}/simulate/{sensorType}",
        async (
            Guid deviceId,
            SensorType sensorType,
            decimal value,
            IngestTelemetryHandler handler,
            CancellationToken cancellationToken) =>
        {
            var request = new IngestTelemetryRequest(
                deviceId,
                sensorType,
                value,
                DateTimeOffset.UtcNow,
                $"sim-{Guid.NewGuid():N}");

            var result = await handler.HandleAsync(request, cancellationToken);
            return Results.Accepted($"/api/telemetry/{result.ReadingId}", result);
        })
    .WithName("SimulateTelemetry");

app.Run();

public partial class Program;
