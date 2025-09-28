namespace Ambev.DeveloperEvaluation.WebApi.Features.Products;

/// <summary>
/// Common rating request model for products
/// </summary>
public class ProductRatingRequest
{
    public decimal Rate { get; set; }
    public int Count { get; set; }
}

/// <summary>
/// Common rating response model for products
/// </summary>
public class ProductRatingResponse
{
    public decimal Rate { get; set; }
    public int Count { get; set; }
}