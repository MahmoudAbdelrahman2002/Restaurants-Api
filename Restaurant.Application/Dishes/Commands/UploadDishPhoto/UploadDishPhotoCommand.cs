using MediatR;

namespace Restaurants.Application.Dishes.Commands.UploadDishPhoto;

public class UploadDishPhotoCommand : IRequest
{
    public int RestaurantId { get; set; }
    public int DishId { get; set; }
    public string FileName { get; set; } = default!;
    public Stream File { get; set; } = default!;
}
