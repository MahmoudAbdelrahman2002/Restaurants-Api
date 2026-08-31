using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Command.CreateRestaurant;
using Restaurants.Application.Command.DeleteRestaurant;
using Restaurants.Application.Command.UpdateRestaurant;
using Restaurants.Application.Command.UploadRestaurantLogo;
using Restaurants.Application.Queries.GetAllRestaurants;
using Restaurants.Application.Queries.GetRestaurantById;
using Restaurants.Domain.Constans;

namespace Restaurants.API.Controllers;

[Route("api/restaurants")]
[ApiController]
[Authorize]
public class RestaurantsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] GetAllRestaurantsQuery query)
    {
        var restaurants = await mediator.Send(query);
        return Ok(restaurants);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetRestaurant(int id)
    {
        var restaurant = await mediator.Send(new GetRestaurantByIdQuery { Id = id });
        if (restaurant == null)
        {
            return NotFound();
        }
        return Ok(restaurant);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Owner)]
    public async Task<IActionResult> CreateRestaurant([FromBody] CreateRestaurantCommand request)
    {
        var createdRestaurantId = await mediator.Send(request);
        return CreatedAtAction(nameof(GetRestaurant), new { id = createdRestaurantId }, null);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Owner)]
    public async Task<IActionResult> DeleteRestaurant(int id)
    {
        var result = await mediator.Send(new DeleteRestaurantCommand(id));
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Owner)]
    public async Task<IActionResult> UpdateRestaurant(int id, [FromBody] UpdateRestaurantCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        var result = await mediator.Send(command);
        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id}/logo")]
    [Authorize(Roles = UserRoles.Owner)]
    public async Task<IActionResult> UploadLogo([FromRoute] int id, IFormFile file)
    {
        using var stream = file.OpenReadStream();
        var command = new UploadRestaurantLogoCommand()
        {
            RestaurantId = id,
            FileName = file.FileName,
            File = stream
        };
        await mediator.Send(command);
        return NoContent();
    }
}
