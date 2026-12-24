using AutoMapper;
using E_Commerce.Application.DTOs.ProductBrands;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Profiles;

internal class ProductBrandProfile : Profile
{
    public ProductBrandProfile()
    {
        CreateMap<ProductBrand, ProductBrandDto>();
    }
}
