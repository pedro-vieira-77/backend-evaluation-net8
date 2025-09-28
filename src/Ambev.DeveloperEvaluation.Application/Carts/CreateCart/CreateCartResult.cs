namespace Ambev.DeveloperEvaluation.Application.Carts.CreateCart;

/// <summary>
/// Response model for CreateCart operation
/// </summary>
public class CreateCartResult
{
    /// <summary>
    /// The unique identifier of the created cart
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
    public List<CreateCartItemResult> Products { get; set; } = new();
}

/// <summary>
/// Response model for cart items
/// </summary>
public class CreateCartItemResult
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