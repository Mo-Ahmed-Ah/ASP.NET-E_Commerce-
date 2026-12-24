using E_Commerce.Domain.Contracts;
using StackExchange.Redis;

namespace E_Commerce.Infrastructure.Repositories;

internal class CacheRepository : ICacheRepository
{
    private readonly IDatabase _database;
    public CacheRepository(IConnectionMultiplexer connection)
    {
        _database = connection.GetDatabase();
    }
    public async Task<string?> GetCacheAsync(string cacheKey)
    {
        var value = await _database.StringGetAsync(cacheKey);
        return value.IsNullOrEmpty ? null : value.ToString();
    }

    public async Task SetCachAsync(string cacheKey, string cacheValue, TimeSpan? TTL = null)
    {
        await _database.StringSetAsync(cacheKey, cacheValue, TTL ?? TimeSpan.FromMinutes(5));
    }
}
