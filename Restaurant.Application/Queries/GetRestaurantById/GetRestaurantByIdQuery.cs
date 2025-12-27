using MediatR;
using Restaurants.Application.Restaurants.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Queries.GetRestaurantById;

public class GetRestaurantByIdQuery:IRequest<RestaurantDto?>
{
    public int Id { get; set; }
    
}
