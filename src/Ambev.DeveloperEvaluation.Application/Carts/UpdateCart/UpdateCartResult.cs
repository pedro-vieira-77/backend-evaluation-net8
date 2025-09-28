namespace Ambev.DeveloperEvaluation.Application.Carts.UpdateCart;

/// <summary>
/// Response model for UpdateCart operation
/// </summary>
public class UpdateCartResult
{
    /// <summary>
    /// The unique identifier of the updated cart
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The user ID who owns this cart
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// The date when the cart was updated
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// The collection of products in this cart
    /// </summary>
    public List<UpdateCartItemResult> Products { get; set; } = new();
}

/// <summary>
/// Response model for cart items
/// </summary>
public class UpdateCartItemResult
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