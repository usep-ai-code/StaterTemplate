using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Entities;
using MyApp.Domain.Interfaces;
using MyApp.Infrastructure.Data;

namespace MyApp.Infrastructure.Repositories;

public class RoleMenuRepository : IRoleMenuRepository
{
    private readonly AppDbContext _dbContext;

    public RoleMenuRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<RoleMenu>> GetByRoleIdAsync(string roleId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.RoleMenus
            .AsNoTracking()
            .Where(roleMenu => roleMenu.RoleId == roleId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<RoleMenu> items, CancellationToken cancellationToken = default)
    {
        _dbContext.RoleMenus.AddRange(items);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveRangeAsync(IEnumerable<RoleMenu> items, CancellationToken cancellationToken = default)
    {
        _dbContext.RoleMenus.RemoveRange(items);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
