using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain;
using Restaurants.Domain.Interfaces;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Command.UpdateRestaurant;

public class UpdateRestaurantCommandHandler(
    ILogger<UpdateRestaurantCommandHandler> logger,
    IRestaurantsRepository restaurantsRepository,
    ICategoryRepository categoryRepository,
    IMapper mapper,
    IRestaurantAuthorizationService restaurantAuthorizationService) : IRequestHandler<UpdateRestaurantCommand, bool>
{
    public async Task<bool> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating restaurant with Id: {RestaurantId}", request.Id);
        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(request.Id);
        if (restaurant == null)
        {
            logger.LogWarning("Restaurant with Id {RestaurantId} not found.", request.Id);
            return false;
        }

        if (!restaurantAuthorizationService.Authorize(restaurant, ResourceOperations.Update))
        {
            logger.LogWarning("User is not authorized to update restaurant {RestaurantId}.", request.Id);
            throw new UnauthorizedAccessException("User is not authorized to update this restaurant.");
        }

        if (await restaurantsRepository.NameExistsAsync(request.Name, request.Id))
        {
            throw new InvalidOperationException($"A restaurant named \"{request.Name.Trim()}\" already exists.");
        }

        if (await categoryRepository.GetByIdAsync(request.CategoryId) is null)
        {
            throw new InvalidOperationException("Selected category does not exist.");
        }

        mapper.Map(request, restaurant);
        return await restaurantsRepository.UpdateRestaurantAsync(restaurant);
    }
}
