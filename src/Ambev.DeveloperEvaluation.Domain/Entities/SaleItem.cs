using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Validation;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents an item within a sale, containing product information and business rules.
/// This entity follows domain-driven design principles and includes quantity-based discount rules.
/// </summary>
public class SaleItem : BaseEntity
{
    /// <summary>
    /// Gets or sets the product identifier.
    /// Represents the external product ID using the External Identities pattern.
    /// </summary>
    public string ProductId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the product name.
    /// Denormalized description for the External Identities pattern.
    /// </summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the quantity of the product sold.
    /// Must be between 1 and 20 items per business rules.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the unit price of the product.
    /// The price per individual item before discounts.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Gets or sets the discount applied to this item.
    /// Calculated based on quantity business rules.
    /// </summary>
    public decimal Discount { get; set; }

    /// <summary>
    /// Gets or sets the total amount for this item.
    /// Calculated as (UnitPrice * Quantity) - Discount.
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Gets or sets the sale this item belongs to.
    /// Navigation property for the parent sale.
    /// </summary>
    public virtual Sale? Sale { get; set; }

    /// <summary>
    /// Gets or sets the ID of the sale this item belongs to.
    /// Foreign key for the parent sale.
    /// </summary>
    public Guid SaleId { get; set; }

    /// <summary>
    /// Initializes a new instance of the SaleItem class.
    /// </summary>
    public SaleItem()
    {
        // Default constructor
    }

    /// <summary>
    /// Performs validation of the sale item entity using the SaleItemValidator rules.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationResultDetail"/> containing:
    /// - IsValid: Indicates whether all validation rules passed
    /// - Errors: Collection of validation errors if any rules failed
    /// </returns>
    /// <remarks>
    /// The validation includes checking:
    /// <list type="bullet">
    /// <item>Product ID is not empty</item>
    /// <item>Product name is provided</item>
    /// <item>Quantity is within valid range (1-20)</item>
    /// <item>Unit price is positive</item>
    /// <item>Total amount calculation is correct</item>
    /// </list>
    /// </remarks>
    public ValidationResultDetail Validate()
    {
        var validator = new SaleItemValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }

    /// <summary>
    /// Applies business rules for quantity-based discounts and calculates the total amount.
    /// Business Rules:
    /// - 4-9 items: 10% discount
    /// - 10-20 items: 20% discount
    /// - Maximum 20 items per product
    /// - No discount for less than 4 items
    /// </summary>
    public void ApplyBusinessRules()
    {
        // Validate quantity limits
        if (Quantity > 20)
            throw new InvalidOperationException("Cannot sell more than 20 identical items");

        if (Quantity < 1)
            throw new InvalidOperationException("Quantity must be at least 1");

        // Calculate discount based on quantity
        decimal discountPercentage = Quantity switch
        {
            >= 10 and <= 20 => 0.20m, // 20% discount
            >= 4 and < 10 => 0.10m,   // 10% discount
            _ => 0m                    // No discount for less than 4 items
        };

        // Calculate amounts
        var subtotal = UnitPrice * Quantity;
        Discount = subtotal * discountPercentage;
        TotalAmount = subtotal - Discount;
    }

    /// <summary>
    /// Updates the quantity and recalculates discount and total.
    /// </summary>
    /// <param name="newQuantity">The new quantity value</param>
    public void UpdateQuantity(int newQuantity)
    {
        Quantity = newQuantity;
        ApplyBusinessRules();
    }

    /// <summary>
    /// Updates the unit price and recalculates discount and total.
    /// </summary>
    /// <param name="newUnitPrice">The new unit price value</param>
    public void UpdateUnitPrice(decimal newUnitPrice)
    {
        UnitPrice = newUnitPrice;
        ApplyBusinessRules();
    }
}