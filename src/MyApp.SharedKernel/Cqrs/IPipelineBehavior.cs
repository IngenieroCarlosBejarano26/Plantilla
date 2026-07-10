using MyApp.SharedKernel.Results;

namespace MyApp.SharedKernel.Cqrs;

public interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : notnull
{
    Task<Result<TResponse>> HandleAsync(
        TRequest request,
        Func<Task<Result<TResponse>>> next,
        CancellationToken cancellationToken = default);
}
