using MyApp.Application.DTOs;

namespace MyApp.Application.Interfaces;

public interface IRoleService
{
    Task<IReadOnlyList<RoleDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<RoleDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<string> CreateAsync(string name, CancellationToken cancellationToken = default);
    Task UpdateAsync(string id, string name, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}
