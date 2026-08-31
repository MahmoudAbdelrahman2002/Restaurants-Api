using Microsoft.OpenApi;
using Restaurants.API.Middleware;
using Restaurants.Application.Extensions;
using Restaurants.Infrastructure.Extensions;

namespace Restaurants.API.Extensions;

public static class WebApplicationBuildereEtensions
{
    public static void AddPresentationServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddExceptionHandler<ApiExceptionHandler>();
        builder.Services.AddProblemDetails();
        builder.Services.AddAuthentication();

        var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ??
            [
                "http://localhost:4200",
                "https://localhost:7110",
                "http://localhost:5066"
            ];

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("Frontends", policy =>
            {
                policy.WithOrigins(corsOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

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

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddControllers();
    }
}
