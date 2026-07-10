using MyApp.SharedKernel.Results;

namespace MyApp.SharedKernel.Cqrs;

public interface ICommandDispatcher
{
    Task<Result> DispatchAsync(ICommand command, CancellationToken cancellationToken = default);

    Task<Result<TResponse>> DispatchAsync<TResponse>(
        ICommand<TResponse> command,
        CancellationToken cancellationToken = default);
}
