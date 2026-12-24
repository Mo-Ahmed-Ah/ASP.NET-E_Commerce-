using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data.Contexts;
using E_Commerce.Infrastructure.DataSeeding;
using E_Commerce.Infrastructure.Identity.Data;
using E_Commerce.Infrastructure.Identity.Entities;
using E_Commerce.Infrastructure.Identity.Services;
using E_Commerce.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace E_Commerce.Infrastructure.Extentions;

public static class InfrastructureRegisterations
{
    public static IServiceCollection InfrastructureDI(this IServiceCollection service, IConfiguration configuration)
    {
        service.AddDbContext<ECommerceDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });
        service.AddDbContext<StoreIdentityDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("IdentityConnection"));
        });
        service.AddSingleton<IConnectionMultiplexer>(config =>
        {
            return ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection")!);
        });

        service.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");
        service.AddKeyedScoped<IDataSeeder, IdentityDataSeeder>("Identity");
        service.AddScoped<IUnitOfWork, UnitOfWork>();
        service.AddScoped<IIdentityServices, IdentityServices>();
        service.AddScoped<IBasketRepository, BasketRepository>();
        service.AddSingleton<ICacheRepository, CacheRepository>();
        service.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<StoreIdentityDbContext>();
        //service.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


        return service;
    }
}
