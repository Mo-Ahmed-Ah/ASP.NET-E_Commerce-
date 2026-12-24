namespace E_Commerce.Domain.Contracts;

public interface ICacheRepository
{
    Task<string?> GetCacheAsync(string cacheKey);
    Task SetCachAsync(string cacheKey, string cacheValue, TimeSpan? TTL = default);
}
