using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Users;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Command.CreateRestaurant;

public class CreateRestaurantCommandHandler(ILogger<CreateRestaurantCommandHandler> logger,
    IMapper mapper,IRestaurantsRepository restaurantsRepository,IUserContext userContext):IRequestHandler<CreateRestaurantCommand,int>
{
    public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {

        logger.LogInformation("Creating a new restaurant");
        var user= userContext.GetCurrentUser();
        var restaurant = mapper.Map<Restaurant>(request);
        restaurant.OwnerId = user.Id;
        var createdRestaurantId = await restaurantsRepository.CreateRestaurantAsync(restaurant);
        logger.LogInformation("Created restaurant with id: {Id}", createdRestaurantId);
        return createdRestaurantId;
    }
}