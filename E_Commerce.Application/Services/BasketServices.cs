using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Baskets;

namespace E_Commerce.Application.Services;

internal class BasketServices : IBasketServices
{
    private readonly IBasketRepository _basketRepository;
    private readonly IMapper _mapper;
    public BasketServices(IBasketRepository basketRepository, IMapper mapper)
    {
        _basketRepository = basketRepository;
        _mapper = mapper;
    }

    public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan? TTL = null)
    {
        var customerBasket = _mapper.Map<CustomerBasket>(basket);
        var basketResult = await _basketRepository.CreateOrUpdateBasketAsync(customerBasket, TTL);
        return basketResult == null ? Result<BasketDto>.Fail(Error.Failure("BasketCreate.Failure", "Can Not Create Or Update Busket"))
                                    : Result<BasketDto>.Ok(basket);
    }

    public async Task<Result<bool>> DeleteBasketAsync(string basketId)
    {
        var result = await _basketRepository.DeleteBasketAsync(basketId);
        return result ? Result<bool>.Ok(true)
                      : Result<bool>.Fail(Error.Failure("BasketDelete.Failure", "Can Not Delete Basket"));
    }

    public async Task<Result<BasketDto>> GetBasketAsync(string BasketId)
    {
        var basket = await _basketRepository.GetBasketAsync(BasketId);
        return basket == null ? Result<BasketDto>.Fail(Error.NotFound("Basket Not Found"))
                                    : Result<BasketDto>.Ok(_mapper.Map<BasketDto>(basket));
    }
}
