using Microsoft.AspNetCore.Mvc;
using Restaurants.Mvc.Models;
using Restaurants.Mvc.Services;

namespace Restaurants.Mvc.Controllers;

public class HomeController(IRestaurantsApiService restaurantsApi) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? searchPhrase)
    {
        var result = await restaurantsApi.ListAsync(searchPhrase);
        var model = new RestaurantListViewModel
        {
            SearchPhrase = searchPhrase,
            Restaurants = result.Data ?? [],
            Error = result.Success ? null : result.ErrorMessage
        };
        return View(model);
    }

    [HttpGet]
    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel());
    }
}
