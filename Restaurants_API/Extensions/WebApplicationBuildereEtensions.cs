using Microsoft.OpenApi;
using Restaurants.Application.Extensions;
using Restaurants.Infrastructure.Extensions;

namespace Restaurants.API.Extensions;

public static class WebApplicationBuildereEtensions
{
    public static void AddPresentationServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication();
        builder.Services.AddApplication();
        builder.Services.AddSwaggerGen(config =>
        {
            config.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Please enter token",
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer"
            });
            
        });

        builder.Services.AddOpenApi();
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddInfrastructure(builder.Configuration);


        builder.Services.AddControllers();
    }
}
