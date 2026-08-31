using System.ComponentModel.DataAnnotations;

namespace Restaurants.Mvc.Models;

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

public class RegisterViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), MinLength(6)]
    public string Password { get; set; } = string.Empty;
}

public class RestaurantFormViewModel
{
    public int? Id { get; set; }

    [Required, StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required, Range(1, int.MaxValue, ErrorMessage = "Select a category")]
    public int CategoryId { get; set; }

    public bool HasDelivery { get; set; }

    [Required, EmailAddress]
    public string ContactEmail { get; set; } = string.Empty;

    [Required, RegularExpression(@"^\+?[1-9]\d{1,14}$", ErrorMessage = "Use E.164 format, e.g. +12025550123")]
    public string ContactNumber { get; set; } = string.Empty;

    public string? City { get; set; }
    public string? Street { get; set; }
    public string? PostalCode { get; set; }
}

public class CategoryFormViewModel
{
    public int? Id { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
}

public class DishFormViewModel
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public int? KiloCalories { get; set; }

    [Required, Range(0, 100000)]
    public decimal Price { get; set; }
}

public class ProfileViewModel
{
    [DataType(DataType.Date)]
    public DateOnly? DateOfBirth { get; set; }

    public string? Nationality { get; set; }
}

public class RoleAssignViewModel
{
    [Required, EmailAddress]
    public string UserEmail { get; set; } = string.Empty;

    [Required]
    public string RoleName { get; set; } = AppRoles.Owner;
}

public class RestaurantListViewModel
{
    public string? SearchPhrase { get; set; }
    public List<RestaurantDto> Restaurants { get; set; } = [];
    public string? Error { get; set; }
}

public class RestaurantDetailsViewModel
{
    public RestaurantDto Restaurant { get; set; } = new();
    public DishFormViewModel NewDish { get; set; } = new();
    public bool CanManage { get; set; }
    public string? Error { get; set; }
}
