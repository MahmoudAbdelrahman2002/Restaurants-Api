using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Command.DeleteRestaurant;

public class DeleteRestaurantCommand(int id): IRequest<bool>
{
    public int Id { get; } = id;
}
