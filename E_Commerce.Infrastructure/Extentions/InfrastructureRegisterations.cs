using E_Commerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Infrastructure.Extentions;

public static class InfrastructureRegisterations
{
    public static IServiceCollection InfrastructureDI(this IServiceCollection service, IConfiguration configuration)
    {
        service.AddDbContext<ECommerceDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });
        return service;
    }
}
