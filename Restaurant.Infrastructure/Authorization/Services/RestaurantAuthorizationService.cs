using Microsoft.Extensions.Logging;
using Restaurants.Application.Users;
using Restaurants.Domain;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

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
        if (resourceOperation == ResourceOperations.Delete && currentUser.IsInRole("Admin"))
        {
            logger.LogInformation("Authorization granted for Admin user {UserId} to delete restaurant {RestaurantId}", currentUser.Id, restaurant.Id);
            return true;

        }
        if ((resourceOperation == ResourceOperations.Update || resourceOperation == ResourceOperations.Delete) && restaurant.OwnerId == currentUser.Id)
        {
            logger.LogInformation("Authorization granted for owner user {UserId} to {Operation} restaurant {RestaurantId}", currentUser.Id, resourceOperation, restaurant.Id);
            return true;
        }
        logger.LogWarning("Authorization denied for user {UserId} for operation {Operation} on restaurant {RestaurantId}", currentUser.Id, resourceOperation, restaurant.Id);
        return false;


    }
}
