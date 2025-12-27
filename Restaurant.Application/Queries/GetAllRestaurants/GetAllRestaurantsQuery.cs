using MediatR;
using Restaurants.Application.Restaurants.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Queries.GetAllRestaurants;

public class GetAllRestaurantsQuery: IRequest<IEnumerable<RestaurantDto>>
{
    public string? SearchPhrase { get; set; }
}
