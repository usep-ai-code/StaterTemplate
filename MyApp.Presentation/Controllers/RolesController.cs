using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Interfaces;
using MyApp.Presentation.Models;

namespace MyApp.Presentation.Controllers;

[Authorize(Policy = "menu.roles")]
public class RolesController : Controller
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    public async Task<IActionResult> Index()
    {
        var roles = await _roleService.GetAllAsync();
        return View(roles);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new RoleEditViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(RoleEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _roleService.CreateAsync(model.Name);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var role = await _roleService.GetByIdAsync(id);
        if (role is null)
        {
            return NotFound();
        }

        return View(new RoleEditViewModel { Id = role.Id, Name = role.Name });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(RoleEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _roleService.UpdateAsync(model.Id, model.Name);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        await _roleService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
