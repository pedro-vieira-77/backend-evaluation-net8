using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

/// <summary>
/// Validator for Sale entity that defines validation rules for all sale properties.
/// </summary>
public class SaleValidator : AbstractValidator<Sale>
{
    /// <summary>
    /// Initializes validation rules for Sale entity.
    /// </summary>
    public SaleValidator()
    {
        RuleFor(sale => sale.SaleNumber)
            .NotEmpty().WithMessage("Sale number is required.")
            .Length(1, 50).WithMessage("Sale number must be between 1 and 50 characters.");

        RuleFor(sale => sale.Customer)
            .NotEmpty().WithMessage("Customer information is required.")
            .Length(1, 200).WithMessage("Customer information must be between 1 and 200 characters.");

        RuleFor(sale => sale.Branch)
            .NotEmpty().WithMessage("Branch information is required.")
            .Length(1, 100).WithMessage("Branch information must be between 1 and 100 characters.");

        RuleFor(sale => sale.SaleDate)
            .NotEmpty().WithMessage("Sale date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Sale date cannot be in the future.");

        RuleFor(sale => sale.TotalAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Total amount must be zero or positive.");

        RuleFor(sale => sale.Status)
            .NotEqual(SaleStatus.Unknown).WithMessage("Sale status cannot be Unknown.");

        RuleFor(sale => sale.Items)
            .NotEmpty().WithMessage("Sale must contain at least one item.")
            .Must(items => items.All(item => item.Quantity <= 20))
            .WithMessage("No item can have more than 20 units.")
            .Must(items => items.All(item => item.Quantity >= 1))
            .WithMessage("All items must have at least 1 unit.");

        RuleForEach(sale => sale.Items)
            .SetValidator(new SaleItemValidator());
    }
}