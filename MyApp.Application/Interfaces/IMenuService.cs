using MyApp.Application.DTOs;

namespace MyApp.Application.Interfaces;

public interface IMenuService
{
    Task<IReadOnlyList<MenuDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<MenuDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(MenuDto menu, CancellationToken cancellationToken = default);
    Task UpdateAsync(MenuDto menu, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
