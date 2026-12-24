using AutoMapper;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.Resolvers;
using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Profiles;

public class OrderProfiles : Profile
{
    public OrderProfiles()
    {
        CreateMap<AddressDto, OrderAddress>().ReverseMap();
        CreateMap<Order, OrderToReturnDto>()
            .ForMember(x => x.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod.ShortName))
            .ForMember(x => x.DeliveryMethodCost, o => o.MapFrom(s => s.DeliveryMethod.Cost));
        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(x => x.ProductId, o => o.MapFrom(s => s.Product.ProductId))
            .ForMember(x => x.ProductName, o => o.MapFrom(s => s.Product.ProductName))
            .ForMember(x => x.PictureUrl, o => o.MapFrom<OrderItemPictureUrlResolver>());
        CreateMap<DeliveryMethod, DeliverMethodDto>();
    }
}
