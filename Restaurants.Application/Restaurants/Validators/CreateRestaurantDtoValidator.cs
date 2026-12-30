using FluentValidation;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
// using Restaurants.Application.Restaurants.Dtos;

namespace Restaurants.Application.Restaurants.Validators;

public class CreateRestaurantDtoValidator : AbstractValidator<CreateRestaurantCommand>
{


    // create a customer validation
    private readonly List<string> valid_category = ["Italian", "Mexican", "Japanese", "American", "Indian"];



    public CreateRestaurantDtoValidator()
    {
        RuleFor(dot => dot.Name).Length(3, 100);
        RuleFor(dot => dot.Category).NotEmpty()
        // .Must(cat => valid_category.Contains(cat))
        .Must(valid_category.Contains)

        // .Custom((val, context) =>
        // {
        //     var isValid = valid_category.Contains(val);
        //     if (!isValid)
        //     {
        //         context.AddFailure("Category", $"insert a valid category from this menu => {string.Join(" , ", valid_category)}");
        //     }
        // })
        ;

        RuleFor(dot => dot.Description).NotEmpty().WithMessage("Insert Your Descriptions");
        RuleFor(dot => dot.address.PostalCode).NotEmpty().Matches(@"^\d{2}-\d{3}$").WithMessage("insert a valid postal code (xx-xxx)");

    }
}
