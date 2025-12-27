using Restaurants.Domain.Entities;
using Restaurants.Domain;

namespace Restaurants.Domain.Interfaces
{
    public interface IRestaurantAuthorizationService
    {
        bool Authorize(Restaurant restaurant, ResourceOperations resourceOperation);
    }
}