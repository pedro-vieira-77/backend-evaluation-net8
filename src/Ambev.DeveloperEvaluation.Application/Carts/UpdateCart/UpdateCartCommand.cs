using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Carts.UpdateCart;

/// <summary>
/// Command for updating an existing cart
/// </summary>
public class UpdateCartCommand : IRequest<UpdateCartResult>
{
    /// <summary>
    /// Gets or sets the ID of the cart to update.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets the user ID who owns this cart.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets the date when the cart was updated.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Gets the collection of products in this cart.
    /// </summary>
    public List<UpdateCartItemRequest> Products { get; set; } = new();
}

/// <summary>
/// Request model for cart items
/// </summary>
public class UpdateCartItemRequest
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