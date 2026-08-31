using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain;
using Restaurants.Domain.Interfaces;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Dishes.Commands.UploadDishPhoto;

public class UploadDishPhotoCommandHandler(
    ILogger<UploadDishPhotoCommandHandler> logger,
    IRestaurantsRepository restaurantsRepository,
    IDishRepository dishRepository,
    IRestaurantAuthorizationService restaurantAuthorizationService,
    IBlobStorageService blobStorageService) : IRequestHandler<UploadDishPhotoCommand>
{
    public async Task Handle(UploadDishPhotoCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Uploading photo for dish {DishId} in restaurant {RestaurantId}",
            request.DishId,
            request.RestaurantId);

        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(request.RestaurantId);
        if (restaurant is null)
        {
            throw new KeyNotFoundException($"Restaurant with Id {request.RestaurantId} not found.");
        }

        if (!restaurantAuthorizationService.Authorize(restaurant, ResourceOperations.Update))
        {
            throw new UnauthorizedAccessException("User is not authorized to update this dish photo.");
        }

        var dish = restaurant.Dishes.FirstOrDefault(d => d.Id == request.DishId)
            ?? await dishRepository.GetDishByIdAsync(request.DishId);

        if (dish is null || dish.RestaurantId != request.RestaurantId)
        {
            throw new KeyNotFoundException(
                $"Dish with id {request.DishId} was not found in restaurant with id {request.RestaurantId}.");
        }

        dish.PhotoUrl = await blobStorageService.UploadDishPhotoAsync(request.File, request.FileName);
        await dishRepository.UpdateDishAsync(dish);
    }
}
