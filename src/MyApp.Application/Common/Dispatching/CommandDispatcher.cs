using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Common.Dispatching;

public sealed class CommandDispatcher(ICommandPipeline commandPipeline) : ICommandDispatcher
{
    public Task<Result> DispatchAsync(ICommand command, CancellationToken cancellationToken = default) =>
        commandPipeline.ExecuteAsync(command, cancellationToken);

    public Task<Result<TResponse>> DispatchAsync<TResponse>(
        ICommand<TResponse> command,
        CancellationToken cancellationToken = default) =>
        commandPipeline.ExecuteAsync(command, cancellationToken);
}
