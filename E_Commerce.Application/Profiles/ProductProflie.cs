using AutoMapper;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Resolvers;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Profiles;

internal class ProductProflie : Profile
{
    public ProductProflie()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.ProductBrand, opt => opt.MapFrom(src => src.ProductBrand.Name))
            .ForMember(dest => dest.ProductType, opt => opt.MapFrom(src => src.ProductType.Name))
            .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<PictureUrlResolver>());
    }
}
