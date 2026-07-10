using MyApp.Application.Common.Interfaces;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Common.Behaviors;

public interface ICacheableQuery
{
    string CacheKey { get; }
    TimeSpan? CacheExpiration { get; }
}

public sealed class CachingBehavior<TRequest, TResponse>(ICacheService cacheService)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : class
{
    public async Task<Result<TResponse>> HandleAsync(
        TRequest request,
        Func<Task<Result<TResponse>>> next,
        CancellationToken cancellationToken = default)
    {
        if (request is not ICacheableQuery cacheableQuery)
        {
            return await next().ConfigureAwait(false);
        }

        TResponse? cached = await cacheService
            .GetAsync<TResponse>(cacheableQuery.CacheKey, cancellationToken)
            .ConfigureAwait(false);

        if (cached is not null)
        {
            return Result.Success(cached);
        }

        Result<TResponse> result = await next().ConfigureAwait(false);

        if (result.IsSuccess)
        {
            await cacheService
                .SetAsync(
                    cacheableQuery.CacheKey,
                    result.Value,
                    cacheableQuery.CacheExpiration,
                    cancellationToken)
                .ConfigureAwait(false);
        }

        return result;
    }
}
