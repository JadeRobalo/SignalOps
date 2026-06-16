using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SignalOps.Application.Abstractions;
using SignalOps.Infrastructure.Data;
using SignalOps.Infrastructure.Messaging;

namespace SignalOps.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSignalOpsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<SignalOpsDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("SignalOpsDb");
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<ITelemetryStore, TelemetryStore>();
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));

        var provider = configuration.GetValue<string>("Messaging:Provider") ?? "logging";
        if (provider.Equals("rabbitmq", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<ITelemetryPublisher, RabbitMqTelemetryPublisher>();
        }
        else
        {
            services.AddSingleton<ITelemetryPublisher, LoggingTelemetryPublisher>();
        }

        return services;
    }
}
