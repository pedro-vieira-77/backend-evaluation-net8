namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.UpdateProduct;

/// <summary>
/// Request model for updating a product
/// </summary>
public class UpdateProductRequest
{
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public ProductRatingRequest Rating { get; set; } = new();
}

/// <summary>
/// Rating information for product update request
/// </summary>
public class ProductRatingRequest
{
    public decimal Rate { get; set; }
    public int Count { get; set; }
}

/// <summary>
/// Response model for product update
/// </summary>
public class UpdateProductResponse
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
/// Rating information for product update response
/// </summary>
public class ProductRatingResponse
{
    public decimal Rate { get; set; }
    public int Count { get; set; }
}