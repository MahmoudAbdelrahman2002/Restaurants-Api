using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Dishes.Commands.DeleteAllDishes;

public class DeleteAllDishesCommand(int restaurantId) : IRequest
{
    public int RestaurantId { get; set; } = restaurantId;
  
}
