namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCarts;

/// <summary>
/// Response model for getting carts list
/// </summary>
public class GetCartsResponse
{
    public List<CartDto> Data { get; set; } = new();
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
}

/// <summary>
/// Cart data transfer object
/// </summary>
public class CartDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime Date { get; set; }
    public List<CartItemDto> Products { get; set; } = new();
}

/// <summary>
/// Cart item model
/// </summary>
public class CartItemDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}