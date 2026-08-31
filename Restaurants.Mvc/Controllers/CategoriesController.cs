using Microsoft.AspNetCore.Mvc;
using Restaurants.Mvc.Models;
using Restaurants.Mvc.Services;

namespace Restaurants.Mvc.Controllers;

public class CategoriesController(
    ICategoriesApiService categoriesApi,
    ISessionAuthService sessionAuth) : Controller
{
    private bool EnsureOwner()
    {
        if (!sessionAuth.IsLoggedIn)
        {
            return false;
        }

        return sessionAuth.HasRole(AppRoles.Owner);
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!EnsureOwner())
        {
            TempData["Error"] = "Only Owner can manage categories.";
            return RedirectToAction("Index", "Home");
        }

        var result = await categoriesApi.ListAsync();
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(new List<CategoryDto>());
        }

        return View(result.Data ?? []);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!EnsureOwner())
        {
            TempData["Error"] = "Only Owner can manage categories.";
            return RedirectToAction("Index", "Home");
        }

        return View(new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!EnsureOwner())
        {
            TempData["Error"] = "Not allowed.";
            return RedirectToAction("Index", "Home");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await categoriesApi.CreateAsync(model.Name);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Create failed.");
            return View(model);
        }

        TempData["Ok"] = "Category created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!EnsureOwner())
        {
            TempData["Error"] = "Only Owner can manage categories.";
            return RedirectToAction("Index", "Home");
        }

        var result = await categoriesApi.GetByIdAsync(id);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.ErrorMessage ?? "Not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(new CategoryFormViewModel { Id = result.Data.Id, Name = result.Data.Name });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (!EnsureOwner())
        {
            TempData["Error"] = "Not allowed.";
            return RedirectToAction("Index", "Home");
        }

        model.Id = id;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await categoriesApi.UpdateAsync(id, model.Name);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Update failed.");
            return View(model);
        }

        TempData["Ok"] = "Category updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!EnsureOwner())
        {
            TempData["Error"] = "Not allowed.";
            return RedirectToAction("Index", "Home");
        }

        var result = await categoriesApi.DeleteAsync(id);
        TempData[result.Success ? "Ok" : "Error"] = result.Success
            ? "Category deleted."
            : result.ErrorMessage;
        return RedirectToAction(nameof(Index));
    }
}
