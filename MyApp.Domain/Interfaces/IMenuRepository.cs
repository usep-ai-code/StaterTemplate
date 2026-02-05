using MyApp.Domain.Entities;

namespace MyApp.Domain.Interfaces;

public interface IMenuRepository
{
    Task<IReadOnlyList<Menu>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Menu?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Menu menu, CancellationToken cancellationToken = default);
    Task UpdateAsync(Menu menu, CancellationToken cancellationToken = default);
    Task DeleteAsync(Menu menu, CancellationToken cancellationToken = default);
}
