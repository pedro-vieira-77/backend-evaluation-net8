using MediatR;
using Ambev.DeveloperEvaluation.Common.Models;

namespace Ambev.DeveloperEvaluation.Application.Carts.GetCarts;

/// <summary>
/// Query for getting a paginated list of carts
/// </summary>
public class GetCartsQuery : IRequest<PaginatedList<GetCartsResult>>
{
    /// <summary>
    /// Gets the page number (1-based)
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Gets the number of items per page
    /// </summary>
    public int Size { get; set; } = 10;

    /// <summary>
    /// Gets the ordering criteria (e.g., "id desc, userId asc")
    /// </summary>
    public string? OrderBy { get; set; }
}