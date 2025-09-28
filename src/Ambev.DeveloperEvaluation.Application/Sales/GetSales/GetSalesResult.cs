using Ambev.DeveloperEvaluation.Application.Sales.GetSale;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSales;

/// <summary>
/// Represents the response returned when retrieving a paginated list of sales.
/// </summary>
/// <remarks>
/// This response contains a list of sales with pagination information,
/// following the API documentation standards.
/// </remarks>
public class GetSalesResult
{
    /// <summary>
    /// Gets or sets the list of sales for the current page.
    /// </summary>
    public List<GetSaleResult> Data { get; set; } = [];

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