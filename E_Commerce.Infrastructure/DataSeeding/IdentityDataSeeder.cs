using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Identity.Data;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.DataSeeding;

public class IdentityDataSeeder : IDataSeeder
{
    private readonly StoreIdentityDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public IdentityDataSeeder(StoreIdentityDbContext dbContext, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _roleManager = roleManager;
    }
    public async Task SeedDataAsync()
    {
        var PendingMigration = await _dbContext.Database.GetPendingMigrationsAsync();
        if (PendingMigration.Any())
            await _dbContext.Database.MigrateAsync();

        if (!await _roleManager.Roles.AnyAsync())
        {
            await _roleManager.CreateAsync(new IdentityRole("Admin"));
            await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
        }

        if (!await _userManager.Users.AnyAsync())
        {
            var superAdmin = new ApplicationUser()
            {
                DisplayName = "Ahmed Mohamed",
                Email = "ahmed@gmail.com",
                UserName = "AhmedMohamed",
                PhoneNumber = "01033833292"
            };

            var creationResult = await _userManager.CreateAsync(superAdmin, "Islam$21");
            if (creationResult.Succeeded)
                await _userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
        }
    }
}
