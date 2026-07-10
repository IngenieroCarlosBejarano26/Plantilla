using MyApp.SharedKernel.Results;

namespace MyApp.SharedKernel.Cqrs;

public interface IQueryPipeline
{
    Task<Result<TResponse>> ExecuteAsync<TResponse>(
        IQuery<TResponse> query,
        CancellationToken cancellationToken = default);
}
