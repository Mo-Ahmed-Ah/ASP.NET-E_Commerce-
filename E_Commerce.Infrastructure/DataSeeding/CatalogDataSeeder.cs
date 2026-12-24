using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Infrastructure.Data.Contexts;
using E_Commerce.Infrastructure.Extentions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.DataSeeding;

internal class CatalogDataSeeder(ECommerceDbContext context, ILogger<CatalogDataSeeder> logger) : IDataSeeder
{
    public async Task SeedDataAsync()
    {
        try
        {
            var pindingMigrations = await context.Database.GetPendingMigrationsAsync();
            if (pindingMigrations.Any())
            {
                logger.LogInformation("We Find Pending Migrations");
                try
                {
                    await context.Database.MigrateAsync();
                    logger.LogInformation("Migrations Applied Successfully");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred while applying migrations.");
                }
            }
            var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");
            await SeedDataMethids.SeedDataIfEmpty<ProductBrand, int>(seedRoot, "brands.json", context, logger);
            await SeedDataMethids.SeedDataIfEmpty<ProductType, int>(seedRoot, "types.json", context, logger);
            await SeedDataMethids.SeedDataIfEmpty<Product, int>(seedRoot, "products.json", context, logger);
            await SeedDataMethids.SeedDataIfEmpty<DeliveryMethod, int>(seedRoot, "delivery.json", context, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding data.");
        }

    }
}

