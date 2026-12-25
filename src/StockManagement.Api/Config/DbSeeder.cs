using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Catalog.Entity;
using StockManagement.Api.Iam.Entity;
using BranchEntity = StockManagement.Api.Branch.Entity.Branch;

namespace StockManagement.Api.Config;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, ILogger logger)
    {
        // Seed Roles
        var roleDefinitions = new[]
        {
            ("Admin", "Full system access"),
            ("Manager", "Branch, catalog, inventory, purchasing, and report management"),
            ("Staff", "Daily stock movements and read access")
        };

        foreach (var (name, desc) in roleDefinitions)
        {
            if (!await db.Roles.AnyAsync(r => r.Name == name))
            {
                await db.Roles.AddAsync(new Role { Name = name, Description = desc });
            }
        }
        await db.SaveChangesAsync();

        // Seed Main Branch
        var mainBranch = await db.Branches.FirstOrDefaultAsync(b => b.Code == "HQ-01");
        if (mainBranch is null)
        {
            mainBranch = new BranchEntity
            {
                Code = "HQ-01",
                Name = "Head Office",
                Address = "Phnom Penh, Cambodia",
                IsMainBranch = true,
                IsActive = true
            };
            await db.Branches.AddAsync(mainBranch);
            await db.SaveChangesAsync();
        }

        // Seed Default Admin User
        var adminRole = await db.Roles.FirstAsync(r => r.Name == "Admin");
        if (!await db.Users.AnyAsync(u => u.Username == "admin"))
        {
            await db.Users.AddAsync(new AppUser
            {
                Username = "admin",
                Email = "admin@stockmanagement.local",
                FullName = "System Administrator",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                RoleId = adminRole.Id,
                BranchId = mainBranch.Id,
                IsActive = true
            });
            await db.SaveChangesAsync();
            logger.LogInformation("Seeded default admin user (username: admin / password: Admin@123)");
        }

        // Seed Default Units of Measure
        if (!await db.UnitsOfMeasure.AnyAsync())
        {
            await db.UnitsOfMeasure.AddRangeAsync(
                new UnitOfMeasure { Name = "Piece", Abbreviation = "pcs" },
                new UnitOfMeasure { Name = "Box", Abbreviation = "box" },
                new UnitOfMeasure { Name = "Kilogram", Abbreviation = "kg" },
                new UnitOfMeasure { Name = "Liter", Abbreviation = "L" }
            );
            await db.SaveChangesAsync();
        }

        // Seed Default Category
        if (!await db.Categories.AnyAsync())
        {
            await db.Categories.AddRangeAsync(
                new Category { Name = "General", Description = "General merchandise" },
                new Category { Name = "Beverages", Description = "Drinks and refreshments" },
                new Category { Name = "Electronics", Description = "Electronic devices and accessories" }
            );
            await db.SaveChangesAsync();
        }
    }
}
