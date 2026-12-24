using AutoMapper;
using E_Commerce.Application.DTOs.ProductTypes;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Profiles;

internal class ProductTypeProfile : Profile
{
    public ProductTypeProfile()
    {
        CreateMap<ProductType, ProductTypeDto>();
    }
}
