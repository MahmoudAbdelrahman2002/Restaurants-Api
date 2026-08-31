using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain;
using Restaurants.Domain.Interfaces;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Dishes.Commands.CreateDish;

public class CreateDishCommandHandler(
    IMapper mapper,
    ILogger<CreateDishCommandHandler> logger,
    IRestaurantsRepository restaurantsRepository,
    IDishRepository dishRepository,
    IRestaurantAuthorizationService restaurantAuthorizationService) : IRequestHandler<CreateDishCommand, int>
{
    public async Task<int> Handle(CreateDishCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating a new dish for RestaurantId: {RestaurantId}", request.RestaurantId);
        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(request.RestaurantId);
        if (restaurant == null)
        {
            logger.LogWarning("Restaurant with Id: {RestaurantId} not found", request.RestaurantId);
            throw new KeyNotFoundException($"Restaurant with Id {request.RestaurantId} not found.");
        }

        if (!restaurantAuthorizationService.Authorize(restaurant, ResourceOperations.Update))
        {
            logger.LogWarning("User is not authorized to create a dish for RestaurantId: {RestaurantId}", request.RestaurantId);
            throw new UnauthorizedAccessException("User is not authorized to create a dish for this restaurant.");
        }

        if (await dishRepository.NameExistsInRestaurantAsync(request.RestaurantId, request.Name))
        {
            throw new InvalidOperationException(
                $"This restaurant already has a dish named \"{request.Name.Trim()}\".");
        }

        var dish = mapper.Map<Domain.Entities.Dish>(request);
        await dishRepository.CreateDishAsync(dish);
        logger.LogInformation("Dish created successfully for RestaurantId: {RestaurantId}", request.RestaurantId);
        return dish.Id;
    }
}
