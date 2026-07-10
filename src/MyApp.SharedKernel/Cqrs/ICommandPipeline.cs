using MyApp.SharedKernel.Results;

namespace MyApp.SharedKernel.Cqrs;

public interface ICommandPipeline
{
    Task<Result> ExecuteAsync(ICommand command, CancellationToken cancellationToken = default);

    Task<Result<TResponse>> ExecuteAsync<TResponse>(
        ICommand<TResponse> command,
        CancellationToken cancellationToken = default);
}
