using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Products.GetProduct;

/// <summary>
/// Query for getting a product by ID
/// </summary>
public record GetProductQuery(Guid Id) : IRequest<GetProductResult>;