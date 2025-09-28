using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Carts.CreateCart;

/// <summary>
/// Command for creating a new cart
/// </summary>
public class CreateCartCommand : IRequest<CreateCartResult>
{
    /// <summary>
    /// Gets the user ID who owns this cart.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets the date when the cart was created.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Gets the collection of products in this cart.
    /// </summary>
    public List<CreateCartItemRequest> Products { get; set; } = new();
}

/// <summary>
/// Request model for cart items
/// </summary>
public class CreateCartItemRequest
{
    /// <summary>
    /// Gets the product ID.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Gets the quantity of this product in the cart.
    /// </summary>
    public int Quantity { get; set; }
}