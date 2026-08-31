using Microsoft.Extensions.Logging;
using Restaurants.Application.Users;
using Restaurants.Domain;
using Restaurants.Domain.Constans;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Interfaces;

namespace Restaurants.Infrastructure.Authorization.Services;

public class RestaurantAuthorizationService(ILogger<RestaurantAuthorizationService> logger, IUserContext userContext) : IRestaurantAuthorizationService
{
    public bool Authorize(Restaurant restaurant, ResourceOperations resourceOperation)
    {
        var currentUser = userContext.GetCurrentUser();
        logger.LogInformation("Authorizing user {UserId} for operation {Operation} on restaurant {RestaurantId}", currentUser?.Id, resourceOperation, restaurant.Id);
        if (currentUser == null)
        {
            logger.LogWarning("Authorization failed: No current user.");
            return false;
        }

        if (resourceOperation == ResourceOperations.Create || resourceOperation == ResourceOperations.Read)
        {
            logger.LogInformation("Authorization granted for operation {Operation} on restaurant {RestaurantId}", resourceOperation, restaurant.Id);
            return true;
        }

        // Single dashboard account: Owner may manage every restaurant.
        if (currentUser.IsInRole(UserRoles.Owner)
            && (resourceOperation == ResourceOperations.Update || resourceOperation == ResourceOperations.Delete))
        {
            logger.LogInformation("Authorization granted for Owner user {UserId} to {Operation} restaurant {RestaurantId}", currentUser.Id, resourceOperation, restaurant.Id);
            return true;
        }

        logger.LogWarning(
            "Authorization denied for user {UserId} for operation {Operation} on restaurant {RestaurantId}",
            currentUser.Id,
            resourceOperation,
            restaurant.Id);
        return false;
    }
}
