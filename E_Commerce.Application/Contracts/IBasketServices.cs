using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Baskets;

namespace E_Commerce.Application.Contracts;

public interface IBasketServices
{
    Task<Result<BasketDto>> GetBasketAsync(string BasketId);
    Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan? TTL = default);
    Task<Result<bool>> DeleteBasketAsync(string basketId);
}
