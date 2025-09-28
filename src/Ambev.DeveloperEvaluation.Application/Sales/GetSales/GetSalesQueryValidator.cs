using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSales;

/// <summary>
/// Validator for GetSalesQuery that defines validation rules for sales list retrieval.
/// </summary>
public class GetSalesQueryValidator : AbstractValidator<GetSalesQuery>
{
    /// <summary>
    /// Initializes a new instance of the GetSalesQueryValidator with defined validation rules.
    /// </summary>
    /// <remarks>
    /// Validation rules include:
    /// - Page: Must be greater than 0
    /// - Size: Must be between 1 and 100
    /// </remarks>
    public GetSalesQueryValidator()
    {
        RuleFor(query => query.Page)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than 0.");

        RuleFor(query => query.Size)
            .GreaterThan(0)
            .WithMessage("Page size must be greater than 0.")
            .LessThanOrEqualTo(100)
            .WithMessage("Page size cannot exceed 100.");
    }
}