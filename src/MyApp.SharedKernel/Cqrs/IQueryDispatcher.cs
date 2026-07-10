using MyApp.SharedKernel.Results;

namespace MyApp.SharedKernel.Cqrs;

public interface IQueryDispatcher
{
    Task<Result<TResponse>> DispatchAsync<TResponse>(
        IQuery<TResponse> query,
        CancellationToken cancellationToken = default);
}
