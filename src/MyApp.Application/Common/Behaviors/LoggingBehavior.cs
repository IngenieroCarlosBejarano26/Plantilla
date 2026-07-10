using FluentValidation;
using Microsoft.Extensions.Logging;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Common.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<Result<TResponse>> HandleAsync(
        TRequest request,
        Func<Task<Result<TResponse>>> next,
        CancellationToken cancellationToken = default)
    {
        string requestName = typeof(TRequest).Name;

        logger.LogInformation("Handling {RequestName}", requestName);

        Result<TResponse> result = await next().ConfigureAwait(false);

        if (result.IsSuccess)
        {
            logger.LogInformation("Handled {RequestName} successfully", requestName);
        }
        else
        {
            logger.LogWarning(
                "Handled {RequestName} with failure: {ErrorCode} - {ErrorMessage}",
                requestName,
                result.Error.Code,
                result.Error.Message);
        }

        return result;
    }
}
