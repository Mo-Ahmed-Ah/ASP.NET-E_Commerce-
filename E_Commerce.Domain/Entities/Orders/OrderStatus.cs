namespace E_Commerce.Domain.Entities.Orders;

public enum OrderStatus : byte
{
    Panding = 0,
    PaymentReceived = 1,
    PaymentFailed = 2,
}
