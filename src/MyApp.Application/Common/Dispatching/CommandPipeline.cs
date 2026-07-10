using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Common.Dispatching;

public sealed class CommandPipeline(IServiceProvider serviceProvider) : ICommandPipeline
{
    public async Task<Result> ExecuteAsync(ICommand command, CancellationToken cancellationToken = default)
    {
        Type commandType = command.GetType();
        Type handlerType = typeof(ICommandHandler<>).MakeGenericType(commandType);
        object handler = serviceProvider.GetRequiredService(handlerType);
        MethodInfo method = handlerType.GetMethod(nameof(ICommandHandler<ICommand>.HandleAsync))!;

        Func<Task<Result<object?>>> handlerDelegate = async () =>
        {
            Task<Result> task = (Task<Result>)method.Invoke(handler, [command, cancellationToken])!;
            Result result = await task.ConfigureAwait(false);
            return result.IsSuccess
                ? Result.Success<object?>(null)
                : Result.Failure<object?>(result.Error);
        };

        Result<object?> pipelineResult = await RunPipelineAsync(
            command,
            commandType,
            typeof(object),
            handlerDelegate,
            cancellationToken).ConfigureAwait(false);

        return pipelineResult.IsSuccess
            ? Result.Success()
            : Result.Failure(pipelineResult.Error);
    }

    public async Task<Result<TResponse>> ExecuteAsync<TResponse>(
        ICommand<TResponse> command,
        CancellationToken cancellationToken = default)
    {
        Type commandType = command.GetType();
        Type handlerType = typeof(ICommandHandler<,>).MakeGenericType(commandType, typeof(TResponse));
        object handler = serviceProvider.GetRequiredService(handlerType);
        MethodInfo method = handlerType.GetMethod(nameof(ICommandHandler<ICommand<TResponse>, TResponse>.HandleAsync))!;

        Func<Task<Result<TResponse>>> handlerDelegate = async () =>
        {
            Task<Result<TResponse>> task = (Task<Result<TResponse>>)method.Invoke(handler, [command, cancellationToken])!;
            return await task.ConfigureAwait(false);
        };

        return await RunPipelineAsync(
            command,
            commandType,
            typeof(TResponse),
            handlerDelegate,
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<Result<TResponse>> RunPipelineAsync<TRequest, TResponse>(
        TRequest request,
        Type requestType,
        Type responseType,
        Func<Task<Result<TResponse>>> handler,
        CancellationToken cancellationToken)
        where TRequest : notnull
    {
        Type behaviorInterfaceType = typeof(IPipelineBehavior<,>).MakeGenericType(requestType, responseType);
        List<object?> behaviors = serviceProvider.GetServices(behaviorInterfaceType).Reverse().ToList();

        Func<Task<Result<TResponse>>> pipeline = handler;

        foreach (object? behavior in behaviors)
        {
            Func<Task<Result<TResponse>>> next = pipeline;
            MethodInfo handleMethod = behaviorInterfaceType.GetMethod(nameof(IPipelineBehavior<TRequest, TResponse>.HandleAsync))!;

            pipeline = () =>
            {
                Task<Result<TResponse>> task = (Task<Result<TResponse>>)handleMethod.Invoke(
                    behavior,
                    [request, next, cancellationToken])!;

                return task;
            };
        }

        return await pipeline().ConfigureAwait(false);
    }
}
