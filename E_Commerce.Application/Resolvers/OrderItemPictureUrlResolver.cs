using AutoMapper;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Domain.Entities.Orders;
using Microsoft.Extensions.Options;

namespace E_Commerce.Application.Resolvers;

public class OrderItemPictureUrlResolver : IValueResolver<OrderItem, OrderItemDto, string>
{
    private readonly UrlSetting _urlSettings;

    public OrderItemPictureUrlResolver(IOptions<UrlSetting> options)
    {
        _urlSettings = options.Value;
    }

    public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
    {
        var baseUrl = _urlSettings.BaseUrl.TrimEnd('/');
        var pictureUrl = source.Product.PictureUrl.TrimStart('/');
        return $"{baseUrl}/Files/{pictureUrl}";
    }
}
