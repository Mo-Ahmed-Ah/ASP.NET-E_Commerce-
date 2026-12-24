using E_Commerce.Application.Contracts;
using E_Commerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Application.Extentions;

public static class ApplicationServiceRegisteration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(c => { }, typeof(ApplicationServiceRegisteration).Assembly);
        services.AddScoped<IProductService, ProductServices>();
        services.AddScoped<IBasketServices, BasketServices>();
        services.AddScoped<IAuthenticationServices, AuthenticationServices>();
        services.AddScoped<IOrderServices, OrderServices>();
        services.AddSingleton<ICacheServices, CacheServices>();
        return services;
    }
}
