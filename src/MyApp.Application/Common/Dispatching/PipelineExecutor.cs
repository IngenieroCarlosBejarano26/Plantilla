using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Common.Dispatching;

internal static class PipelineExecutor
{
    public static async Task<Result<TResponse>> ExecuteAsync<TRequest, TResponse>(
        TRequest request,
        Func<Task<Result<TResponse>>> handler,
        IEnumerable<IPipelineBehavior<TRequest, TResponse>> behaviors,
        CancellationToken cancellationToken)
        where TRequest : notnull
    {
        Func<Task<Result<TResponse>>> pipeline = handler;

        foreach (IPipelineBehavior<TRequest, TResponse>? behavior in behaviors.Reverse())
        {
            Func<Task<Result<TResponse>>> next = pipeline;
            pipeline = () => behavior.HandleAsync(request, next, cancellationToken);
        }

        return await pipeline();
    }
}
