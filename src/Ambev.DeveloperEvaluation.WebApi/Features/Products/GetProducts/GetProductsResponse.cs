namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.GetProducts;

/// <summary>
/// Response model for getting products list
/// </summary>
public class GetProductsResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public ProductRatingResponse Rating { get; set; } = new();
}

/// <summary>
/// Rating information for products response
/// </summary>
public class ProductRatingResponse
{
    public decimal Rate { get; set; }
    public int Count { get; set; }
}