using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Users.Commands.AssignUserRole;

public class AssignUserRoleCommandHandler(ILogger<AssignUserRoleCommandHandler> logger,UserManager<User> userManager,RoleManager<IdentityRole> roleManager) : IRequestHandler<UnAssignUserRoleCommand>
{
    public async Task  Handle(UnAssignUserRoleCommand request, CancellationToken cancellationToken)
    {
       var user =  await userManager.FindByEmailAsync(request.UserEmail);
       if (user == null)
       {
           logger.LogWarning("User not found: {UserEmail}", request.UserEmail);
           return;
       }

       var roleExists = await roleManager.RoleExistsAsync(request.RoleName);
       if (!roleExists)
       {
           logger.LogWarning("Role not found: {RoleName}", request.RoleName);
           return;
       }

       var result = await userManager.AddToRoleAsync(user, request.RoleName);
       if (!result.Succeeded)
       {
           logger.LogError("Failed to assign role: {RoleName} to user: {UserEmail}", request.RoleName, request.UserEmail);
           return;
       }

       logger.LogInformation("Successfully assigned role: {RoleName} to user: {UserEmail}", request.RoleName, request.UserEmail);
    }
}


