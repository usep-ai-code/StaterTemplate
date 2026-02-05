using MyApp.Application.DTOs;

namespace MyApp.Application.Interfaces;

public interface IRoleMenuService
{
    Task<IReadOnlyList<MenuAssignmentDto>> GetMenuAssignmentsAsync(string roleId, CancellationToken cancellationToken = default);
    Task UpdateMenuAssignmentsAsync(string roleId, IEnumerable<Guid> menuIds, CancellationToken cancellationToken = default);
}
