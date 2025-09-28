using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Carts.CreateCart;

/// <summary>
/// Validator for CreateCartCommand that defines validation rules for cart creation.
/// </summary>
public class CreateCartCommandValidator : AbstractValidator<CreateCartCommand>
{
    /// <summary>
    /// Initializes a new instance of CreateCartCommandValidator with defined validation rules.
    /// </summary>
    /// <remarks>
    /// Validation rules:
    /// - UserId: Cannot be empty
    /// - Date: Cannot be default date
    /// - Products: Must contain at least one product
    /// - Each product must have valid ProductId and positive quantity
    /// </remarks>
    public CreateCartCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User ID is required");

        RuleFor(x => x.Date)
            .NotEqual(default(DateTime))
            .WithMessage("Date is required");

        RuleFor(x => x.Products)
            .NotNull()
            .NotEmpty()
            .WithMessage("At least one product is required");

        RuleForEach(x => x.Products).ChildRules(product =>
        {
            product.RuleFor(p => p.ProductId)
                .NotEmpty()
                .WithMessage("Product ID is required");

            product.RuleFor(p => p.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than zero");
        });
    }
}