using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Entities;
using MyApp.Domain.ValueObjects;
using MyApp.Infrastructure.Data;

namespace MyApp.Infrastructure.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await dbContext.Database.EnsureCreatedAsync();

        var adminRoleName = "Administrator";
        if (!await roleManager.RoleExistsAsync(adminRoleName))
        {
            await roleManager.CreateAsync(new IdentityRole(adminRoleName));
        }

        var adminUser = await userManager.Users.FirstOrDefaultAsync(user => user.UserName == "admin");
        if (adminUser is null)
        {
            adminUser = new IdentityUser
            {
                UserName = "admin",
                Email = "admin@local",
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(adminUser, "Admin123!");
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join("; ", createResult.Errors.Select(error => error.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(adminUser, adminRoleName))
        {
            await userManager.AddToRoleAsync(adminUser, adminRoleName);
        }

        var menus = new List<Menu>
        {
            new() { Id = Guid.NewGuid(), Name = "Dashboard", Url = "/Home/Index", Permission = new MenuPermission("menu.dashboard"), SortOrder = 1, IsEnabled = true },
            new() { Id = Guid.NewGuid(), Name = "Users", Url = "/Users", Permission = new MenuPermission("menu.users"), SortOrder = 2, IsEnabled = true },
            new() { Id = Guid.NewGuid(), Name = "Roles", Url = "/Roles", Permission = new MenuPermission("menu.roles"), SortOrder = 3, IsEnabled = true },
            new() { Id = Guid.NewGuid(), Name = "Menus", Url = "/Menus", Permission = new MenuPermission("menu.menus"), SortOrder = 4, IsEnabled = true },
            new() { Id = Guid.NewGuid(), Name = "Role Menus", Url = "/RoleMenus", Permission = new MenuPermission("menu.rolemenus"), SortOrder = 5, IsEnabled = true }
        };

        foreach (var menu in menus)
        {
            if (!await dbContext.Menus.AnyAsync(existing => existing.Permission.Value == menu.Permission.Value))
            {
                dbContext.Menus.Add(menu);
            }
        }

        await dbContext.SaveChangesAsync();

        var adminRole = await roleManager.FindByNameAsync(adminRoleName);
        if (adminRole is null)
        {
            return;
        }

        var adminMenuIds = await dbContext.Menus.Select(menu => menu.Id).ToListAsync();
        var existingMappings = await dbContext.RoleMenus
            .Where(mapping => mapping.RoleId == adminRole.Id)
            .Select(mapping => mapping.MenuId)
            .ToListAsync();

        var newMappings = adminMenuIds
            .Where(menuId => !existingMappings.Contains(menuId))
            .Select(menuId => new RoleMenu { Id = Guid.NewGuid(), RoleId = adminRole.Id, MenuId = menuId })
            .ToList();

        if (newMappings.Count > 0)
        {
            dbContext.RoleMenus.AddRange(newMappings);
            await dbContext.SaveChangesAsync();
        }
    }
}
