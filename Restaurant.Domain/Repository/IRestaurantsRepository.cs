

using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repository;
public interface IRestaurantsRepository
{
    Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync(string? searchPhrase = null);
    Task<Restaurant?> GetRestaurantByIdAsync(int id);
    Task<int> CreateRestaurantAsync(Restaurant restaurant);
    Task<bool> DeleteRestaurantAsync(int id);
    Task<bool> UpdateRestaurantAsync(Restaurant restaurant);
}
