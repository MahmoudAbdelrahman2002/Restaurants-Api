using MediatR;

namespace Restaurants.Application.Command.UpdateRestaurant;

public class UpdateRestaurantCommand : IRequest<bool>
{
    public int Id { get; set; }

    public string Name { get; set; }
    public string Description { get; set; }
    public int CategoryId { get; set; }

    public bool HasDelivery { get; set; }

    public string? ContactEmail { get; set; }
    public string? ContactNumber { get; set; }
    public string? City { get; set; }
    public string? Street { get; set; }
    public string? PostalCode { get; set; }
}
