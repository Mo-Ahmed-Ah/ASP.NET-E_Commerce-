using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Baskets;
using StackExchange.Redis;
using System.Text.Json;

namespace E_Commerce.Infrastructure.Repositories;

internal class BasketRepository : IBasketRepository
{
    private readonly IDatabase _database;
    public BasketRepository(IConnectionMultiplexer connection)
    {
        _database = connection.GetDatabase();
    }
    public async Task<CustomerBasket> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TTL = null)
    {
        var value = JsonSerializer.Serialize(basket);
        var resukt = await _database.StringSetAsync(basket.Id, value, TTL ?? TimeSpan.FromDays(7));
        return resukt ? basket : null!;
    }

    public async Task<bool> DeleteBasketAsync(string basketId)
        => await _database.KeyDeleteAsync(basketId);


    public async Task<CustomerBasket?> GetBasketAsync(string basketId)
    {
        var basket = await _database.StringGetAsync(basketId);
        return basket.IsNullOrEmpty ? null! : JsonSerializer.Deserialize<CustomerBasket>(basket!);
    }
}
