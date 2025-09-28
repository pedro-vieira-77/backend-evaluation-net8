using Ambev.DeveloperEvaluation.Common.Validation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSale;

/// <summary>
/// Query for retrieving a specific sale by its identifier.
/// </summary>
/// <remarks>
/// This query is used to fetch a sale and its items from the database.
/// It implements <see cref="IRequest{TResponse}"/> to initiate the request
/// that returns a <see cref="GetSaleResult"/>.
/// </remarks>
public class GetSaleQuery : IRequest<GetSaleResult>
{
    /// <summary>
    /// Gets or sets the unique identifier of the sale to retrieve.
    /// </summary>
    public Guid Id { get; set; }

    public ValidationResultDetail Validate()
    {
        var validator = new GetSaleQueryValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }
}