using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

public class CachingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
{
    private readonly IDistributedCache _cache;

    public CachingBehavior(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        if (request is not ICachableRequest cacheRequest)
            return await next();

        var cached = await _cache.GetStringAsync(cacheRequest.CacheKey);

        if (cached != null)
            return JsonSerializer.Deserialize<TResponse>(cached)!;

        var response = await next();

        await _cache.SetStringAsync(
            cacheRequest.CacheKey,
            JsonSerializer.Serialize(response),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromMinutes(cacheRequest.ExpirationMinutes)
            });

        return response;
    }
}
