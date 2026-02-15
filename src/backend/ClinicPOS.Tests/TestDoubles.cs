using ClinicPOS.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ClinicPOS.Tests;

public class InMemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;

    public InMemoryCacheService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class
    {
        if (_cache.TryGetValue(key, out string? json) && json != null)
        {
            return Task.FromResult(JsonSerializer.Deserialize<T>(json));
        }
        return Task.FromResult<T?>(default);
    }

    public Task RemoveAsync(string key, CancellationToken ct = default)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken ct = default) where T : class
    {
        var json = JsonSerializer.Serialize(value);
        _cache.Set(key, json, expiration ?? TimeSpan.FromMinutes(10));
        return Task.CompletedTask;
    }
}

public class NoOpEventPublisher : IEventPublisher
{
    private readonly ILogger<NoOpEventPublisher> _logger;

    public NoOpEventPublisher(ILogger<NoOpEventPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync<T>(string eventName, T payload, CancellationToken ct = default)
    {
        _logger.LogInformation("Test Event Published: {EventName}", eventName);
        return Task.CompletedTask;
    }
}
