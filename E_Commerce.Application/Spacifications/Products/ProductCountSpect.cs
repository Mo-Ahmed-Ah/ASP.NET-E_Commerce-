using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Spacifications.Products;

public class ProductCountSpect : BaseSpacifications<Product, int>
{
    public ProductCountSpect(ProductQueryParams queryParams) :
        base(p => (!queryParams.BrandId.HasValue || p.ProductBrandId == queryParams.BrandId.Value)
            && (!queryParams.TypeId.HasValue || p.ProductTypeId == queryParams.TypeId.Value)
            && (string.IsNullOrEmpty(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
    {
    }
}
