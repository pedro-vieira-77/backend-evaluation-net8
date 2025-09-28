namespace Ambev.DeveloperEvaluation.Application.Carts.GetCarts;

/// <summary>
/// Response model for GetCarts operation
/// </summary>
public class GetCartsResult
{
    /// <summary>
    /// The unique identifier of the cart
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The user ID who owns this cart
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// The date when the cart was created
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// The collection of products in this cart
    /// </summary>
    public List<GetCartsItemResult> Products { get; set; } = new();
}

/// <summary>
/// Response model for cart items in the list
/// </summary>
public class GetCartsItemResult
{
    /// <summary>
    /// The product ID
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// The quantity of this product in the cart
    /// </summary>
    public int Quantity { get; set; }
}