using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.CreateSale;

/// <summary>
/// Validator for CreateSaleRequest that defines validation rules for sale creation requests.
/// </summary>
public class CreateSaleRequestValidator : AbstractValidator<CreateSaleRequest>
{
    /// <summary>
    /// Initializes a new instance of the CreateSaleRequestValidator with defined validation rules.
    /// </summary>
    /// <remarks>
    /// Validation rules include:
    /// - SaleNumber: Required, must be unique, maximum 50 characters
    /// - Customer: Required, maximum 200 characters  
    /// - Branch: Required, maximum 100 characters
    /// - Items: Must contain at least 1 item, maximum 20 items
    /// - SaleDate: Cannot be in the future
    /// </remarks>
    public CreateSaleRequestValidator()
    {
        RuleFor(request => request.SaleNumber)
            .NotEmpty()
            .WithMessage("Sale number is required.")
            .MaximumLength(50)
            .WithMessage("Sale number cannot exceed 50 characters.");

        RuleFor(request => request.Customer)
            .NotEmpty()
            .WithMessage("Customer is required.")
            .MaximumLength(200)
            .WithMessage("Customer cannot exceed 200 characters.");

        RuleFor(request => request.Branch)
            .NotEmpty()
            .WithMessage("Branch is required.")
            .MaximumLength(100)
            .WithMessage("Branch cannot exceed 100 characters.");

        RuleFor(request => request.SaleDate)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Sale date cannot be in the future.");

        RuleFor(request => request.Items)
            .NotEmpty()
            .WithMessage("Sale must contain at least one item.")
            .Must(items => items.Count <= 20)
            .WithMessage("Sale cannot contain more than 20 items.");

        RuleForEach(request => request.Items)
            .SetValidator(new CreateSaleItemRequestValidator());
    }
}

/// <summary>
/// Validator for CreateSaleItemRequest that defines validation rules for sale items.
/// </summary>
public class CreateSaleItemRequestValidator : AbstractValidator<CreateSaleItemRequest>
{
    /// <summary>
    /// Initializes a new instance of the CreateSaleItemRequestValidator with defined validation rules.
    /// </summary>
    public CreateSaleItemRequestValidator()
    {
        RuleFor(item => item.ProductId)
            .NotEmpty()
            .WithMessage("Product ID is required.")
            .MaximumLength(50)
            .WithMessage("Product ID cannot exceed 50 characters.");

        RuleFor(item => item.ProductName)
            .NotEmpty()
            .WithMessage("Product name is required.")
            .MaximumLength(200)
            .WithMessage("Product name cannot exceed 200 characters.");

        RuleFor(item => item.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0.")
            .LessThanOrEqualTo(20)
            .WithMessage("Quantity cannot exceed 20.");

        RuleFor(item => item.UnitPrice)
            .GreaterThan(0)
            .WithMessage("Unit price must be greater than 0.");
    }
}