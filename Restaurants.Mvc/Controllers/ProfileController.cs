using Microsoft.AspNetCore.Mvc;

namespace Restaurants.Mvc.Controllers;

public class ProfileController : Controller
{
    [HttpGet]
    public IActionResult Index() => RedirectToAction("Index", "Home");
}
