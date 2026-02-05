using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Domain.Interfaces;
using MyApp.Domain.ValueObjects;

namespace MyApp.Application.Services;

public class MenuService : IMenuService
{
    private readonly IMenuRepository _menuRepository;

    public MenuService(IMenuRepository menuRepository)
    {
        _menuRepository = menuRepository;
    }

    public async Task<IReadOnlyList<MenuDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var menus = await _menuRepository.GetAllAsync(cancellationToken);
        return menus
            .OrderBy(menu => menu.SortOrder)
            .Select(ToDto)
            .ToList();
    }

    public async Task<MenuDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var menu = await _menuRepository.GetByIdAsync(id, cancellationToken);
        return menu is null ? null : ToDto(menu);
    }

    public async Task<Guid> CreateAsync(MenuDto menu, CancellationToken cancellationToken = default)
    {
        var entity = new Menu
        {
            Id = menu.Id == Guid.Empty ? Guid.NewGuid() : menu.Id,
            Name = menu.Name,
            Url = menu.Url,
            Permission = new MenuPermission(menu.Permission),
            SortOrder = menu.SortOrder,
            IsEnabled = menu.IsEnabled
        };

        await _menuRepository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }

    public async Task UpdateAsync(MenuDto menu, CancellationToken cancellationToken = default)
    {
        var entity = await _menuRepository.GetByIdAsync(menu.Id, cancellationToken);
        if (entity is null)
        {
            return;
        }

        entity.Name = menu.Name;
        entity.Url = menu.Url;
        entity.Permission = new MenuPermission(menu.Permission);
        entity.SortOrder = menu.SortOrder;
        entity.IsEnabled = menu.IsEnabled;

        await _menuRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _menuRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return;
        }

        await _menuRepository.DeleteAsync(entity, cancellationToken);
    }

    private static MenuDto ToDto(Menu menu)
    {
        return new MenuDto(menu.Id, menu.Name, menu.Url, menu.Permission.Value, menu.SortOrder, menu.IsEnabled);
    }
}
