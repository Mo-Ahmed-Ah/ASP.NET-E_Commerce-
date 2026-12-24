using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Contracts;
using System.Text.Json;

namespace E_Commerce.Application.Services;

internal class CacheServices : ICacheServices
{
    private readonly ICacheRepository _cacheRepository;

    public CacheServices(ICacheRepository cacheRepository)
    {
        _cacheRepository = cacheRepository;
    }

    public async Task<string?> GetDataAsync(string cacheKey)
    => await _cacheRepository.GetCacheAsync(cacheKey);

    public async Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? TTL = null)
    {
        var jsonValue = JsonSerializer.Serialize(cacheValue, new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        await _cacheRepository.SetCachAsync(cacheKey, jsonValue, TTL);
    }
}
