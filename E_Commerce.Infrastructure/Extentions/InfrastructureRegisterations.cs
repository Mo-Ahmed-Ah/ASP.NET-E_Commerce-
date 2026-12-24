using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data.Contexts;
using E_Commerce.Infrastructure.DataSeeding;
using E_Commerce.Infrastructure.Identity.Data;
using E_Commerce.Infrastructure.Identity.Entities;
using E_Commerce.Infrastructure.Identity.Services;
using E_Commerce.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;

namespace E_Commerce.Infrastructure.Extentions;

public static class InfrastructureRegisterations
{
    public static IServiceCollection InfrastructureDI(this IServiceCollection service, IConfiguration configuration)
    {

        var jwtSettings = configuration.GetSection("Jwt").Get<JwtSettings>()
                       ?? throw new InvalidOperationException("Jwt Settings Is Missing");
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
        service.AddSingleton<ITokenServices, TokenServices>();
        service.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<StoreIdentityDbContext>();
        service.AddAuthentication(opt =>
        {
            opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(opt =>
        {
            opt.SaveToken = true;
            opt.TokenValidationParameters = new()
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issure,
                ValidateAudience = true,
                ValidAudience = jwtSettings.Audionce,
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                ClockSkew = TimeSpan.Zero
            };
        });
        //service.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


        return service;
    }
}
