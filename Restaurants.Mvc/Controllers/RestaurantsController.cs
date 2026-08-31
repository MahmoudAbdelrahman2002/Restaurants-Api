using Microsoft.AspNetCore.Mvc;
using Restaurants.Mvc.Models;
using Restaurants.Mvc.Services;

namespace Restaurants.Mvc.Controllers;

public class RestaurantsController(
    IRestaurantsApiService restaurantsApi,
    IDishesApiService dishesApi,
    ICategoriesApiService categoriesApi,
    ISessionAuthService sessionAuth) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var result = await restaurantsApi.GetByIdAsync(id);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.ErrorMessage ?? "Not found.";
            return RedirectToAction("Index", "Home");
        }

        var model = new RestaurantDetailsViewModel
        {
            Restaurant = result.Data,
            CanManage = sessionAuth.CanManageRestaurant(result.Data.OwnerId)
        };
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (!sessionAuth.IsLoggedIn)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!sessionAuth.HasRole(AppRoles.Owner))
        {
            TempData["Error"] = "Only Owners can create restaurants.";
            return RedirectToAction("Index", "Home");
        }

        if (!await LoadCategoriesAsync())
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new RestaurantFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RestaurantFormViewModel model, IFormFile? logo)
    {
        if (!sessionAuth.HasRole(AppRoles.Owner))
        {
            TempData["Error"] = "Only Owners can create restaurants.";
            return RedirectToAction("Index", "Home");
        }

        var logoError = ValidateImage(logo, "Logo");
        if (logoError is not null)
        {
            ModelState.AddModelError(string.Empty, logoError);
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View(model);
        }

        var result = await restaurantsApi.CreateAsync(ToPayload(model));
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Create failed.");
            await LoadCategoriesAsync();
            return View(model);
        }

        var newId = ParseCreatedId(result.Location);
        if (newId is null)
        {
            TempData["Ok"] = HasImage(logo)
                ? "Restaurant created. Open it to upload the logo."
                : "Restaurant created.";
            return RedirectToAction("Index", "Home");
        }

        if (HasImage(logo))
        {
            var upload = await SendLogoAsync(newId.Value, logo!);
            TempData[upload.Success ? "Ok" : "Error"] = upload.Success
                ? "Restaurant created with its logo."
                : $"Restaurant created, but the logo failed: {upload.ErrorMessage}";
        }
        else
        {
            TempData["Ok"] = "Restaurant created.";
        }

        return RedirectToAction(nameof(Details), new { id = newId.Value });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!sessionAuth.IsLoggedIn)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!sessionAuth.HasRole(AppRoles.Owner))
        {
            TempData["Error"] = "Not allowed.";
            return RedirectToAction("Index", "Home");
        }

        var result = await restaurantsApi.GetByIdAsync(id);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.ErrorMessage ?? "Not found.";
            return RedirectToAction("Index", "Home");
        }

        if (!sessionAuth.CanManageRestaurant(result.Data.OwnerId))
        {
            TempData["Error"] = "You can only manage restaurants you own.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!await LoadCategoriesAsync())
        {
            return RedirectToAction("Index", "Home");
        }

        var r = result.Data;
        return View(new RestaurantFormViewModel
        {
            Id = r.Id,
            Name = r.Name,
            Description = r.Description,
            CategoryId = r.CategoryId,
            HasDelivery = r.HasDelivery,
            City = r.City,
            Street = r.Street,
            PostalCode = r.PostalCode
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RestaurantFormViewModel model, IFormFile? logo)
    {
        if (!sessionAuth.HasRole(AppRoles.Owner))
        {
            TempData["Error"] = "Not allowed.";
            return RedirectToAction("Index", "Home");
        }

        model.Id = id;

        var logoError = ValidateImage(logo, "Logo");
        if (logoError is not null)
        {
            ModelState.AddModelError(string.Empty, logoError);
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View(model);
        }

        var result = await restaurantsApi.UpdateAsync(id, ToPayload(model));
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Update failed.");
            await LoadCategoriesAsync();
            return View(model);
        }

        if (HasImage(logo))
        {
            var upload = await SendLogoAsync(id, logo!);
            TempData[upload.Success ? "Ok" : "Error"] = upload.Success
                ? "Restaurant and logo updated."
                : $"Restaurant updated, but the logo failed: {upload.ErrorMessage}";
        }
        else
        {
            TempData["Ok"] = "Restaurant updated.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!sessionAuth.HasRole(AppRoles.Owner))
        {
            TempData["Error"] = "Not allowed.";
            return RedirectToAction("Index", "Home");
        }

        var result = await restaurantsApi.DeleteAsync(id);
        TempData[result.Success ? "Ok" : "Error"] = result.Success
            ? "Restaurant deleted."
            : result.ErrorMessage;
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadLogo(int id, IFormFile? file)
    {
        if (!sessionAuth.HasRole(AppRoles.Owner))
        {
            TempData["Error"] = "Not allowed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!HasImage(file))
        {
            TempData["Error"] = "Choose a file.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var logoError = ValidateImage(file, "Logo");
        if (logoError is not null)
        {
            TempData["Error"] = logoError;
            return RedirectToAction(nameof(Details), new { id });
        }

        var result = await SendLogoAsync(id, file!);
        TempData[result.Success ? "Ok" : "Error"] = result.Success
            ? "Logo uploaded."
            : result.ErrorMessage;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddDish(int id, DishFormViewModel newDish, IFormFile? photo)
    {
        if (!sessionAuth.HasRole(AppRoles.Owner))
        {
            TempData["Error"] = "Not allowed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var photoError = ValidateImage(photo, "Dish photo");
        if (photoError is not null)
        {
            TempData["Error"] = photoError;
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Check dish form values.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var result = await dishesApi.CreateAsync(id, newDish);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Details), new { id });
        }

        var dishId = ParseCreatedId(result.Location);
        if (HasImage(photo) && dishId is not null)
        {
            var upload = await SendDishPhotoAsync(id, dishId.Value, photo!);
            TempData[upload.Success ? "Ok" : "Error"] = upload.Success
                ? "Dish added with photo."
                : $"Dish added, but the photo failed: {upload.ErrorMessage}";
        }
        else if (HasImage(photo) && dishId is null)
        {
            TempData["Ok"] = "Dish added. Open the dish again to upload its photo.";
        }
        else
        {
            TempData["Ok"] = "Dish added.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadDishPhoto(int id, int dishId, IFormFile? file)
    {
        if (!sessionAuth.HasRole(AppRoles.Owner))
        {
            TempData["Error"] = "Not allowed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!HasImage(file))
        {
            TempData["Error"] = "Choose a file.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var photoError = ValidateImage(file, "Dish photo");
        if (photoError is not null)
        {
            TempData["Error"] = photoError;
            return RedirectToAction(nameof(Details), new { id });
        }

        var result = await SendDishPhotoAsync(id, dishId, file!);
        TempData[result.Success ? "Ok" : "Error"] = result.Success
            ? "Dish photo uploaded."
            : result.ErrorMessage;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDish(int id, int dishId)
    {
        if (!sessionAuth.HasRole(AppRoles.Owner))
        {
            TempData["Error"] = "Not allowed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var result = await dishesApi.DeleteAsync(id, dishId);
        TempData[result.Success ? "Ok" : "Error"] = result.Success
            ? "Dish deleted."
            : result.ErrorMessage;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAllDishes(int id)
    {
        if (!sessionAuth.HasRole(AppRoles.Owner))
        {
            TempData["Error"] = "Not allowed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var result = await dishesApi.DeleteAllAsync(id);
        TempData[result.Success ? "Ok" : "Error"] = result.Success
            ? "All dishes deleted."
            : result.ErrorMessage;
        return RedirectToAction(nameof(Details), new { id });
    }

    private const long MaxImageBytes = 5 * 1024 * 1024;

    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];

    private static bool HasImage(IFormFile? file) => file is not null && file.Length > 0;

    private static string? ValidateImage(IFormFile? file, string label)
    {
        if (!HasImage(file))
        {
            return null;
        }

        if (file!.Length > MaxImageBytes)
        {
            return $"{label} must be 5 MB or smaller.";
        }

        var extension = Path.GetExtension(file.FileName);
        return AllowedImageExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase)
            ? null
            : $"{label} must be a PNG, JPG, WEBP, or GIF image.";
    }

    private async Task<ApiResult> SendLogoAsync(int restaurantId, IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        return await restaurantsApi.UploadLogoAsync(restaurantId, stream, file.FileName);
    }

    private async Task<ApiResult> SendDishPhotoAsync(int restaurantId, int dishId, IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        return await dishesApi.UploadPhotoAsync(restaurantId, dishId, stream, file.FileName);
    }

    /// <summary>
    /// The API answers create with a Location header like /api/restaurants/13, which is the
    /// only place the new id is exposed. Needed to attach the logo right after creating.
    /// </summary>
    private static int? ParseCreatedId(string? location)
    {
        if (string.IsNullOrWhiteSpace(location))
        {
            return null;
        }

        var lastSegment = location.TrimEnd('/').Split('/').LastOrDefault();
        return int.TryParse(lastSegment, out var id) ? id : null;
    }

    private async Task<bool> LoadCategoriesAsync()
    {
        var categories = await categoriesApi.ListAsync();
        if (!categories.Success)
        {
            TempData["Error"] = categories.ErrorMessage ?? "Could not load categories.";
            return false;
        }

        ViewBag.Categories = categories.Data ?? [];
        return true;
    }

    private static RestaurantPayload ToPayload(RestaurantFormViewModel model) => new()
    {
        Id = model.Id,
        Name = model.Name,
        Description = model.Description,
        CategoryId = model.CategoryId,
        HasDelivery = model.HasDelivery,
        ContactEmail = model.ContactEmail,
        ContactNumber = model.ContactNumber,
        City = model.City,
        Street = model.Street,
        PostalCode = model.PostalCode
    };
}
