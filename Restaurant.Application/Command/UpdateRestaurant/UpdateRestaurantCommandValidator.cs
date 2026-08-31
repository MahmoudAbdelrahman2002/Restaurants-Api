using FluentValidation;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Command.UpdateRestaurant;

public class UpdateRestaurantCommandValidator : AbstractValidator<UpdateRestaurantCommand>
{
    public UpdateRestaurantCommandValidator(ICategoryRepository categoryRepository)
    {
        RuleFor(x => x.Name)
            .Length(3, 100);
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required");
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Category is required")
            .MustAsync(async (id, _) => await categoryRepository.GetByIdAsync(id) is not null)
            .WithMessage("Selected category does not exist");
        RuleFor(x => x.ContactEmail)
            .EmailAddress().WithMessage("A valid email is required");
        RuleFor(x => x.ContactNumber)
            .NotEmpty().WithMessage("Contact number is required")
            .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("A valid contact number is required");
    }
}
