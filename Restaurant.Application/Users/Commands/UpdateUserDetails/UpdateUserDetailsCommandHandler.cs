using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Users.Commands.UpdateUserDetails;

public class UpdateUserDetailsCommandHandler(ILogger<UpdateUserDetailsCommandHandler> logger,IUserContext userContext,IUserStore<User>  userStore) : IRequestHandler<UpdateUserDetailsCommand>
{
    // Handler implementation goes here
   async Task IRequestHandler<UpdateUserDetailsCommand>.Handle(UpdateUserDetailsCommand request, CancellationToken cancellationToken)
    {
        var user = userContext.GetCurrentUser();
        logger.LogInformation("Updating details for user {UserId}", user.Id);
        var existingUser = await userStore.FindByIdAsync(user.Id, cancellationToken);
        if (existingUser == null)
        {
            logger.LogWarning("User {UserId} not found", user.Id);
            throw new InvalidOperationException("User not found");
        }
        existingUser.DateOfBirth = request.DateOfBirth;
        existingUser.Nationality = request.Nationality;
        var result = await userStore.UpdateAsync(existingUser, cancellationToken);
        if (!result.Succeeded)
        {
            logger.LogError("Failed to update user {UserId}: {Errors}", user.Id, string.Join(", ", result.Errors.Select(e => e.Description)));
            throw new InvalidOperationException("Failed to update user details");
        }
        logger.LogInformation("Successfully updated details for user {UserId}", user.Id);



    }
}