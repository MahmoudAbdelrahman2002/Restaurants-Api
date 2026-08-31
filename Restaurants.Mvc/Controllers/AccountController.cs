using Microsoft.AspNetCore.Mvc;
using Restaurants.Mvc.Models;
using Restaurants.Mvc.Services;

namespace Restaurants.Mvc.Controllers;

public class AccountController(
    IAuthApiService authApi,
    IIdentityApiService identityApi,
    ISessionAuthService sessionAuth) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (sessionAuth.HasRole(AppRoles.Owner))
        {
            return RedirectToAction("Index", "Home");
        }

        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await authApi.LoginAsync(model.Email, model.Password);
        if (!result.Success || result.Data is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Login failed.");
            return View(model);
        }

        sessionAuth.StoreTokens(result.Data.AccessToken, result.Data.RefreshToken);
        await LoadIdentityAsync(model.Email);

        if (!sessionAuth.HasRole(AppRoles.Owner))
        {
            sessionAuth.Clear();
            ModelState.AddModelError(string.Empty, "Only the Owner can access the dashboard. Browse menus as a guest — no account needed.");
            return View(model);
        }

        TempData["Ok"] = "Welcome to the Owner dashboard.";
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => RedirectToAction(nameof(Login));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        sessionAuth.Clear();
        TempData["Ok"] = "Signed out.";
        return RedirectToAction("Index", "Home");
    }

    private async Task LoadIdentityAsync(string fallbackEmail)
    {
        var me = await identityApi.GetCurrentUserAsync();
        sessionAuth.StoreIdentity(me.Data?.Id, me.Data?.Email ?? fallbackEmail, me.Data?.Roles ?? []);
    }
}
