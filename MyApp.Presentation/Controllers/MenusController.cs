using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;
using MyApp.Presentation.Models;

namespace MyApp.Presentation.Controllers;

[Authorize(Policy = "menu.menus")]
public class MenusController : Controller
{
    private readonly IMenuService _menuService;

    public MenusController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    public async Task<IActionResult> Index()
    {
        var menus = await _menuService.GetAllAsync();
        return View(menus);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new MenuEditViewModel { IsEnabled = true, SortOrder = 0 });
    }

    [HttpPost]
    public async Task<IActionResult> Create(MenuEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var menu = new MenuDto(Guid.Empty, model.Name, model.Url, model.Permission, model.SortOrder, model.IsEnabled);
        await _menuService.CreateAsync(menu);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var menu = await _menuService.GetByIdAsync(id);
        if (menu is null)
        {
            return NotFound();
        }

        return View(new MenuEditViewModel
        {
            Id = menu.Id,
            Name = menu.Name,
            Url = menu.Url,
            Permission = menu.Permission,
            SortOrder = menu.SortOrder,
            IsEnabled = menu.IsEnabled
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(MenuEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var menu = new MenuDto(model.Id, model.Name, model.Url, model.Permission, model.SortOrder, model.IsEnabled);
        await _menuService.UpdateAsync(menu);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _menuService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
