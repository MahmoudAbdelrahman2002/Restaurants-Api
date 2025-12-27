using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Users.Commands.UnAssignUserRole;

public class UnAssignUserRoleCommandHandler(ILogger<UnAssignUserRoleCommandHandler> logger, UserManager<User> userManager, RoleManager<IdentityRole> roleManager) : IRequestHandler<UnAssignUserRoleCommand>
{
    public async Task  Handle(UnAssignUserRoleCommand request, CancellationToken cancellationToken)
    {
        // Implementation for unassigning a user role goes here.
        logger.LogInformation("UnAssignUserRoleCommandHandler called for UserEmail: {UserEmail}, RoleName: {RoleName}", request.UserEmail, request.RoleName);
        var user = await userManager.FindByEmailAsync(request.UserEmail);
        if (user == null)
        {
            logger.LogWarning("User with email {UserEmail} not found.", request.UserEmail);
            return;
        }
        var roleExists = await roleManager.RoleExistsAsync(request.RoleName);
        if (!roleExists)
        {
            logger.LogWarning("Role {RoleName} does not exist.", request.RoleName);
            return;
        }
        var result = await userManager.RemoveFromRoleAsync(user, request.RoleName);
        if (result.Succeeded)
        {
            logger.LogInformation("Successfully unassigned role {RoleName} from user {UserEmail}.", request.RoleName, request.UserEmail);
        }
        else
        {
            logger.LogError("Failed to unassign role {RoleName} from user {UserEmail}. Errors: {Errors}", request.RoleName, request.UserEmail, result.Errors);
        }

    }
}
