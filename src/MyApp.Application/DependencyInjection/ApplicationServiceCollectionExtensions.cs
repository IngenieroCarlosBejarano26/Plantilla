using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.Common.Behaviors;
using MyApp.Application.Common.Dispatching;
using MyApp.Application.Common.Services;
using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        Assembly applicationAssembly = typeof(ApplicationServiceCollectionExtensions).Assembly;

        services.AddValidatorsFromAssembly(applicationAssembly, includeInternalTypes: true);
        services.AddHandlers(applicationAssembly);

        services.AddScoped<ICommandPipeline, CommandPipeline>();
        services.AddScoped<IQueryPipeline, QueryPipeline>();
        services.AddScoped<ICommandDispatcher, CommandDispatcher>();
        services.AddScoped<IQueryDispatcher, QueryDispatcher>();
        services.AddScoped<IDomainEventPublisher, DomainEventPublisher>();

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));

        return services;
    }

    private static IServiceCollection AddHandlers(this IServiceCollection services, Assembly assembly)
    {
        Type[] handlerInterfaces = new[]
        {
            typeof(ICommandHandler<>),
            typeof(ICommandHandler<,>),
            typeof(IQueryHandler<,>)
        };

        foreach (Type? type in assembly.GetTypes().Where(t => t is { IsAbstract: false, IsInterface: false }))
        {
            foreach (Type? handlerInterface in handlerInterfaces)
            {
                Type? implementedInterface = type.GetInterfaces()
                    .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterface);

                if (implementedInterface is not null)
                {
                    services.AddScoped(implementedInterface, type);
                }
            }
        }

        return services;
    }
}
