using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Users.Commands.UpdateUserDetails;

public class UpdateUserDetailsCommandHandler(
    ILogger<UpdateUserDetailsCommandHandler> logger,
    IUserContext userContext,
    UserManager<User> userManager) : IRequestHandler<UpdateUserDetailsCommand>
{
    public async Task Handle(UpdateUserDetailsCommand request, CancellationToken cancellationToken)
    {
        var current = userContext.GetCurrentUser();
        logger.LogInformation("Updating details for user {UserId}", current.Id);

        var user = await userManager.FindByIdAsync(current.Id);
        if (user is null)
        {
            logger.LogWarning("User {UserId} not found", current.Id);
            throw new KeyNotFoundException("User not found.");
        }

        user.DateOfBirth = request.DateOfBirth;
        user.Nationality = string.IsNullOrWhiteSpace(request.Nationality)
            ? null
            : request.Nationality.Trim();

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            logger.LogError("Failed to update user {UserId}: {Errors}", current.Id, errors);
            throw new InvalidOperationException($"Failed to update profile: {errors}");
        }

        logger.LogInformation("Successfully updated details for user {UserId}", current.Id);
    }
}
