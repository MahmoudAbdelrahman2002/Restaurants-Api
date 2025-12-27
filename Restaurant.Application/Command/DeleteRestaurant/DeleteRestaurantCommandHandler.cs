using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Command.DeleteRestaurant;

public class DeleteRestaurantCommandHandler(ILogger<DeleteRestaurantCommandHandler> logger, IRestaurantsRepository restaurantsRepository,IMapper mapper) : IRequestHandler<DeleteRestaurantCommand, bool>
{
    public Task<bool> Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        // Implement the logic to delete the restaurant by request.Id
        // Return true if deletion was successful, otherwise false
        logger.LogInformation("Deleting restaurant with Id: {RestaurantId}", request.Id);
        return restaurantsRepository.DeleteRestaurantAsync(request.Id);

    }
}
