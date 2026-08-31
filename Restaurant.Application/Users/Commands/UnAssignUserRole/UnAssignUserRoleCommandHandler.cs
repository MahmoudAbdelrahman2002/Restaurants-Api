using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Constans;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Users.Commands.UnAssignUserRole;

public class UnAssignUserRoleCommandHandler(
    ILogger<UnAssignUserRoleCommandHandler> logger,
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager,
    IUserContext userContext) : IRequestHandler<UnAssignUserRoleCommand>
{
    public async Task Handle(UnAssignUserRoleCommand request, CancellationToken cancellationToken)
    {
        var currentUser = userContext.GetCurrentUser();
        if (!currentUser.IsInRole(UserRoles.Owner))
        {
            logger.LogWarning("User {UserId} is not authorized to unassign roles.", currentUser.Id);
            throw new UnauthorizedAccessException("Only Owner can assign or remove roles.");
        }

        logger.LogInformation("UnAssignUserRoleCommandHandler called for UserEmail: {UserEmail}, RoleName: {RoleName}", request.UserEmail, request.RoleName);

        if (string.Equals(currentUser.Email, request.UserEmail, StringComparison.OrdinalIgnoreCase))
        {
            logger.LogWarning("User {UserId} tried to remove their own role {RoleName}.", currentUser.Id, request.RoleName);
            throw new InvalidOperationException("You cannot remove your own role.");
        }

        var user = await userManager.FindByEmailAsync(request.UserEmail);
        if (user == null)
        {
            logger.LogWarning("User with email {UserEmail} not found.", request.UserEmail);
            throw new KeyNotFoundException($"User with email {request.UserEmail} not found.");
        }
        var roleExists = await roleManager.RoleExistsAsync(request.RoleName);
        if (!roleExists)
        {
            logger.LogWarning("Role {RoleName} does not exist.", request.RoleName);
            throw new KeyNotFoundException($"Role {request.RoleName} does not exist.");
        }
        var result = await userManager.RemoveFromRoleAsync(user, request.RoleName);
        if (result.Succeeded)
        {
            logger.LogInformation("Successfully unassigned role {RoleName} from user {UserEmail}.", request.RoleName, request.UserEmail);
        }
        else
        {
            logger.LogError("Failed to unassign role {RoleName} from user {UserEmail}. Errors: {Errors}", request.RoleName, request.UserEmail, result.Errors);
            throw new InvalidOperationException($"Failed to remove role {request.RoleName}.");
        }
    }
}
