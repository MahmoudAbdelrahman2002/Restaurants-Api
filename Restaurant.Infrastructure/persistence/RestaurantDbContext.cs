using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.persistence
{
   public class RestaurantDbContext : IdentityDbContext<User>
    {
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Category> Categories { get; set; }

        public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name).HasMaxLength(100).IsRequired();
                entity.HasIndex(c => c.Name).IsUnique();
            });

            modelBuilder.Entity<Restaurant>(entity =>
            {
                entity.Property(r => r.Name).HasMaxLength(200).IsRequired();
                entity.HasIndex(r => r.Name).IsUnique();
                entity.OwnsOne(r => r.Address);
                entity.HasOne(r => r.Category)
                    .WithMany(c => c.Restaurants)
                    .HasForeignKey(r => r.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Restaurant>()
                .HasMany(r => r.Dishes)
                .WithOne()
                .HasForeignKey(d => d.RestaurantId);

            modelBuilder.Entity<Dish>(entity =>
            {
                entity.Property(d => d.Name).HasMaxLength(200).IsRequired();
                entity.HasIndex(d => new { d.RestaurantId, d.Name }).IsUnique();
            });

            modelBuilder.Ignore<IdentityUserPasskey<string>>();
            modelBuilder.Ignore<IdentityPasskeyData>();

            modelBuilder.Entity<User>()
                .HasMany(u => u.OwnerRestaurants)
                .WithOne(r => r.Owner)
                .HasForeignKey(r => r.OwnerId);
        }
    }
}
