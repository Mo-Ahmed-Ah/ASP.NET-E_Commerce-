namespace E_Commerce.Domain.Entities.Baskets;

public class CustomerBasket
{
    public string Id { get; set; } = default!;
    public ICollection<BasketItem> BasketItems { get; set; } = [];
}
