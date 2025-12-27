using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repository;
using Restaurants.Infrastructure.persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Infrastructure.Repository;

public class DishRepository(RestaurantDbContext dbContext) : IDishRepository
{
    public async Task<IEnumerable<Dish>> GetAllDishesAsync()
    {
        return  await dbContext.Dishes.ToListAsync();
    }

    

    public async Task<Dish?> GetDishByIdAsync(int id)
    {
        return await dbContext.Dishes.FirstOrDefaultAsync(d => d.Id == id);


    }

    public async Task<int> CreateDishAsync(Dish dish)
    {
        dbContext.Dishes.Add(dish);
        await dbContext.SaveChangesAsync();
        return dish.Id;
    }

    public async Task<bool> DeleteDishAsync(int id)
    {
        var dish = await dbContext.Dishes.FindAsync(id);
        if (dish == null) return false;

        dbContext.Dishes.Remove(dish);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateDishAsync(Dish dish)
    {
        dbContext.Dishes.Update(dish);
        await dbContext.SaveChangesAsync();
        return true;
    }
}
