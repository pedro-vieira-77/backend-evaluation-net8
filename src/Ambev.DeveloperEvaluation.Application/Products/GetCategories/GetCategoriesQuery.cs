using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Products.GetCategories;

/// <summary>
/// Query for getting all product categories
/// </summary>
public record GetCategoriesQuery : IRequest<IEnumerable<string>>;