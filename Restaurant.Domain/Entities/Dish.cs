using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Domain.Entities
{
    public class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int? KiloCalories { get; set; }

        public decimal Price { get; set; }
        public int RestaurantId { get; set; }
        public string? PhotoUrl { get; set; }
    }
}
