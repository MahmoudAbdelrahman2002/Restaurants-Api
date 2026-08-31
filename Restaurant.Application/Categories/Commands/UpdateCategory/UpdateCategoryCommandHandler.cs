using FluentValidation;
using MediatR;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Category name is required.")
            .MaximumLength(100).WithMessage("Category name cannot exceed 100 characters.");
    }
}

public class UpdateCategoryCommandHandler(ICategoryRepository categoryRepository)
    : IRequestHandler<UpdateCategoryCommand>
{
    public async Task Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var existing = await categoryRepository.GetByIdAsync(request.Id);
        if (existing is null)
        {
            throw new KeyNotFoundException($"Category with id {request.Id} was not found.");
        }

        var name = request.Name.Trim();
        if (await categoryRepository.NameExistsAsync(name, request.Id))
        {
            throw new InvalidOperationException($"A category named \"{name}\" already exists.");
        }

        existing.Name = name;
        await categoryRepository.UpdateAsync(existing);
    }
}
