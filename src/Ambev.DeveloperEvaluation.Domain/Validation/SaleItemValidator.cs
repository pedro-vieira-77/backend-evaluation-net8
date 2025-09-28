using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

/// <summary>
/// Validator for SaleItem entity that defines validation rules for all sale item properties.
/// </summary>
public class SaleItemValidator : AbstractValidator<SaleItem>
{
    /// <summary>
    /// Initializes validation rules for SaleItem entity.
    /// </summary>
    public SaleItemValidator()
    {
        RuleFor(item => item.ProductId)
            .NotEmpty().WithMessage("Product ID is required.")
            .Length(1, 50).WithMessage("Product ID must be between 1 and 50 characters.");

        RuleFor(item => item.ProductName)
            .NotEmpty().WithMessage("Product name is required.")
            .Length(1, 200).WithMessage("Product name must be between 1 and 200 characters.");

        RuleFor(item => item.Quantity)
            .InclusiveBetween(1, 20).WithMessage("Quantity must be between 1 and 20 items.");

        RuleFor(item => item.UnitPrice)
            .GreaterThan(0).WithMessage("Unit price must be greater than zero.");

        RuleFor(item => item.Discount)
            .GreaterThanOrEqualTo(0).WithMessage("Discount cannot be negative.");

        RuleFor(item => item.TotalAmount)
            .GreaterThan(0).WithMessage("Total amount must be greater than zero.");

        // Business rule validation: Total amount should equal (UnitPrice * Quantity) - Discount
        RuleFor(item => item)
            .Must(item => Math.Abs(item.TotalAmount - ((item.UnitPrice * item.Quantity) - item.Discount)) < 0.01m)
            .WithMessage("Total amount calculation is incorrect.");

        // Business rule validation: Discount rules based on quantity
        RuleFor(item => item)
            .Must(ValidateDiscountRules)
            .WithMessage("Discount does not follow business rules for quantity-based discounts.");
    }

    /// <summary>
    /// Validates that discount follows the business rules based on quantity.
    /// </summary>
    /// <param name="item">The sale item to validate</param>
    /// <returns>True if discount is correctly applied, false otherwise</returns>
    private static bool ValidateDiscountRules(SaleItem item)
    {
        var subtotal = item.UnitPrice * item.Quantity;
        var expectedDiscountPercentage = item.Quantity switch
        {
            >= 10 and <= 20 => 0.20m, // 20% discount
            >= 4 and < 10 => 0.10m,   // 10% discount
            _ => 0m                    // No discount for less than 4 items
        };

        var expectedDiscount = subtotal * expectedDiscountPercentage;

        // Allow small rounding differences (less than 1 cent)
        return Math.Abs(item.Discount - expectedDiscount) < 0.01m;
    }
}