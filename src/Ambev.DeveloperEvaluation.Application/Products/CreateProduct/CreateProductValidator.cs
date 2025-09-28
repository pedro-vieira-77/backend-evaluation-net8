using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Products.CreateProduct;

/// <summary>
/// Validator for CreateProductCommand
/// </summary>
public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    /// <summary>
    /// Initializes validation rules for CreateProductCommand
    /// </summary>
    public CreateProductValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Product title is required.")
            .MinimumLength(1)
            .WithMessage("Product title must be at least 1 character long.")
            .MaximumLength(200)
            .WithMessage("Product title cannot be longer than 200 characters.");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Product price must be greater than zero.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Product description is required.")
            .MaximumLength(1000)
            .WithMessage("Product description cannot be longer than 1000 characters.");

        RuleFor(x => x.Category)
            .NotEmpty()
            .WithMessage("Product category is required.")
            .MaximumLength(100)
            .WithMessage("Product category cannot be longer than 100 characters.");

        RuleFor(x => x.Image)
            .NotEmpty()
            .WithMessage("Product image URL is required.");

        RuleFor(x => x.Rating)
            .NotNull()
            .WithMessage("Product rating is required.");

        RuleFor(x => x.Rating.Rate)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Rating rate must be greater than or equal to zero.")
            .LessThanOrEqualTo(5)
            .WithMessage("Rating rate must be less than or equal to 5.")
            .When(x => x.Rating != null);

        RuleFor(x => x.Rating.Count)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Rating count must be greater than or equal to zero.")
            .When(x => x.Rating != null);
    }
}