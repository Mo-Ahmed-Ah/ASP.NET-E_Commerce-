using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Spacifications.Orders;

internal class OrdersSpect : BaseSpacifications<Order, Guid>
{
    public OrdersSpect(string email) : base(x => x.BuyerEmail == email)
    {
        AddInclude(x => x.DeliveryMethod);
        AddInclude(x => x.Items);
        AddOrderByDescending(x => x.OrderDate);
    }
    public OrdersSpect(string email, Guid id) : base(x => x.BuyerEmail == email && x.Id == id)
    {
        AddInclude(x => x.DeliveryMethod);
        AddInclude(x => x.Items);
    }
}
