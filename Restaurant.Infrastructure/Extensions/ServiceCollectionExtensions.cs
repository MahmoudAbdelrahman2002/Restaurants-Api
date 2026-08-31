using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Interfaces;
using Restaurants.Infrastructure.Authorization.Services;
using Restaurants.Infrastructure.Configurations;
using Restaurants.Infrastructure.persistence;
using Restaurants.Infrastructure.Seeders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<RestaurantDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
                // Enable EF Core SQL logging to Application Insights
                options.EnableSensitiveDataLogging(); // Only for Development - shows parameter values
                options.EnableDetailedErrors();
            });
            services.AddScoped<IRestaurantSeeder, RestaurantSeeder>();
            services.AddScoped<Domain.Repository.IRestaurantsRepository, Repository.RestaurantsRepository>();
            services.AddScoped<Domain.Repository.IDishRepository, Repository.DishRepository>();
            services.AddScoped<Domain.Repository.ICategoryRepository, Repository.CategoryRepository>();
            services.AddScoped<IRestaurantAuthorizationService, RestaurantAuthorizationService>();
            services.AddIdentityApiEndpoints<User>().AddRoles<IdentityRole>()
                .AddClaimsPrincipalFactory<Authorization.RestaurantUserClaimsPrincipalFactory>()
                .AddEntityFrameworkStores<RestaurantDbContext>();
            services.Configure<IdentityOptions>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedAccount = false;
                options.Lockout.AllowedForNewUsers = false;
            });
            services.Configure<BlobStorageSettings>(configuration.GetSection("BlobStorage"));
            services.AddScoped<IBlobStorageService, Storage.BlobStorageService>();

        }
    }
}
