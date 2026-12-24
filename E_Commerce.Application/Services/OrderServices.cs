using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.Spacifications.Orders;
using E_Commerce.Application.Spacifications.Products;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Services;

internal class OrderServices : IOrderServices
{
    private readonly IBasketRepository _basketRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public OrderServices(IBasketRepository basketRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _basketRepository = basketRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string email)
    {
        var Basket = await _basketRepository.GetBasketAsync(orderDto.BasketId);
        if (Basket == null)
            return Result<OrderToReturnDto>.Fail(Error.Failure("Basket Not Found", $"Basket With Id : {orderDto.BasketId} Is Not Found"));
        if (Basket.BasketItems.Count == 0)
            return Result<OrderToReturnDto>.Fail(Error.Validation("Basket Is Empty", $"Basket With Id : {orderDto.BasketId} Is Empty"));
        var OrderItems = new List<OrderItem>(Basket.BasketItems.Count);
        var ProductsIds = Basket.BasketItems.Select(x => x.Id).ToHashSet();
        var Products = (await _unitOfWork.GetRepository<Product, int>().GetAllAsync(new ProductWithIdSpect(ProductsIds))).ToDictionary(x => x.Id);

        foreach (var item in Basket.BasketItems)
        {
            if (!Products.TryGetValue(item.Id, out var product))
                return Result<OrderToReturnDto>.Fail(Error.Failure("Product Not Found", $"Product With Id : {item.Id} Is Not Found"));
            OrderItems.Add(new()
            {
                Price = product.Price,
                Quantity = item.Quantity,
                Product = new ProductItemOrdered
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    PictureUrl = product.PictureUrl
                }
            });
        }

        var OrderAddress = _mapper.Map<OrderAddress>(orderDto.ShipToAddress);

        var DeliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(orderDto.DeliverMethodId);

        if (DeliveryMethod == null)
            return Result<OrderToReturnDto>.Fail(Error.NotFound("Delivery Method Not Found", $"Delivery Method With Id : {orderDto.DeliverMethodId} Is Not Found"));
        var SupTotal = OrderItems.Sum(x => x.Price * x.Quantity);

        var Order = new Order(email, OrderAddress, DeliveryMethod, OrderItems, SupTotal);
        await _unitOfWork.GetRepository<Order, Guid>().AddAsync(Order);
        var result = await _unitOfWork.SaveChangesAsync();
        if (result <= 0)
            return Result<OrderToReturnDto>.Fail(Error.Failure("Order Not Saved", "Failed To Create Order"));
        await _basketRepository.DeleteBasketAsync(Basket.Id);
        return Result<OrderToReturnDto>.Ok(_mapper.Map<OrderToReturnDto>(Order));
    }

    public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersForUserAsync(string email)
    {
        var Orders = await _unitOfWork.GetRepository<Order, Guid>().GetAllAsync(new OrdersSpect(email));
        if (!Orders.Any())
            return Result<IReadOnlyList<OrderToReturnDto>>.Fail(Error.NotFound("Orders Not Found", $"No Orders Found For User With Email : {email}"));
        return Result<IReadOnlyList<OrderToReturnDto>>.Ok(_mapper.Map<IReadOnlyList<OrderToReturnDto>>(Orders));
    }

    public async Task<Result<IReadOnlyList<DeliverMethodDto>>> GetDeliveryMethodsAsync()
    {
        var Methods = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync();
        if (!Methods.Any())
            return Result<IReadOnlyList<DeliverMethodDto>>.Fail(Error.NotFound("Delivery Methods Not Found", "No Delivery Methods Found"));
        return Result<IReadOnlyList<DeliverMethodDto>>.Ok(_mapper.Map<IReadOnlyList<DeliverMethodDto>>(Methods));
    }

    public async Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid id, string email)
    {
        var Order = await _unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(new OrdersSpect(email, id));
        if (Order is null)
            return Result<OrderToReturnDto>.Fail(Error.NotFound("Order Not Found", $"Order With Id : {id} Is Not Found For User With Email : {email}"));
        return Result<OrderToReturnDto>.Ok(_mapper.Map<OrderToReturnDto>(Order));
    }
}
