using MyApp.Domain.Entities;

namespace MyApp.Domain.Interfaces;

public interface IRoleMenuRepository
{
    Task<IReadOnlyList<RoleMenu>> GetByRoleIdAsync(string roleId, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<RoleMenu> items, CancellationToken cancellationToken = default);
    Task RemoveRangeAsync(IEnumerable<RoleMenu> items, CancellationToken cancellationToken = default);
}
