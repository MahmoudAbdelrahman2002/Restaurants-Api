using Microsoft.AspNetCore.Mvc;

namespace Restaurants.Mvc.Controllers;

public class RolesController : Controller
{
    [HttpGet]
    public IActionResult Index() => RedirectToAction("Index", "Home");

    [HttpPost]
    public IActionResult Assign() => RedirectToAction("Index", "Home");

    [HttpPost]
    public IActionResult Unassign() => RedirectToAction("Index", "Home");
}
