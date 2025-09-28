namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCart;

/// <summary>
/// Response model for getting a single cart
/// </summary>
public class GetCartResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime Date { get; set; }
    public List<CartItemDto> Products { get; set; } = new();
}

/// <summary>
/// Cart item model for responses
/// </summary>
public class CartItemDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}