using MediatR;
using Ambev.DeveloperEvaluation.Common.Models;
using Ambev.DeveloperEvaluation.Application.Products.GetProducts;

namespace Ambev.DeveloperEvaluation.Application.Products.GetProductsByCategory;

/// <summary>
/// Query for getting products by category
/// </summary>
public class GetProductsByCategoryQuery : IRequest<PaginatedList<GetProductsResult>>
{
    /// <summary>
    /// Gets the category name
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Gets the page number (1-based)
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Gets the number of items per page
    /// </summary>
    public int Size { get; set; } = 10;

    /// <summary>
    /// Gets the ordering criteria (e.g., "price desc, title asc")
    /// </summary>
    public string? OrderBy { get; set; }
}