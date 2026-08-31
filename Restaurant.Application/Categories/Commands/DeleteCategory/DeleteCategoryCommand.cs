using MediatR;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Categories.Commands.DeleteCategory;

public class DeleteCategoryCommand(int id) : IRequest
{
    public int Id { get; } = id;
}

public class DeleteCategoryCommandHandler(ICategoryRepository categoryRepository)
    : IRequestHandler<DeleteCategoryCommand>
{
    public async Task Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var existing = await categoryRepository.GetByIdAsync(request.Id);
        if (existing is null)
        {
            throw new KeyNotFoundException($"Category with id {request.Id} was not found.");
        }

        if (await categoryRepository.HasRestaurantsAsync(request.Id))
        {
            throw new InvalidOperationException(
                "Cannot delete this category while restaurants are assigned to it. Reassign or delete those restaurants first.");
        }

        await categoryRepository.DeleteAsync(request.Id);
    }
}
