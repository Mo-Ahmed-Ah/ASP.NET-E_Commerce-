using E_Commerce.Domain.Entities.Baskets;

namespace E_Commerce.Domain.Contracts;

public interface IBasketRepository
{
    Task<CustomerBasket?> GetBasketAsync(string id);
    Task<CustomerBasket> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TTL = default);
    Task<bool> DeleteBasketAsync(string basketId);
}
