using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.ProductBrands;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.DTOs.ProductTypes;

namespace E_Commerce.Application.Contracts;

public interface IProductService
{
    Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams);
    Task<Result<ProductDto>> GetProductByIdAsync(int? id);
    Task<Result<IReadOnlyList<ProductBrandDto>>> GetAllBrandsAsync();
    Task<Result<IReadOnlyList<ProductTypeDto>>> GetAllTypesAsync();
}
