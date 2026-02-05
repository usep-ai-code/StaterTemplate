using MyApp.Application.DTOs;

namespace MyApp.Application.Interfaces;

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UserDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<string> CreateAsync(string userName, string email, string password, CancellationToken cancellationToken = default);
    Task UpdateAsync(string id, string userName, string email, bool emailConfirmed, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RoleDto>> GetRolesAsync(string userId, CancellationToken cancellationToken = default);
    Task SetRolesAsync(string userId, IEnumerable<string> roleNames, CancellationToken cancellationToken = default);
}
