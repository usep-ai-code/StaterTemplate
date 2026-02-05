using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;
namespace MyApp.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserService(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _userManager.Users
            .AsNoTracking()
            .Select(user => new UserDto(user.Id, user.UserName ?? string.Empty, user.Email ?? string.Empty, user.EmailConfirmed))
            .ToListAsync(cancellationToken);
    }

    public async Task<UserDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.Users.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        return user is null
            ? null
            : new UserDto(user.Id, user.UserName ?? string.Empty, user.Email ?? string.Empty, user.EmailConfirmed);
    }

    public async Task<string> CreateAsync(string userName, string email, string password, CancellationToken cancellationToken = default)
    {
        var user = new IdentityUser { UserName = userName, Email = email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
        }

        return user.Id;
    }

    public async Task UpdateAsync(string id, string userName, string email, bool emailConfirmed, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return;
        }

        user.UserName = userName;
        user.Email = email;
        user.EmailConfirmed = emailConfirmed;
        await _userManager.UpdateAsync(user);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return;
        }

        await _userManager.DeleteAsync(user);
    }

    public async Task<IReadOnlyList<RoleDto>> GetRolesAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Array.Empty<RoleDto>();
        }

        var roles = await _userManager.GetRolesAsync(user);
        var roleDtos = roles.Select(role => new RoleDto(string.Empty, role)).ToList();
        return roleDtos;
    }

    public async Task SetRolesAsync(string userId, IEnumerable<string> roleNames, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return;
        }

        var existingRoles = await _userManager.GetRolesAsync(user);
        var rolesToRemove = existingRoles.Except(roleNames).ToList();
        var rolesToAdd = roleNames.Except(existingRoles).ToList();

        if (rolesToRemove.Count > 0)
        {
            await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
        }

        if (rolesToAdd.Count > 0)
        {
            foreach (var role in rolesToAdd)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole { Name = role });
                }
            }

            await _userManager.AddToRolesAsync(user, rolesToAdd);
        }
    }
}
