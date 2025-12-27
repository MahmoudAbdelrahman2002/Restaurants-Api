using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Dishes.Commands.CreateDish;

public class CreateDishCommandHandler(IMapper mapper,ILogger<CreateDishCommandHandler> logger,IRestaurantsRepository restaurantsRepository,IDishRepository dishRepository) : IRequestHandler<CreateDishCommand,int>
{
     

   async Task<int> IRequestHandler<CreateDishCommand,int>.Handle(CreateDishCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating a new dish for RestaurantId: {RestaurantId}", request.RestaurantId);
        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(request.RestaurantId);
        if (restaurant == null)
        {
            logger.LogWarning("Restaurant with Id: {RestaurantId} not found", request.RestaurantId);
            throw new KeyNotFoundException($"Restaurant with Id {request.RestaurantId} not found.");
        }
        var dish = mapper.Map<Domain.Entities.Dish>(request);
        await dishRepository.CreateDishAsync(dish);
        logger.LogInformation("Dish created successfully for RestaurantId: {RestaurantId}", request.RestaurantId);
         return dish.Id;

    }
}