using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Spacifications.Products;

public class ProductWithTypeAndBrandSpec : BaseSpacifications<Product, int>
{
    public ProductWithTypeAndBrandSpec(ProductQueryParams queryParams) :
        base(p => (!queryParams.BrandId.HasValue || p.ProductBrandId == queryParams.BrandId.Value)
            && (!queryParams.TypeId.HasValue || p.ProductTypeId == queryParams.TypeId.Value)
            && (string.IsNullOrEmpty(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
    {
        AddInclude(x => x.ProductBrand);
        AddInclude(x => x.ProductType);
        switch (queryParams.Sort)
        {
            case ProductSortingOptions.NameAsc:
                AddOrderBy(x => x.Name);
                break;
            case ProductSortingOptions.NameDesc:
                AddOrderByDescending(x => x.Name);
                break;
            case ProductSortingOptions.PriceAsc:
                AddOrderBy(x => x.Price);
                break;
            case ProductSortingOptions.PriceDesc:
                AddOrderByDescending(x => x.Price);
                break;
            default:
                AddOrderBy(x => x.Id);
                break;
        }
        AddPagination(queryParams.PageSize, queryParams.PageIndex);
    }

    public ProductWithTypeAndBrandSpec(int id) : base(x => x.Id == id)
    {
        AddInclude(x => x.ProductBrand);
        AddInclude(x => x.ProductType);
    }

}
