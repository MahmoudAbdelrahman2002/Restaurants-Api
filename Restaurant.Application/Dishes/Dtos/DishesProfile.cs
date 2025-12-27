using AutoMapper;
using Restaurants.Application.Dishes.Commands.CreateDish;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Dishes.Dtos;

public class DishesProfile:Profile
{
    public DishesProfile()
    {
        CreateMap<Domain.Entities.Dish, DishDto>();
        CreateMap <CreateDishCommand, Domain.Entities.Dish>();
    }
}
