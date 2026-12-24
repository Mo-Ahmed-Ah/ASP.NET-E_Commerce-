namespace E_Commerce.Application.Contracts;

public interface ICacheServices
{
    Task<string?> GetDataAsync(string cacheKey);
    Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? TTL = default);
}
