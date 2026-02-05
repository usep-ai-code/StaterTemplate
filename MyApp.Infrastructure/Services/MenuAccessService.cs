using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;
using MyApp.Infrastructure.Data;
namespace MyApp.Infrastructure.Services;

public class MenuAccessService : IMenuAccessService
{
    private readonly AppDbContext _dbContext;
    private readonly UserManager<IdentityUser> _userManager;

    public MenuAccessService(AppDbContext dbContext, UserManager<IdentityUser> userManager)
    {
        _dbContext = dbContext;
        _userManager = userManager;
    }

    public async Task<IReadOnlyList<MenuDto>> GetMenusForUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Array.Empty<MenuDto>();
        }

        var roleNames = await _userManager.GetRolesAsync(user);
        var roleIds = await _dbContext.Roles
            .Where(role => roleNames.Contains(role.Name!))
            .Select(role => role.Id)
            .ToListAsync(cancellationToken);

        var menuIds = await _dbContext.RoleMenus
            .Where(roleMenu => roleIds.Contains(roleMenu.RoleId))
            .Select(roleMenu => roleMenu.MenuId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var menus = await _dbContext.Menus
            .AsNoTracking()
            .Where(menu => menu.IsEnabled && menuIds.Contains(menu.Id))
            .OrderBy(menu => menu.SortOrder)
            .ToListAsync(cancellationToken);

        return menus
            .Select(menu => new MenuDto(menu.Id, menu.Name, menu.Url, menu.Permission.Value, menu.SortOrder, menu.IsEnabled))
            .ToList();
    }
}
