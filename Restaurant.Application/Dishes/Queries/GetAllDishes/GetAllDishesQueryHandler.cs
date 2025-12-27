using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Dishes.Dtos;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Dishes.Queries.GetAllDishes;

public class GetAllDishesQueryHandler(IMapper mapper, ILogger<GetAllDishesQueryHandler> logger, IDishRepository dishRepository, IRestaurantsRepository restaurantsRepository) : IRequestHandler<GetAllDishesQuery, List<DishDto>>
{
   async Task<List<DishDto>> IRequestHandler<GetAllDishesQuery, List<DishDto>>.Handle(GetAllDishesQuery request, CancellationToken cancellationToken)
    {
        var restaurantExists = await restaurantsRepository.GetRestaurantByIdAsync(request.RestaurantId);
        if (restaurantExists is null)
        {
            logger.LogWarning("Restaurant with id {RestaurantId} not found.", request.RestaurantId);
            return new List<DishDto>();
        }
        var dishes= restaurantExists.Dishes;
        return mapper.Map<List<DishDto>>(dishes);

    }
}
