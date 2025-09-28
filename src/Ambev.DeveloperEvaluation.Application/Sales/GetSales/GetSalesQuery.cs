using Ambev.DeveloperEvaluation.Common.Validation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSales;

/// <summary>
/// Query for retrieving a paginated list of sales with filtering and ordering support.
/// </summary>
/// <remarks>
/// This query supports pagination, filtering, and ordering as specified in the API documentation.
/// It implements <see cref="IRequest{TResponse}"/> to initiate the request
/// that returns a <see cref="GetSalesResult"/>.
/// </remarks>
public class GetSalesQuery : IRequest<GetSalesResult>
{
    /// <summary>
    /// Gets or sets the page number for pagination (default: 1).
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Gets or sets the number of items per page (default: 10).
    /// </summary>
    public int Size { get; set; } = 10;

    /// <summary>
    /// Gets or sets the ordering criteria (e.g., "saleDate desc, customer asc").
    /// </summary>
    public string? OrderBy { get; set; }

    public ValidationResultDetail Validate()
    {
        var validator = new GetSalesQueryValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }
}