using Restaurants.Infrastructure.Extensions;
using Restaurants.Infrastructure.Seeders;
using Restaurants.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Restaurants.Domain.Entities;
using Microsoft.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Swashbuckle.AspNetCore;
using Restaurants.API.Extensions;
using Serilog;
namespace Restaurants_API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            try
            {
                var builder = WebApplication.CreateBuilder(args);

                // Configure Application Insights
                builder.Services.AddApplicationInsightsTelemetry(options =>
                {
                    options.ConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"];
                });

                // Add services to the container.
                builder.AddPresentationServices();
                // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi



                var app = builder.Build();
                var scope = app.Services.CreateScope();
                var seeder = scope.ServiceProvider.GetRequiredService<IRestaurantSeeder>();
                await seeder.Seed();

                app.UseExceptionHandler();

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {

                }
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
                    options.RoutePrefix = string.Empty;
                });


                app.UseStaticFiles();
                app.UseHttpsRedirection();
                app.UseCors("Frontends");
                // Registration is disabled — only the seeded Owner account may sign in.
                app.MapPost("/api/identity/register", () => Results.Json(
                    new { title = "Registration disabled", detail = "Only the Owner account can sign in. Guests browse without registering." },
                    statusCode: StatusCodes.Status403Forbidden));
                app.MapGroup("api/identity").WithTags("Identity").MapIdentityApi<User>();
                app.UseAuthentication();

                app.UseAuthorization();


                app.MapControllers();

                app.Run();

            }
            catch (Exception ex)
            {
               Log.Fatal(ex, "Application failed to start correctly.");
            }
            finally { Log.CloseAndFlush(); }
           
        }
    }
}
