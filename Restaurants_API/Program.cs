using Restaurants.Infrastructure.Extensions;
using Restaurants.Infrastructure.Seeders;
using Restaurants.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Restaurants.Domain.Entities;
using Microsoft.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Swashbuckle.AspNetCore;
using Restaurants.API.Extensions;
namespace Restaurants_API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.AddPresentationServices();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi



            var app = builder.Build();
            var scope = app.Services.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredService<IRestaurantSeeder>();
            await seeder.Seed();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
               
            }
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
                options.RoutePrefix = string.Empty;
            });


            app.UseStaticFiles();
            app.UseHttpsRedirection();
            app.MapGroup("api/identity").WithTags("Identity").MapIdentityApi<User>();
            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
