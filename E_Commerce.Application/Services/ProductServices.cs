using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.ProductBrands;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.DTOs.ProductTypes;
using E_Commerce.Application.Spacifications.Products;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Application.Services;

internal class ProductServices : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProductServices> _logger;
    private readonly IMapper _mapper;
    public ProductServices(IUnitOfWork unitOfWork, ILogger<ProductServices> logger, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<ProductBrandDto>>> GetAllBrandsAsync()
    {
        var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
        var data = _mapper.Map<IReadOnlyList<ProductBrandDto>>(brands);
        if (data.Any())
            return Result<IReadOnlyList<ProductBrandDto>>.Ok(data);
        return Result<IReadOnlyList<ProductBrandDto>>.Fail(new Error("ProductBrand.NotFound", "No brands found.", Errortype.NotFound));
    }

    public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams)
    {
        var spec = new ProductWithTypeAndBrandSpec(queryParams);
        var specCount = new ProductCountSpect(queryParams);
        var Count = await _unitOfWork.GetRepository<Product, int>().CountAsync(specCount);
        var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(spec);
        var data = _mapper.Map<IReadOnlyList<ProductDto>>(products);
        if (data.Any())
        {
            var result = new PaginatedResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, Count, data);
            return Result<PaginatedResult<ProductDto>>.Ok(result);
        }
        return Result<PaginatedResult<ProductDto>>.Fail(new Error("Product.NotFound", "No products found.", Errortype.NotFound));
    }

    public async Task<Result<IReadOnlyList<ProductTypeDto>>> GetAllTypesAsync()
    {
        var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
        var data = _mapper.Map<IReadOnlyList<ProductTypeDto>>(types);
        if (data.Any())
            return Result<IReadOnlyList<ProductTypeDto>>.Ok(data);
        return Result<IReadOnlyList<ProductTypeDto>>.Fail(new Error("ProductType.NotFound", "No types found.", Errortype.NotFound));
    }

    public async Task<Result<ProductDto>> GetProductByIdAsync(int? id)
    {

        if (id is null)
            return Result<ProductDto>.Fail(new Error("Product.IdIsRequired", "Product Id is required.", Errortype.Validation));
        var spec = new ProductWithTypeAndBrandSpec(id.Value);
        var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec);
        if (product is null)
            return Result<ProductDto>.Fail(new Error("Product.NotFound", $"Not Found Product With The Given Id {id}", Errortype.NotFound));
        return Result<ProductDto>.Ok(_mapper.Map<ProductDto>(product));
    }
}
