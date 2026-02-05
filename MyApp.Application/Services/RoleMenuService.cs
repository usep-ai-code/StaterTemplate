using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Domain.Interfaces;

namespace MyApp.Application.Services;

public class RoleMenuService : IRoleMenuService
{
    private readonly IMenuRepository _menuRepository;
    private readonly IRoleMenuRepository _roleMenuRepository;

    public RoleMenuService(IMenuRepository menuRepository, IRoleMenuRepository roleMenuRepository)
    {
        _menuRepository = menuRepository;
        _roleMenuRepository = roleMenuRepository;
    }

    public async Task<IReadOnlyList<MenuAssignmentDto>> GetMenuAssignmentsAsync(string roleId, CancellationToken cancellationToken = default)
    {
        var menus = await _menuRepository.GetAllAsync(cancellationToken);
        var assignments = await _roleMenuRepository.GetByRoleIdAsync(roleId, cancellationToken);
        var assignedIds = assignments.Select(item => item.MenuId).ToHashSet();

        return menus
            .OrderBy(menu => menu.SortOrder)
            .Select(menu => new MenuAssignmentDto(menu.Id, menu.Name, menu.Permission.Value, assignedIds.Contains(menu.Id)))
            .ToList();
    }

    public async Task UpdateMenuAssignmentsAsync(string roleId, IEnumerable<Guid> menuIds, CancellationToken cancellationToken = default)
    {
        var current = await _roleMenuRepository.GetByRoleIdAsync(roleId, cancellationToken);
        var currentIds = current.Select(item => item.MenuId).ToHashSet();
        var desiredIds = menuIds.ToHashSet();

        var toRemove = current.Where(item => !desiredIds.Contains(item.MenuId)).ToList();
        var toAdd = desiredIds
            .Where(menuId => !currentIds.Contains(menuId))
            .Select(menuId => new RoleMenu { Id = Guid.NewGuid(), RoleId = roleId, MenuId = menuId })
            .ToList();

        if (toRemove.Count > 0)
        {
            await _roleMenuRepository.RemoveRangeAsync(toRemove, cancellationToken);
        }

        if (toAdd.Count > 0)
        {
            await _roleMenuRepository.AddRangeAsync(toAdd, cancellationToken);
        }
    }
}
