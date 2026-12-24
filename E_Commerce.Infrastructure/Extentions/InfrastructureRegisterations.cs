using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data.Contexts;
using E_Commerce.Infrastructure.DataSeeding;
using E_Commerce.Infrastructure.Repositories;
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
        service.AddSingleton<IConnectionMultiplexer>(config =>
        {
            return ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection")!);
        });

        service.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");
        service.AddScoped<IUnitOfWork, UnitOfWork>();
        service.AddScoped<IBasketRepository, BasketRepository>();
        service.AddSingleton<ICacheRepository, CacheRepository>();
        //service.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


        return service;
    }
}
