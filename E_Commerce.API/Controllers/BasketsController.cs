using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

public class BasketsController : ApiBaseController
{
    private readonly IBasketServices _basketServices;

    public BasketsController(IBasketServices basketServices)
    {
        _basketServices = basketServices;
    }
    [Authorize]
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BasketDto>> GetBasket(string id)
    {
        var result = await _basketServices.GetBasketAsync(id);
        return ToActionResult(result);
    }
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket)
    {
        var result = await _basketServices.CreateOrUpdateBasketAsync(basket);
        return ToActionResult(result);
    }
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> DeleteBasket(string id)
    {
        var result = await _basketServices.DeleteBasketAsync(id);
        return ToActionResult(result);
    }
}
