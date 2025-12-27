using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Infrastructure.persistence
{
   public class RestaurantDbContext : IdentityDbContext<User>
    {
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Dish> Dishes { get; set; }
        public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Restaurant>(entity =>
            {
                entity.OwnsOne(r => r.Address);
            });
            modelBuilder.Entity<Restaurant>().
                HasMany(r => r.Dishes)
                .WithOne().HasForeignKey(d => d.RestaurantId);

            // Ignore passkey entities if not using passkey authentication
            modelBuilder.Ignore<IdentityUserPasskey<string>>();
            modelBuilder.Ignore<IdentityPasskeyData>();

            modelBuilder.Entity<User>()
                .HasMany(u => u.OwnerRestaurants)
                .WithOne(r => r.Owner)
                .HasForeignKey(r => r.OwnerId);
        }
    }
}
