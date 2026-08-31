using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repository;
using Restaurants.Infrastructure.persistence;

namespace Restaurants.Infrastructure.Repository;

internal class RestaurantsRepository(RestaurantDbContext _dbContext, ILogger<RestaurantsRepository> _logger) : IRestaurantsRepository
{
     async Task<IEnumerable<Restaurant>> IRestaurantsRepository.GetAllRestaurantsAsync(string? searchPhrase)
    {
        _logger.LogInformation("Executing GetAllRestaurantsAsync with SearchPhrase: {SearchPhrase}", searchPhrase ?? "None");

        var query = _dbContext.Restaurants
            .Include(r => r.Dishes)
            .Include(r => r.Address)
            .Include(r => r.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchPhrase))
        {
            var phrase = searchPhrase.Trim();
            query = query.Where(r =>
                r.Name.Contains(phrase) ||
                r.Description.Contains(phrase) ||
                (r.Category != null && r.Category.Name.Contains(phrase)) ||
                (r.Address != null && r.Address.City != null && r.Address.City.Contains(phrase)) ||
                (r.Address != null && r.Address.Street != null && r.Address.Street.Contains(phrase)) ||
                r.Dishes.Any(d =>
                    d.Name.Contains(phrase) ||
                    d.Description.Contains(phrase)));
        }

        var restaurants = await query.ToListAsync();

        _logger.LogInformation("Retrieved {Count} restaurants from database", restaurants.Count);
        return restaurants;

    }
    async Task<Restaurant?> IRestaurantsRepository.GetRestaurantByIdAsync(int id)
    {
        _logger.LogInformation("Executing GetRestaurantByIdAsync for Id: {RestaurantId}", id);
        var restaurant = await _dbContext.Restaurants
            .Include(r => r.Address)
            .Include(r => r.Dishes)
            .Include(r => r.Category)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (restaurant == null)
        {
            _logger.LogWarning("Restaurant with Id: {RestaurantId} not found", id);
        }
        else
        {
            _logger.LogInformation("Successfully retrieved restaurant: {RestaurantName} (Id: {RestaurantId})", restaurant.Name, id);
        }

        return restaurant;
    }

    async Task<bool> IRestaurantsRepository.NameExistsAsync(string name, int? excludeRestaurantId)
    {
        var normalized = name.Trim();
        return await _dbContext.Restaurants.AnyAsync(r =>
            r.Name.ToLower() == normalized.ToLower()
            && (excludeRestaurantId == null || r.Id != excludeRestaurantId));
    }

    async Task<int> IRestaurantsRepository.CreateRestaurantAsync(Restaurant restaurant)
    {
        _logger.LogInformation("Creating new restaurant: {RestaurantName}", restaurant.Name);
        await _dbContext.Restaurants.AddAsync(restaurant);
        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("Successfully created restaurant with Id: {RestaurantId}", restaurant.Id);
        return restaurant.Id;
    }
    async Task<bool> IRestaurantsRepository.DeleteRestaurantAsync(int id)
    {
        _logger.LogInformation("Attempting to delete restaurant with Id: {RestaurantId}", id);
        var restaurant = await _dbContext.Restaurants.FindAsync(id);
        if (restaurant == null)
        {
            _logger.LogWarning("Cannot delete - Restaurant with Id: {RestaurantId} not found", id);
            return false;
        }
        _dbContext.Restaurants.Remove(restaurant);
        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("Successfully deleted restaurant: {RestaurantName} (Id: {RestaurantId})", restaurant.Name, id);
        return true;
    }
    async Task<bool> IRestaurantsRepository.UpdateRestaurantAsync(Restaurant restaurant)
    {
        _logger.LogInformation("Attempting to update restaurant with Id: {RestaurantId}", restaurant.Id);
        var existingRestaurant = await _dbContext.Restaurants.Include(r => r.Address).FirstOrDefaultAsync(r => r.Id == restaurant.Id);
        if (existingRestaurant == null)
        {
            _logger.LogWarning("Cannot update - Restaurant with Id: {RestaurantId} not found", restaurant.Id);
            return false;
        }
        existingRestaurant.Name = restaurant.Name;
        existingRestaurant.Description = restaurant.Description;
        existingRestaurant.CategoryId = restaurant.CategoryId;
        existingRestaurant.HasDelivery = restaurant.HasDelivery;
        existingRestaurant.ContactEmail = restaurant.ContactEmail;
        existingRestaurant.ContactNumber = restaurant.ContactNumber;
        existingRestaurant.LogoUrl = restaurant.LogoUrl;
        if (restaurant.Address != null)
        {
            existingRestaurant.Address ??= new Address();
            existingRestaurant.Address.City = restaurant.Address.City;
            existingRestaurant.Address.Street = restaurant.Address.Street;
            existingRestaurant.Address.PostalCode = restaurant.Address.PostalCode;
        }
        _dbContext.Restaurants.Update(existingRestaurant);
        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("Successfully updated restaurant: {RestaurantName} (Id: {RestaurantId})", restaurant.Name, restaurant.Id);
        return true;
    }

}
