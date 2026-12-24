using E_Commerce.Domain.Entities.Common;
using E_Commerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace E_Commerce.Infrastructure.Extentions;

internal static class SeedDataMethids
{
    internal static async Task SeedDataIfEmpty<T, TKey>(string rootPath, string fileName, ECommerceDbContext dbContext, ILogger logger) where T : BaseEntity<TKey>, new()
    {
        if (await dbContext.Set<T>().AnyAsync())
        {
            logger.LogInformation($"{nameof(T)} Data already exists.");
            return;
        }

        var filePath = Path.Combine(rootPath, fileName);
        if (!File.Exists(filePath))
        {
            logger.LogWarning($"File {fileName} not found in {rootPath}. Skipping seeding for {nameof(T)}.");
            return;
        }

        using var streamReader = File.OpenRead(filePath);
        if (streamReader.Length == 0)
        {
            logger.LogWarning($"File {fileName} is empty. Skipping seeding for {nameof(T)}.");
            return;
        }

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        var items = await JsonSerializer.DeserializeAsync<List<T>>(streamReader, options);
        if (items == null || !items.Any())
        {
            logger.LogWarning($"No valid data found in {fileName}. Skipping seeding for {nameof(T)}.");
            return;
        }

        await dbContext.Set<T>().AddRangeAsync(items);
        if (await dbContext.SaveChangesAsync() > 0)
            logger.LogInformation($"{items.Count} {nameof(T)} records seeded successfully.");

        else
            logger.LogWarning($"Failed to seed {nameof(T)} records from {fileName}.");
        return;
    }
}
