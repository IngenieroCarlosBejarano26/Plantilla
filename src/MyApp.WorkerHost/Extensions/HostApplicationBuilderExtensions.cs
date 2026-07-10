using MyApp.Application.Common.Interfaces;
using MyApp.Application.DependencyInjection;
using MyApp.Infrastructure.DependencyInjection;
using MyApp.WorkerHost.HostedServices;
using MyApp.WorkerHost.Services;
using Serilog;

namespace MyApp.WorkerHost.Extensions;

public static class HostApplicationBuilderExtensions
{
    public static HostApplicationBuilder AddWorkerHost(this HostApplicationBuilder builder)
    {
        builder.Services.AddSerilog((_, configuration) =>
            configuration
                .MinimumLevel.Information()
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Application", "MyApp.WorkerHost")
                .WriteTo.Console());

        builder.Services.AddSingleton<ICorrelationIdProvider, WorkerCorrelationIdProvider>();
        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);

        builder.Services.AddHostedService<KafkaConsumerHostedService>();
        builder.Services.AddHostedService<OutboxProcessorHostedService>();
        builder.Services.AddHostedService<InboxProcessorHostedService>();

        return builder;
    }
}
