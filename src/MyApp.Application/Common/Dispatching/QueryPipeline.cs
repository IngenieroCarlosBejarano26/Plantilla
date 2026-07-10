using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.Common.Dispatching;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Common.Dispatching;

public sealed class QueryPipeline(IServiceProvider serviceProvider) : IQueryPipeline
{
    public async Task<Result<TResponse>> ExecuteAsync<TResponse>(
        IQuery<TResponse> query,
        CancellationToken cancellationToken = default)
    {
        Type queryType = query.GetType();
        Type handlerType = typeof(IQueryHandler<,>).MakeGenericType(queryType, typeof(TResponse));
        object handler = serviceProvider.GetRequiredService(handlerType);

        MethodInfo method = handlerType.GetMethod(nameof(IQueryHandler<IQuery<TResponse>, TResponse>.HandleAsync))!;

        Func<Task<Result<TResponse>>> handlerDelegate = async () =>
        {
            Task<Result<TResponse>> task = (Task<Result<TResponse>>)method.Invoke(handler, [query, cancellationToken])!;
            return await task.ConfigureAwait(false);
        };

        Type behaviorType = typeof(IPipelineBehavior<,>).MakeGenericType(queryType, typeof(TResponse));
        IEnumerable<IPipelineBehavior<IQuery<TResponse>, TResponse>> behaviors = serviceProvider
            .GetServices(behaviorType)
            .Cast<IPipelineBehavior<IQuery<TResponse>, TResponse>>();

        return await PipelineExecutor.ExecuteAsync(
            query,
            handlerDelegate,
            behaviors,
            cancellationToken).ConfigureAwait(false);
    }
}
