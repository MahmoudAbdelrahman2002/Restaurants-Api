using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Queries.GetAllRestaurants;

public class GetAllRestaurantsQueryHandler(ILogger<GetAllRestaurantsQueryHandler> logger, IRestaurantsRepository restaurantsRepository, IMapper mapper) : IRequestHandler<GetAllRestaurantsQuery, IEnumerable<RestaurantDto>>
{
   async Task<IEnumerable<RestaurantDto>> IRequestHandler<GetAllRestaurantsQuery, IEnumerable<RestaurantDto>>.Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
    {
        string? searchPhrase = string.IsNullOrWhiteSpace(request.SearchPhrase)
            ? null
            : request.SearchPhrase.Trim();
        logger.LogInformation("Getting all restaurants. SearchPhrase: {SearchPhrase}", searchPhrase ?? "(none)");
        var restaurants = await restaurantsRepository.GetAllRestaurantsAsync(searchPhrase);
        var restaurantDtos = mapper.Map<IEnumerable<RestaurantDto>>(restaurants);
        return restaurantDtos;
    }
}
