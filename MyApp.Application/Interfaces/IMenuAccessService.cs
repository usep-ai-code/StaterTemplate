using MyApp.Application.DTOs;

namespace MyApp.Application.Interfaces;

public interface IMenuAccessService
{
    Task<IReadOnlyList<MenuDto>> GetMenusForUserAsync(string userId, CancellationToken cancellationToken = default);
}
