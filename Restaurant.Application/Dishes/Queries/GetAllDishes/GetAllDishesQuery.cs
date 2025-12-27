using MediatR;
using Restaurants.Application.Dishes.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Dishes.Queries.GetAllDishes;

public class GetAllDishesQuery(int id) : IRequest<List<DishDto>>
{
    public int RestaurantId { get; } = id;

}
