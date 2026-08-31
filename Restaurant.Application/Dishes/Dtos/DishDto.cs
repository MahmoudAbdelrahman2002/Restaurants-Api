
namespace Restaurants.Application.Dishes.Dtos;

public class DishDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int? KiloCalories { get; set; }

    public decimal Price { get; set; }
    public string? PhotoUrl { get; set; }
}
