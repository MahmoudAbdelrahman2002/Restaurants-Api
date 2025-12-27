using FluentValidation;
using Restaurants.Application.Command.CreateRestaurant;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Command.UpdateRestaurant;


public class UpdateRestaurantCommandValidator : AbstractValidator<UpdateRestaurantCommand>
{
    private readonly List<string> allowedCategories = new List<string>
    {
        "Italian",
        "Chinese",
        "Mexican",
        "Indian",
        "French",
        "Japanese"
    };
    public UpdateRestaurantCommandValidator()
    {
        RuleFor(x => x.Name)
            .Length(3, 100);
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required");
        RuleFor(x => x.Category)
            .Must(category => allowedCategories.Contains(category)).WithMessage("Invalid category");
        RuleFor(x => x.ContactEmail)
            .EmailAddress().WithMessage("A valid email is required");
        RuleFor(x => x.ContactNumber)
            .NotEmpty().WithMessage("Contact number is required")
            .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("A valid contact number is required");

    }
}
