using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Interfaces;
using MyApp.Presentation.Models;

namespace MyApp.Presentation.Controllers;

[Authorize(Policy = "menu.users")]
public class UsersController : Controller
{
    private readonly IUserService _userService;
    private readonly IRoleService _roleService;

    public UsersController(IUserService userService, IRoleService roleService)
    {
        _userService = userService;
        _roleService = roleService;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userService.GetAllAsync();
        return View(users);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var roles = await _roleService.GetAllAsync();
        return View(new UserEditViewModel { AvailableRoles = roles.Select(role => role.Name).ToList() });
    }

    [HttpPost]
    public async Task<IActionResult> Create(UserEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = await _userService.CreateAsync(model.UserName, model.Email, model.Password);
        await _userService.SetRolesAsync(userId, model.AssignedRoles);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userService.GetByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var roles = await _roleService.GetAllAsync();
        var assignedRoles = await _userService.GetRolesAsync(id);

        return View(new UserEditViewModel
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            EmailConfirmed = user.EmailConfirmed,
            AvailableRoles = roles.Select(role => role.Name).ToList(),
            AssignedRoles = assignedRoles.Select(role => role.Name).ToList()
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UserEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _userService.UpdateAsync(model.Id, model.UserName, model.Email, model.EmailConfirmed);
        await _userService.SetRolesAsync(model.Id, model.AssignedRoles);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        await _userService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
