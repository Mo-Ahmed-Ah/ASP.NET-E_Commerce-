using E_Commerce.Domain.Entities.Common;

namespace E_Commerce.Domain.Entities.Orders;

public class Order : BaseEntity<Guid>
{
    public Order()
    {

    }
    public Order(string buyerEmail, OrderAddress shipToAddress, DeliveryMethod deliveryMethod, ICollection<OrderItem> items, decimal subTotal)
    {
        BuyerEmail = buyerEmail;
        ShipToAddress = shipToAddress;
        DeliveryMethod = deliveryMethod;
        Items = items;
        SubTotal = subTotal;
    }

    public string BuyerEmail { get; set; } = default!;
    public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
    public OrderStatus Status { get; set; } = OrderStatus.Panding;
    public OrderAddress ShipToAddress { get; set; } = default!;
    public DeliveryMethod DeliveryMethod { get; set; } = default!;
    public int DeliveryMethodId { get; set; }
    public ICollection<OrderItem> Items { get; set; } = [];
    public decimal SubTotal { get; set; }
    public decimal GetTotal() => SubTotal + (DeliveryMethod?.Cost ?? 0);
}