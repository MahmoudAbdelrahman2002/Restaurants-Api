using AutoMapper;
using MediatR;
using Restaurants.Application.Categories.Dtos;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Categories.Queries.GetAllCategories;

public class GetAllCategoriesQuery : IRequest<IReadOnlyList<CategoryDto>>;

public class GetAllCategoriesQueryHandler(ICategoryRepository categoryRepository, IMapper mapper)
    : IRequestHandler<GetAllCategoriesQuery, IReadOnlyList<CategoryDto>>
{
    public async Task<IReadOnlyList<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await categoryRepository.GetAllAsync();
        return mapper.Map<IReadOnlyList<CategoryDto>>(categories);
    }
}
