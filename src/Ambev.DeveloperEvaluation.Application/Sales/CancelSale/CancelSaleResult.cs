namespace Ambev.DeveloperEvaluation.Application.Sales.CancelSale;

/// <summary>
/// Represents the response returned after successfully cancelling a sale.
/// </summary>
/// <remarks>
/// This response contains the unique identifier of the cancelled sale
/// and indicates whether the operation was successful.
/// </remarks>
public class CancelSaleResult
{
    /// <summary>
    /// Gets or sets the unique identifier of the cancelled sale.
    /// </summary>
    /// <value>A GUID that uniquely identifies the cancelled sale in the system.</value>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the cancellation was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets a message describing the result of the operation.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}