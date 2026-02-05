using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Interfaces;
using MyApp.Presentation.Models;

namespace MyApp.Presentation.Controllers;

[Authorize(Policy = "menu.rolemenus")]
public class RoleMenusController : Controller
{
    private readonly IRoleMenuService _roleMenuService;
    private readonly IRoleService _roleService;

    public RoleMenusController(IRoleMenuService roleMenuService, IRoleService roleService)
    {
        _roleMenuService = roleMenuService;
        _roleService = roleService;
    }

    public async Task<IActionResult> Index()
    {
        var roles = await _roleService.GetAllAsync();
        return View(roles);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var role = await _roleService.GetByIdAsync(id);
        if (role is null)
        {
            return NotFound();
        }

        var assignments = await _roleMenuService.GetMenuAssignmentsAsync(id);
        return View(new RoleMenuEditViewModel
        {
            RoleId = role.Id,
            RoleName = role.Name,
            Assignments = assignments.ToList()
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(RoleMenuEditViewModel model)
    {
        var selectedIds = model.Assignments
            .Where(item => item.Assigned)
            .Select(item => item.MenuId)
            .ToList();

        await _roleMenuService.UpdateMenuAssignmentsAsync(model.RoleId, selectedIds);
        return RedirectToAction(nameof(Index));
    }
}
