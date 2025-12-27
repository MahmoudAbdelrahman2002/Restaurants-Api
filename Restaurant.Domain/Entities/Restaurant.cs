using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace Restaurants.Domain.Entities
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }

        public bool HasDelivery { get; set; }

        public string? ContactEmail { get; set; }
        public string? ContactNumber { get; set; }

        public Address? Address { get; set; }

        public List<Dish> Dishes { get; set; } = new();

        public User? Owner { get; set; }=default!;
        public string? OwnerId { get; set; }=default!;






    }
}
