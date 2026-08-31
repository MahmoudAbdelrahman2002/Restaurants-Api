using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Dishes.Commands.CreateDish;
using Restaurants.Application.Dishes.Commands.DeleteAllDishes;
using Restaurants.Application.Dishes.Commands.DeleteDish;
using Restaurants.Application.Dishes.Commands.UploadDishPhoto;
using Restaurants.Application.Dishes.Queries.GetAllDishes;
using Restaurants.Application.Dishes.Queries.GetDishById;
using Restaurants.Domain.Constans;

namespace Restaurants.API.Controllers;

[Route("api/restaurants/{restaurantId}/dishes")]
[ApiController]
public class DishesController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = UserRoles.Owner)]
    public async Task<IActionResult> CreateDish([FromRoute] int restaurantId, [FromBody] CreateDishCommand command)
    {
        if (restaurantId != command.RestaurantId)
        {
            return BadRequest("Restaurant ID in the route does not match the ID in the request body.");
        }
        var dishId = await mediator.Send(command);
        return CreatedAtAction(nameof(GetDishById), new { restaurantId = restaurantId, dishId = dishId }, null);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllDishes([FromRoute] int restaurantId)
    {
        var dishes = await mediator.Send(new GetAllDishesQuery(restaurantId));
        return Ok(dishes);
    }

    [HttpGet("{dishId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetDishById([FromRoute] int restaurantId, [FromRoute] int dishId)
    {
        var dish = await mediator.Send(new GetDishByIdQuery(restaurantId, dishId));
        if (dish == null)
        {
            return NotFound();
        }
        return Ok(dish);
    }

    [HttpPost("{dishId}/photo")]
    [Authorize(Roles = UserRoles.Owner)]
    public async Task<IActionResult> UploadPhoto([FromRoute] int restaurantId, [FromRoute] int dishId, IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("Choose an image file.");
        }

        using var stream = file.OpenReadStream();
        await mediator.Send(new UploadDishPhotoCommand
        {
            RestaurantId = restaurantId,
            DishId = dishId,
            FileName = file.FileName,
            File = stream
        });
        return NoContent();
    }

    [HttpDelete("{dishId}")]
    [Authorize(Roles = UserRoles.Owner)]
    public async Task<IActionResult> DeleteDish([FromRoute] int restaurantId, [FromRoute] int dishId)
    {
        await mediator.Send(new DeleteDishCommand(restaurantId, dishId));
        return NoContent();
    }

    [HttpDelete]
    [Authorize(Roles = UserRoles.Owner)]
    public async Task<IActionResult> DeleteAllDishes([FromRoute] int restaurantId)
    {
        await mediator.Send(new DeleteAllDishesCommand(restaurantId));
        return NoContent();
    }
}
