using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Common.Dispatching;

public sealed class QueryDispatcher(IQueryPipeline queryPipeline) : IQueryDispatcher
{
    public Task<Result<TResponse>> DispatchAsync<TResponse>(
        IQuery<TResponse> query,
        CancellationToken cancellationToken = default) =>
        queryPipeline.ExecuteAsync(query, cancellationToken);
}
