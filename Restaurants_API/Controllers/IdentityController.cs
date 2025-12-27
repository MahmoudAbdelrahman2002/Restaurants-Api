using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Users.Commands.AssignUserRole;
using Restaurants.Application.Users.Commands.UpdateUserDetails;

namespace Restaurants.API.Controllers
{
    [Route("api/identity")]
    [ApiController]
    public class IdentityController(IMediator mediator) : ControllerBase
    {
        [HttpPatch("update-details")]
        public async Task<IActionResult> UpdateUserDetails([FromBody] UpdateUserDetailsCommand command)
        {
            await mediator.Send(command);
            return NoContent();
        }
        [HttpPost("assign-role")]

        public async Task<IActionResult> AssignUserRole([FromBody] UnAssignUserRoleCommand command)
        {
            await mediator.Send(command);
            return NoContent();
        }
        [HttpPost("unassign-role")]
        public async Task<IActionResult> UnAssignUserRole([FromBody] UnAssignUserRoleCommand command)
        {
            await mediator.Send(command);
            return NoContent();
        }

    }
}
