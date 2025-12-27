using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repository;
using Restaurants.Infrastructure.persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Infrastructure.Repository;

internal class RestaurantsRepository(RestaurantDbContext _dbContext) : IRestaurantsRepository
{
     async Task<IEnumerable<Restaurant>> IRestaurantsRepository.GetAllRestaurantsAsync(string? searchPhrase)
    {


        var restaurants = await _dbContext.Restaurants
            .Include(r => r.Dishes)
            .Where(r => string.IsNullOrEmpty(searchPhrase) ||
                        r.Name.Contains(searchPhrase) ||
                        r.Description.Contains(searchPhrase) ||
                        r.Category.Contains(searchPhrase))
            .ToListAsync();
        return restaurants;

    }
    async Task<Restaurant?> IRestaurantsRepository.GetRestaurantByIdAsync(int id)
    {
        var restaurant = await _dbContext.Restaurants.Include(r => r.Address).Include(r => r.Dishes).FirstOrDefaultAsync(r => r.Id == id);
        return restaurant;
    }
    async Task<int> IRestaurantsRepository.CreateRestaurantAsync(Restaurant restaurant)
    {
        await _dbContext.Restaurants.AddAsync(restaurant);
        await _dbContext.SaveChangesAsync();
        return restaurant.Id;
    }
    async Task<bool> IRestaurantsRepository.DeleteRestaurantAsync(int id)
    {
        var restaurant = await _dbContext.Restaurants.FindAsync(id);
        if (restaurant == null)
        {
            return false;
        }
        _dbContext.Restaurants.Remove(restaurant);
        await _dbContext.SaveChangesAsync();
        return true;
    }
    async Task<bool> IRestaurantsRepository.UpdateRestaurantAsync(Restaurant restaurant)
    {
        var existingRestaurant = await _dbContext.Restaurants.Include(r => r.Address).FirstOrDefaultAsync(r => r.Id == restaurant.Id);
        if (existingRestaurant == null)
        {
            return false;
        }
        existingRestaurant.Name = restaurant.Name;
        existingRestaurant.Description = restaurant.Description;
        existingRestaurant.Category = restaurant.Category;
        existingRestaurant.HasDelivery = restaurant.HasDelivery;
        if (existingRestaurant.Address != null && restaurant.Address != null)
        {
            existingRestaurant.Address.City = restaurant.Address.City;
            existingRestaurant.Address.Street = restaurant.Address.Street;
            existingRestaurant.Address.PostalCode = restaurant.Address.PostalCode;
        }
        _dbContext.Restaurants.Update(existingRestaurant);
        await _dbContext.SaveChangesAsync();
        return true;
    }

}

