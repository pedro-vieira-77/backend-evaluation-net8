using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

public class ProductValidator : AbstractValidator<Product>
{
    public ProductValidator()
    {
        RuleFor(product => product.Title)
            .NotEmpty()
            .WithMessage("Product title is required.")
            .MinimumLength(1)
            .WithMessage("Product title must be at least 1 character long.")
            .MaximumLength(200)
            .WithMessage("Product title cannot be longer than 200 characters.");

        RuleFor(product => product.Price)
            .GreaterThan(0)
            .WithMessage("Product price must be greater than zero.");

        RuleFor(product => product.Description)
            .NotEmpty()
            .WithMessage("Product description is required.")
            .MaximumLength(1000)
            .WithMessage("Product description cannot be longer than 1000 characters.");

        RuleFor(product => product.Category)
            .NotEmpty()
            .WithMessage("Product category is required.")
            .MaximumLength(100)
            .WithMessage("Product category cannot be longer than 100 characters.");

        RuleFor(product => product.Image)
            .NotEmpty()
            .WithMessage("Product image URL is required.");

        RuleFor(product => product.Rating)
            .NotNull()
            .WithMessage("Product rating is required.");

        RuleFor(product => product.Rating.Rate)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Rating rate must be greater than or equal to zero.")
            .LessThanOrEqualTo(5)
            .WithMessage("Rating rate must be less than or equal to 5.");

        RuleFor(product => product.Rating.Count)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Rating count must be greater than or equal to zero.");
    }
}