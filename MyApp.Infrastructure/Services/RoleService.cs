using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;
namespace MyApp.Infrastructure.Services;

public class RoleService : IRoleService
{
    private readonly RoleManager<IdentityRole> _roleManager;

    public RoleService(RoleManager<IdentityRole> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task<IReadOnlyList<RoleDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _roleManager.Roles
            .AsNoTracking()
            .Select(role => new RoleDto(role.Id, role.Name ?? string.Empty))
            .ToListAsync(cancellationToken);
    }

    public async Task<RoleDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var role = await _roleManager.Roles.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        return role is null ? null : new RoleDto(role.Id, role.Name ?? string.Empty);
    }

    public async Task<string> CreateAsync(string name, CancellationToken cancellationToken = default)
    {
        var role = new IdentityRole { Name = name };
        var result = await _roleManager.CreateAsync(role);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
        }

        return role.Id;
    }

    public async Task UpdateAsync(string id, string name, CancellationToken cancellationToken = default)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role is null)
        {
            return;
        }

        role.Name = name;
        await _roleManager.UpdateAsync(role);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role is null)
        {
            return;
        }

        await _roleManager.DeleteAsync(role);
    }
}
