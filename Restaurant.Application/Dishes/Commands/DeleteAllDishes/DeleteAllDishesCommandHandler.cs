using MediatR;
using Restaurants.Domain;
using Restaurants.Domain.Interfaces;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Dishes.Commands.DeleteAllDishes;

public class DeleteAllDishesCommandHandler(
    IRestaurantsRepository restaurantsRepository,
    IRestaurantAuthorizationService restaurantAuthorizationService) : IRequestHandler<DeleteAllDishesCommand>
{
    public async Task Handle(DeleteAllDishesCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(request.RestaurantId);
        if (restaurant is null)
        {
            throw new KeyNotFoundException($"Restaurant with id {request.RestaurantId} not found.");
        }

        if (!restaurantAuthorizationService.Authorize(restaurant, ResourceOperations.Delete))
        {
            throw new UnauthorizedAccessException("User is not authorized to delete dishes for this restaurant.");
        }

        restaurant.Dishes.Clear();
        await restaurantsRepository.UpdateRestaurantAsync(restaurant);
    }
}
