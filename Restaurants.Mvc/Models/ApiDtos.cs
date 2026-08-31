namespace Restaurants.Mvc.Models;

public class DishDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? KiloCalories { get; set; }
    public decimal Price { get; set; }
    public string? PhotoUrl { get; set; }
}

public class RestaurantDto
{
    public int Id { get; set; }
    public string? OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool HasDelivery { get; set; }
    public string? LogoUrl { get; set; }
    public string? City { get; set; }
    public string? Street { get; set; }
    public string? PostalCode { get; set; }
    public List<DishDto> Dishes { get; set; } = [];
}

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CurrentUserDto
{
    public string? Id { get; set; }
    public string? Email { get; set; }
    public List<string> Roles { get; set; } = [];
    public DateOnly? DateOfBirth { get; set; }
    public string? Nationality { get; set; }
}

public class EnsureDefaultRoleResponse
{
    public bool Assigned { get; set; }
}

public class LoginResponse
{
    public string TokenType { get; set; } = "Bearer";
    public string AccessToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public string RefreshToken { get; set; } = string.Empty;
}

public class RestaurantPayload
{
    public int? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public bool HasDelivery { get; set; }
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? Street { get; set; }
    public string? PostalCode { get; set; }
}
