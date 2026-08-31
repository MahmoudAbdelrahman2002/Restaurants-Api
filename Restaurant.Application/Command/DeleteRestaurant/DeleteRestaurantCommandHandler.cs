using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain;
using Restaurants.Domain.Interfaces;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Command.DeleteRestaurant;

public class DeleteRestaurantCommandHandler(
    ILogger<DeleteRestaurantCommandHandler> logger,
    IRestaurantsRepository restaurantsRepository,
    IRestaurantAuthorizationService restaurantAuthorizationService) : IRequestHandler<DeleteRestaurantCommand, bool>
{
    public async Task<bool> Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting restaurant with Id: {RestaurantId}", request.Id);
        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(request.Id);
        if (restaurant == null)
        {
            logger.LogWarning("Restaurant with Id {RestaurantId} not found.", request.Id);
            return false;
        }

        if (!restaurantAuthorizationService.Authorize(restaurant, ResourceOperations.Delete))
        {
            logger.LogWarning("User is not authorized to delete restaurant {RestaurantId}.", request.Id);
            throw new UnauthorizedAccessException("User is not authorized to delete this restaurant.");
        }

        return await restaurantsRepository.DeleteRestaurantAsync(request.Id);
    }
}
