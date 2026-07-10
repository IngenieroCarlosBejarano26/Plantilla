using MyApp.Api.Services;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.DependencyInjection;
using MyApp.Infrastructure.DependencyInjection;
using Serilog;

namespace MyApp.Api.Extensions;

public static class WebApplicationBuilderExtensions
{
    public static WebApplicationBuilder AddApi(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, configuration) =>
            configuration
                .ReadFrom.Configuration(context.Configuration)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Application", "MyApp.Api")
                .WriteTo.Console());

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services
            .AddSwagger()
            .AddApiServices()
            .AddInfrastructure(builder.Configuration);

        return builder;
    }
}
