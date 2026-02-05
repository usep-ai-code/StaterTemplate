using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Entities;
using MyApp.Domain.Interfaces;
using MyApp.Infrastructure.Data;

namespace MyApp.Infrastructure.Repositories;

public class MenuRepository : IMenuRepository
{
    private readonly AppDbContext _dbContext;

    public MenuRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Menu>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Menus.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Menu?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Menus.FirstOrDefaultAsync(menu => menu.Id == id, cancellationToken);
    }

    public async Task AddAsync(Menu menu, CancellationToken cancellationToken = default)
    {
        _dbContext.Menus.Add(menu);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Menu menu, CancellationToken cancellationToken = default)
    {
        _dbContext.Menus.Update(menu);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Menu menu, CancellationToken cancellationToken = default)
    {
        _dbContext.Menus.Remove(menu);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
