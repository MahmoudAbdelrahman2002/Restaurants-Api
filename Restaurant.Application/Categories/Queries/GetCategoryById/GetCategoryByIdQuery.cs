using AutoMapper;
using MediatR;
using Restaurants.Application.Categories.Dtos;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Categories.Queries.GetCategoryById;

public class GetCategoryByIdQuery(int id) : IRequest<CategoryDto>
{
    public int Id { get; } = id;
}

public class GetCategoryByIdQueryHandler(ICategoryRepository categoryRepository, IMapper mapper)
    : IRequestHandler<GetCategoryByIdQuery, CategoryDto>
{
    public async Task<CategoryDto> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await categoryRepository.GetByIdAsync(request.Id);
        if (category is null)
        {
            throw new KeyNotFoundException($"Category with id {request.Id} was not found.");
        }

        return mapper.Map<CategoryDto>(category);
    }
}
