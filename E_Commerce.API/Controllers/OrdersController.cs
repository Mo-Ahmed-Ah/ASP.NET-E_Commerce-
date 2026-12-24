using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

public class OrdersController : ApiBaseController
{
    private readonly IOrderServices _orderService;
    public OrdersController(IOrderServices orderService)
    {
        _orderService = orderService;
    }
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto order)
        => ToActionResult(await _orderService.CreateOrderAsync(order, GetEmailFromToken()));

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersForUser()
        => ToActionResult(await _orderService.GetAllOrdersForUserAsync(GetEmailFromToken()));

    [Authorize]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderToReturnDto>> GetOrderByIdAndEmailForUser(Guid id)
        => ToActionResult(await _orderService.GetOrderByIdAndEmailForUserAsync(id, GetEmailFromToken()));
    [AllowAnonymous]
    [HttpGet("DeliveryMethod")]
    public async Task<ActionResult<IReadOnlyList<DeliverMethodDto>>> GetDeliveryMethods()
        => ToActionResult(await _orderService.GetDeliveryMethodsAsync());
}
