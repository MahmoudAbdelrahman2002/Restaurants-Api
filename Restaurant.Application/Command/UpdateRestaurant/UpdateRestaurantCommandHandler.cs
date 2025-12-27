using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Command.UpdateRestaurant;

public class UpdateRestaurantCommandHandler(ILogger<UpdateRestaurantCommandHandler> logger, IRestaurantsRepository restaurantsRepository,IMapper mapper) : IRequestHandler<UpdateRestaurantCommand, bool>
{
    public Task<bool> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        // Implementation for updating a restaurant would go here
        throw new NotImplementedException();
    }
}
