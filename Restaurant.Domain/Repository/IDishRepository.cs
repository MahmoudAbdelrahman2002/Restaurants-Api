using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Domain.Repository;

public interface IDishRepository
{
    Task<IEnumerable<Dish>> GetAllDishesAsync();
    Task<Dish?> GetDishByIdAsync(int id);
    Task<bool> NameExistsInRestaurantAsync(int restaurantId, string name, int? excludeDishId = null);
    Task<int> CreateDishAsync(Dish dish);
    Task<bool> DeleteDishAsync(int id);
    Task<bool> UpdateDishAsync(Dish dish);
}
