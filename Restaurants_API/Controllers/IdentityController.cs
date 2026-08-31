using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Users;
using Restaurants.Application.Users.Commands.AssignUserRole;
using Restaurants.Application.Users.Commands.EnsureDefaultUserRole;
using Restaurants.Application.Users.Commands.UnAssignUserRole;
using Restaurants.Application.Users.Commands.UpdateUserDetails;
using Restaurants.Domain.Constans;
using Restaurants.Domain.Entities;

namespace Restaurants.API.Controllers
{
    [Route("api/identity")]
    [ApiController]
    public class IdentityController(
        IMediator mediator,
        IUserContext userContext,
        UserManager<User> userManager) : ControllerBase
    {
        /// <summary>
        /// Returns the signed-in user. Roles come from the database (not the access token),
        /// so a role change by an Owner is visible as soon as the client refreshes identity.
        /// </summary>
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUser()
        {
            var current = userContext.GetCurrentUser();
            var user = await userManager.FindByIdAsync(current.Id);
            var roles = user is null
                ? current.Roles
                : await userManager.GetRolesAsync(user);

            return Ok(new
            {
                current.Id,
                Email = user?.Email ?? current.Email,
                Roles = roles,
                DateOfBirth = user?.DateOfBirth,
                Nationality = user?.Nationality
            });
        }

        [HttpPatch("update-details")]
        [Authorize]
        public async Task<IActionResult> UpdateUserDetails([FromBody] UpdateUserDetailsCommand command)
        {
            await mediator.Send(command);
            return NoContent();
        }

        [HttpPost("ensure-default-role")]
        [Authorize]
        public async Task<IActionResult> EnsureDefaultUserRole()
        {
            var assigned = await mediator.Send(new EnsureDefaultUserRoleCommand());
            return Ok(new { assigned });
        }

        [HttpPost("assign-role")]
        [Authorize(Roles = UserRoles.Owner)]
        public async Task<IActionResult> AssignUserRole([FromBody] AssignUserRoleCommand command)
        {
            await mediator.Send(command);
            return NoContent();
        }

        [HttpPost("unassign-role")]
        [Authorize(Roles = UserRoles.Owner)]
        public async Task<IActionResult> UnAssignUserRole([FromBody] UnAssignUserRoleCommand command)
        {
            await mediator.Send(command);
            return NoContent();
        }
    }
}
