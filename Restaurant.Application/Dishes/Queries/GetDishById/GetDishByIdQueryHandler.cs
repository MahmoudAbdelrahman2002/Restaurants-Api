using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Dishes.Dtos;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Dishes.Queries.GetDishById;

public class GetDishByIdQueryHandler(ILogger<GetDishByIdQueryHandler> logger,IRestaurantsRepository restaurantsRepository,IMapper mapper) : IRequestHandler<GetDishByIdQuery, DishDto>
{
    async Task<DishDto> IRequestHandler<GetDishByIdQuery, DishDto>.Handle(GetDishByIdQuery request, CancellationToken cancellationToken)
    {
        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(request.RestaurantId);
        if (restaurant == null)
        {
            logger.LogWarning("Restaurant with id {RestaurantId} was not found.", request.RestaurantId);
            throw new KeyNotFoundException($"Restaurant with id {request.RestaurantId} was not found.");
        }
        var dish = restaurant.Dishes.FirstOrDefault(d => d.Id == request.DishId);
        if (dish == null)
        {
            logger.LogWarning("Dish with id {DishId} was not found in restaurant with id {RestaurantId}.", request.DishId, request.RestaurantId);
            throw new KeyNotFoundException($"Dish with id {request.DishId} was not found in restaurant with id {request.RestaurantId}.");
        }
        var dishDto = mapper.Map<DishDto>(dish);
        return dishDto;

    }
}

