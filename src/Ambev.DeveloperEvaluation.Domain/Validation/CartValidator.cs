using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

public class CartValidator : AbstractValidator<Cart>
{
    public CartValidator()
    {
        RuleFor(cart => cart.UserId)
            .NotEmpty()
            .WithMessage("User ID is required.");

        RuleFor(cart => cart.Date)
            .NotEmpty()
            .WithMessage("Cart date is required.");

        RuleFor(cart => cart.Products)
            .NotNull()
            .WithMessage("Products collection cannot be null.")
            .Must(products => products.Count > 0)
            .WithMessage("Cart must contain at least one product.");

        RuleForEach(cart => cart.Products)
            .SetValidator(new CartItemValidator());
    }
}

public class CartItemValidator : AbstractValidator<CartItem>
{
    public CartItemValidator()
    {
        RuleFor(item => item.ProductId)
            .NotEmpty()
            .WithMessage("Product ID is required.");

        RuleFor(item => item.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");

        RuleFor(item => item.CartId)
            .NotEmpty()
            .WithMessage("Cart ID is required.");
    }
}