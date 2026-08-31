using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain;
using Restaurants.Domain.Interfaces;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Dishes.Commands.DeleteDish;

public class DeleteDishCommandHandler(
    ILogger<DeleteDishCommandHandler> logger,
    IRestaurantsRepository restaurantsRepository,
    IDishRepository dishRepository,
    IRestaurantAuthorizationService restaurantAuthorizationService) : IRequestHandler<DeleteDishCommand>
{
    public async Task Handle(DeleteDishCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(request.RestaurantId);
        if (restaurant is null)
        {
            throw new KeyNotFoundException($"Restaurant with id {request.RestaurantId} not found.");
        }

        if (!restaurantAuthorizationService.Authorize(restaurant, ResourceOperations.Update))
        {
            throw new UnauthorizedAccessException("User is not authorized to delete dishes for this restaurant.");
        }

        var dish = restaurant.Dishes.FirstOrDefault(d => d.Id == request.DishId);
        if (dish is null)
        {
            throw new KeyNotFoundException(
                $"Dish with id {request.DishId} was not found in restaurant with id {request.RestaurantId}.");
        }

        var deleted = await dishRepository.DeleteDishAsync(request.DishId);
        if (!deleted)
        {
            throw new KeyNotFoundException($"Dish with id {request.DishId} was not found.");
        }

        logger.LogInformation(
            "Deleted dish {DishId} from restaurant {RestaurantId}",
            request.DishId,
            request.RestaurantId);
    }
}
