using AutoMapper;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Entities;
using Microsoft.Extensions.Options;

namespace E_Commerce.Application.Resolvers;

public class PictureUrlResolver : IValueResolver<Product, ProductDto, string>
{
    private readonly UrlSetting _urlSettings;

    public PictureUrlResolver(IOptions<UrlSetting> options)
    {
        _urlSettings = options.Value;
    }

    public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
    {
        var baseUrl = _urlSettings.BaseUrl.TrimEnd('/');
        var pictureUrl = source.PictureUrl.TrimStart('/');
        return $"{baseUrl}/Files/{pictureUrl}";
    }
}
