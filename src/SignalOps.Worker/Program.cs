using SignalOps.Infrastructure;
using SignalOps.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSignalOpsInfrastructure(builder.Configuration);
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
