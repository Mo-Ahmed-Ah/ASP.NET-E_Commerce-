namespace E_Commerce.Domain.Entities.Baskets;

internal class CustomerBasket
{
    public string Id { get; set; } = default!;
    public ICollection<BasketItem> BasketItems { get; set; } = [];
}
