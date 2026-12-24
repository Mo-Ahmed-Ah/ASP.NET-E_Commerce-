using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Orders;

namespace E_Commerce.Application.Contracts;

public interface IOrderServices
{
    Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string email);
    Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersForUserAsync(string email);
    Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid id, string email);
    Task<Result<IReadOnlyList<DeliverMethodDto>>> GetDeliveryMethodsAsync();
}
