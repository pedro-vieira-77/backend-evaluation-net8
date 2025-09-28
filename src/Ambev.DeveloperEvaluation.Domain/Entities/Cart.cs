using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Validation;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents a shopping cart in the system.
/// This entity follows domain-driven design principles and includes business rules validation.
/// </summary>
public class Cart : BaseEntity
{
    /// <summary>
    /// Gets the user ID who owns this cart.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets the date when the cart was created or last modified.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Gets the collection of products in this cart.
    /// </summary>
    public ICollection<CartItem> Products { get; set; } = new List<CartItem>();

    /// <summary>
    /// Gets the timestamp when this cart was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets the timestamp when this cart was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Validates the cart entity using the CartValidator.
    /// </summary>
    /// <returns>A ValidationResultDetail containing any validation errors</returns>
    public ValidationResultDetail Validate()
    {
        var validator = new CartValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }
}

/// <summary>
/// Represents a product item within a cart.
/// </summary>
public class CartItem : BaseEntity
{
    /// <summary>
    /// Gets the product ID.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Gets the quantity of this product in the cart.
    /// Must be greater than zero.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Gets the cart ID that this item belongs to.
    /// </summary>
    public Guid CartId { get; set; }

    /// <summary>
    /// Navigation property to the cart.
    /// </summary>
    public Cart Cart { get; set; } = null!;

    /// <summary>
    /// Navigation property to the product.
    /// </summary>
    public Product Product { get; set; } = null!;

    /// <summary>
    /// Gets the timestamp when this cart item was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets the timestamp when this cart item was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}