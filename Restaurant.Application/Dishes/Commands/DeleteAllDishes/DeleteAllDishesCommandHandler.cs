using AutoMapper;
using MediatR;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Dishes.Commands.DeleteAllDishes;

public class DeleteAllDishesCommandHandler(IMapper mapper,IRestaurantsRepository restaurantsRepository) : IRequestHandler<DeleteAllDishesCommand>
{
  

   async Task IRequestHandler<DeleteAllDishesCommand>.Handle(DeleteAllDishesCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(request.RestaurantId);
        if (restaurant is null)
        {
            throw new KeyNotFoundException($"Restaurant with id {request.RestaurantId} not found.");
        }
        restaurant.Dishes.Clear();
        await restaurantsRepository.UpdateRestaurantAsync(restaurant);

    }
}
