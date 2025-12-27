using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Dishes.Commands.CreateDish;
using Restaurants.Application.Dishes.Commands.DeleteAllDishes;
using Restaurants.Application.Dishes.Queries.GetAllDishes;
using Restaurants.Application.Dishes.Queries.GetDishById;

namespace Restaurants.API.Controllers;

[Route("api/restaurants/{restaurantId}/dishes")]
[ApiController]
public class DishesController(IMediator mediator) : ControllerBase
{
    [HttpPost]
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
    public async Task<IActionResult> GetAllDishes([FromRoute] int restaurantId)
    {
        var dishes = await mediator.Send(new GetAllDishesQuery(restaurantId));
        return Ok(dishes);
    }
    [HttpGet("{dishId}")]
    public async Task<IActionResult> GetDishById([FromRoute] int restaurantId, [FromRoute] int dishId)
    {
        var dish = await mediator.Send(new GetDishByIdQuery(restaurantId, dishId));
        if (dish == null)
        {
            return NotFound();
        }
        return Ok(dish);
    }
    [HttpDelete]

    public async Task<IActionResult> DeleteAllDishes([FromRoute] int restaurantId)
    {
        // Implementation for deleting a dish would go here
        await mediator.Send(new DeleteAllDishesCommand(restaurantId));
        return NoContent();
    }

}

       
       


