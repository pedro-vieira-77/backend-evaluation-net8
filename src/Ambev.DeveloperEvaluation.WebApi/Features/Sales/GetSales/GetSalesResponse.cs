using Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSale;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSales;

/// <summary>
/// API response for paginated sales list retrieval.
/// </summary>
public class GetSalesResponse
{
    /// <summary>
    /// Gets or sets the list of sales for the current page.
    /// </summary>
    public List<GetSaleResponse> Data { get; set; } = [];

    /// <summary>
    /// Gets or sets the total number of sales in the system.
    /// </summary>
    public int TotalItems { get; set; }

    /// <summary>
    /// Gets or sets the current page number.
    /// </summary>
    public int CurrentPage { get; set; }

    /// <summary>
    /// Gets or sets the total number of pages.
    /// </summary>
    public int TotalPages { get; set; }
}