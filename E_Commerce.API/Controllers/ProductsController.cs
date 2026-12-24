using E_Commerce.API.Attributes;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.ProductBrands;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.DTOs.ProductTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers.v1;

//[ApiVersion("1.0")]
public class ProductsController : ApiBaseController
{
    private readonly IProductService _productService;
    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }
    [Authorize]
    [HttpGet]
    [RedisCache(60)]
    public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery] ProductQueryParams queryParams)
    {
        var result = await _productService.GetAllProductsAsync(queryParams);
        return ToActionResult(result);
    }
    [Authorize]
    [HttpGet("{Id}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetProductById(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        return ToActionResult(product);
    }
    [Authorize]
    [HttpGet("Types")]
    public async Task<ActionResult<IReadOnlyList<ProductTypeDto>>> GetAllProductTypes()
    {
        var productTypes = await _productService.GetAllTypesAsync();
        return ToActionResult(productTypes);
    }
    [Authorize]
    [HttpGet("Brands")]
    public async Task<ActionResult<IReadOnlyList<ProductBrandDto>>> GetAllProductBrands()
    {
        var productBrands = await _productService.GetAllBrandsAsync();
        return ToActionResult(productBrands);
    }

}
