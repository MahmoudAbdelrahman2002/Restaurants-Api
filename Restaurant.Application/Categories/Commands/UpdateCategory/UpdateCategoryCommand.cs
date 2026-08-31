using MediatR;

namespace Restaurants.Application.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommand : IRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
