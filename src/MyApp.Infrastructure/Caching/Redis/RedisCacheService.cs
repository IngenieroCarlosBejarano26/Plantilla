using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;
using MyApp.Application.Common.Interfaces;
using StackExchange.Redis;

namespace MyApp.Infrastructure.Caching.Redis;

public sealed class RedisCacheService(
    IConnectionMultiplexer connectionMultiplexer,
    IOptions<RedisOptions> options) : ICacheService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IDatabase _database = connectionMultiplexer.GetDatabase();
    private readonly TimeSpan _defaultExpiration = TimeSpan.FromMinutes(options.Value.DefaultExpirationMinutes);

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        where T : class
    {
        RedisValue value = await _database.StringGetAsync(key);
        return value.IsNullOrEmpty ? null : JsonSerializer.Deserialize<T>((string)value!, JsonOptions);
    }

    public async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? expiration = null,
        CancellationToken cancellationToken = default)
        where T : class
    {
        string json = JsonSerializer.Serialize(value, JsonOptions);
        await _database.StringSetAsync(key, json, expiration ?? _defaultExpiration);
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default) =>
        await _database.KeyDeleteAsync(key);

    public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
    {
        EndPoint[] endpoints = connectionMultiplexer.GetEndPoints();
        foreach (EndPoint endpoint in endpoints)
        {
            IServer server = connectionMultiplexer.GetServer(endpoint);
            await foreach (RedisKey key in server.KeysAsync(pattern: $"{prefix}*"))
            {
                await _database.KeyDeleteAsync(key);
            }
        }
    }
}
