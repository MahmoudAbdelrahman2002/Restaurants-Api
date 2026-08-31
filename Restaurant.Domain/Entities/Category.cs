namespace Restaurants.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Restaurant> Restaurants { get; set; } = [];
}
