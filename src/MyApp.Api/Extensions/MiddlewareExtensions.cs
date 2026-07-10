using MyApp.Api.Middleware;
using MyApp.Api.Services;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.DependencyInjection;

namespace MyApp.Api.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseApiMiddleware(this IApplicationBuilder app) =>
        app.UseMiddleware<CorrelationIdMiddleware>()
           .UseMiddleware<RequestLoggingMiddleware>()
           .UseMiddleware<GlobalExceptionMiddleware>();
}

public static class ApiServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddScoped<ICorrelationIdProvider, CorrelationIdProvider>();
        services.AddApplication();

        return services;
    }
}
