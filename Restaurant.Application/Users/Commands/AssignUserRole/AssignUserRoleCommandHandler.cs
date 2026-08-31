using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Constans;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Users.Commands.AssignUserRole;

public class AssignUserRoleCommandHandler(
    ILogger<AssignUserRoleCommandHandler> logger,
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager,
    IUserContext userContext) : IRequestHandler<AssignUserRoleCommand>
{
    public async Task Handle(AssignUserRoleCommand request, CancellationToken cancellationToken)
    {
        var currentUser = userContext.GetCurrentUser();
        if (!currentUser.IsInRole(UserRoles.Owner))
        {
            logger.LogWarning("User {UserId} is not authorized to assign roles.", currentUser.Id);
            throw new UnauthorizedAccessException("Only Owner can assign roles.");
        }

        var user = await userManager.FindByEmailAsync(request.UserEmail);
        if (user == null)
        {
            logger.LogWarning("User not found: {UserEmail}", request.UserEmail);
            throw new KeyNotFoundException($"No account found for {request.UserEmail}.");
        }

        if (!await roleManager.RoleExistsAsync(request.RoleName))
        {
            logger.LogWarning("Role not found: {RoleName}", request.RoleName);
            throw new KeyNotFoundException($"Role '{request.RoleName}' does not exist.");
        }

        if (await userManager.IsInRoleAsync(user, request.RoleName))
        {
            logger.LogInformation("User {UserEmail} already has role {RoleName}", request.UserEmail, request.RoleName);
            return;
        }

        var result = await userManager.AddToRoleAsync(user, request.RoleName);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            logger.LogError("Failed to assign role {RoleName} to {UserEmail}: {Errors}", request.RoleName, request.UserEmail, errors);
            throw new InvalidOperationException($"Could not assign role: {errors}");
        }

        logger.LogInformation("Successfully assigned role: {RoleName} to user: {UserEmail}", request.RoleName, request.UserEmail);
    }
}
