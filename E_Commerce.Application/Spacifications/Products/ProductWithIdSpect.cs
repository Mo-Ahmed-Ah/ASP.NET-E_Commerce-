using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Spacifications.Products;

public class ProductWithIdSpect : BaseSpacifications<Product, int>
{
    public ProductWithIdSpect(HashSet<int> productIds) : base(p => productIds.Contains(p.Id))
    {

    }
}
