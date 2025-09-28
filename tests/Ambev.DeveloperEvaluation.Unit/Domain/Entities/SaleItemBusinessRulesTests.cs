using System;
using Xunit;
using FluentAssertions;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Validation;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Contains unit tests for SaleItem business rules as documented in README.md.
/// Tests cover discount rules, quantity limits, and total amount calculations.
/// 
/// Business Rules Tested:
/// - Purchases above 4 identical items have a 10% discount
/// - Purchases between 10 and 20 identical items have a 20% discount  
/// - It's not possible to sell above 20 identical items
/// - Purchases below 4 items cannot have a discount
/// </summary>
public class SaleItemBusinessRulesTests
{
    private readonly SaleItemValidator _validator;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaleItemBusinessRulesTests"/> class.
    /// </summary>
    public SaleItemBusinessRulesTests()
    {
        _validator = new SaleItemValidator();
    }

    #region No Discount Tests (Less than 4 items)

    /// <summary>
    /// Tests that items with quantity 1 should not have any discount.
    /// Business Rule: Purchases below 4 items cannot have a discount.
    /// </summary>
    [Fact(DisplayName = "Quantity 1 should have no discount (0%)")]
    public void Given_Quantity1_When_Validating_Then_ShouldHaveNoDiscount()
    {
        // Arrange
        var unitPrice = 100.00m;
        var quantity = 1;
        var expectedDiscount = 0m;
        var expectedTotal = unitPrice * quantity - expectedDiscount;

        var saleItem = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = "PROD-001",
            ProductName = "Test Product",
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = expectedDiscount,
            TotalAmount = expectedTotal
        };

        // Act
        var result = _validator.Validate(saleItem);

        // Assert
        result.IsValid.Should().BeTrue("1 item should be valid with no discount");
        saleItem.Discount.Should().Be(expectedDiscount, "1 item should have 0% discount");
        saleItem.TotalAmount.Should().Be(expectedTotal, "total should equal unit price for 1 item");
    }

    /// <summary>
    /// Tests that items with quantity 2 should not have any discount.
    /// Business Rule: Purchases below 4 items cannot have a discount.
    /// </summary>
    [Fact(DisplayName = "Quantity 2 should have no discount (0%)")]
    public void Given_Quantity2_When_Validating_Then_ShouldHaveNoDiscount()
    {
        // Arrange
        var unitPrice = 50.00m;
        var quantity = 2;
        var expectedDiscount = 0m;
        var expectedTotal = unitPrice * quantity - expectedDiscount;

        var saleItem = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = "PROD-002",
            ProductName = "Test Product",
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = expectedDiscount,
            TotalAmount = expectedTotal
        };

        // Act
        var result = _validator.Validate(saleItem);

        // Assert
        result.IsValid.Should().BeTrue("2 items should be valid with no discount");
        saleItem.Discount.Should().Be(expectedDiscount, "2 items should have 0% discount");
        saleItem.TotalAmount.Should().Be(expectedTotal, "total should be unit price × 2");
    }

    /// <summary>
    /// Tests that items with quantity 3 should not have any discount.
    /// Business Rule: Purchases below 4 items cannot have a discount.
    /// </summary>
    [Fact(DisplayName = "Quantity 3 should have no discount (0%)")]
    public void Given_Quantity3_When_Validating_Then_ShouldHaveNoDiscount()
    {
        // Arrange
        var unitPrice = 33.33m;
        var quantity = 3;
        var expectedDiscount = 0m;
        var expectedTotal = unitPrice * quantity - expectedDiscount;

        var saleItem = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = "PROD-003",
            ProductName = "Test Product",
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = expectedDiscount,
            TotalAmount = expectedTotal
        };

        // Act
        var result = _validator.Validate(saleItem);

        // Assert
        result.IsValid.Should().BeTrue("3 items should be valid with no discount");
        saleItem.Discount.Should().Be(expectedDiscount, "3 items should have 0% discount");
        saleItem.TotalAmount.Should().Be(expectedTotal, "total should be unit price × 3");
    }

    /// <summary>
    /// Tests that applying discount to items with quantity less than 4 should fail validation.
    /// Business Rule: Purchases below 4 items cannot have a discount.
    /// </summary>
    [Theory(DisplayName = "Quantity below 4 with discount should fail validation")]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Given_QuantityBelow4WithDiscount_When_Validating_Then_ShouldFail(int quantity)
    {
        // Arrange
        var unitPrice = 100.00m;
        var subtotal = unitPrice * quantity;
        var invalidDiscount = subtotal * 0.10m; // Invalid 10% discount for <4 items

        var saleItem = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = "PROD-004",
            ProductName = "Test Product",
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = invalidDiscount,
            TotalAmount = subtotal - invalidDiscount
        };

        // Act
        var result = _validator.Validate(saleItem);

        // Assert
        result.IsValid.Should().BeFalse($"quantity {quantity} with discount should be invalid");
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("business rules"));
    }

    #endregion

    #region 10% Discount Tests (4-9 items)

    /// <summary>
    /// Tests that items with quantity 4 should have 10% discount.
    /// Business Rule: Purchases above 4 identical items have a 10% discount.
    /// </summary>
    [Fact(DisplayName = "Quantity 4 should have 10% discount")]
    public void Given_Quantity4_When_Validating_Then_ShouldHave10PercentDiscount()
    {
        // Arrange
        var unitPrice = 100.00m;
        var quantity = 4;
        var subtotal = unitPrice * quantity;
        var expectedDiscount = subtotal * 0.10m; // 10%
        var expectedTotal = subtotal - expectedDiscount;

        var saleItem = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = "PROD-005",
            ProductName = "Test Product",
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = expectedDiscount,
            TotalAmount = expectedTotal
        };

        // Act
        var result = _validator.Validate(saleItem);

        // Assert
        result.IsValid.Should().BeTrue("4 items with 10% discount should be valid");
        saleItem.Discount.Should().Be(expectedDiscount, "4 items should have 10% discount");
        saleItem.TotalAmount.Should().Be(expectedTotal, "total should be subtotal - 10% discount");
    }

    /// <summary>
    /// Tests various quantities in the 4-9 range all receive 10% discount.
    /// Business Rule: Purchases above 4 identical items have a 10% discount.
    /// </summary>
    [Theory(DisplayName = "Quantities 4-9 should have 10% discount")]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    public void Given_Quantity4To9_When_Validating_Then_ShouldHave10PercentDiscount(int quantity)
    {
        // Arrange
        var unitPrice = 50.00m;
        var subtotal = unitPrice * quantity;
        var expectedDiscount = subtotal * 0.10m; // 10%
        var expectedTotal = subtotal - expectedDiscount;

        var saleItem = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = "PROD-006",
            ProductName = "Test Product",
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = expectedDiscount,
            TotalAmount = expectedTotal
        };

        // Act
        var result = _validator.Validate(saleItem);

        // Assert
        result.IsValid.Should().BeTrue($"quantity {quantity} with 10% discount should be valid");
        saleItem.Discount.Should().Be(expectedDiscount, $"quantity {quantity} should have 10% discount");
    }

    #endregion

    #region 20% Discount Tests (10-20 items)

    /// <summary>
    /// Tests that items with quantity 10 should have 20% discount.
    /// Business Rule: Purchases between 10 and 20 identical items have a 20% discount.
    /// </summary>
    [Fact(DisplayName = "Quantity 10 should have 20% discount")]
    public void Given_Quantity10_When_Validating_Then_ShouldHave20PercentDiscount()
    {
        // Arrange
        var unitPrice = 100.00m;
        var quantity = 10;
        var subtotal = unitPrice * quantity;
        var expectedDiscount = subtotal * 0.20m; // 20%
        var expectedTotal = subtotal - expectedDiscount;

        var saleItem = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = "PROD-007",
            ProductName = "Test Product",
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = expectedDiscount,
            TotalAmount = expectedTotal
        };

        // Act
        var result = _validator.Validate(saleItem);

        // Assert
        result.IsValid.Should().BeTrue("10 items with 20% discount should be valid");
        saleItem.Discount.Should().Be(expectedDiscount, "10 items should have 20% discount");
        saleItem.TotalAmount.Should().Be(expectedTotal, "total should be subtotal - 20% discount");
    }

    /// <summary>
    /// Tests that items with quantity 20 should have 20% discount.
    /// Business Rule: Purchases between 10 and 20 identical items have a 20% discount.
    /// </summary>
    [Fact(DisplayName = "Quantity 20 should have 20% discount")]
    public void Given_Quantity20_When_Validating_Then_ShouldHave20PercentDiscount()
    {
        // Arrange
        var unitPrice = 25.00m;
        var quantity = 20;
        var subtotal = unitPrice * quantity;
        var expectedDiscount = subtotal * 0.20m; // 20%
        var expectedTotal = subtotal - expectedDiscount;

        var saleItem = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = "PROD-008",
            ProductName = "Test Product",
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = expectedDiscount,
            TotalAmount = expectedTotal
        };

        // Act
        var result = _validator.Validate(saleItem);

        // Assert
        result.IsValid.Should().BeTrue("20 items with 20% discount should be valid");
        saleItem.Discount.Should().Be(expectedDiscount, "20 items should have 20% discount");
        saleItem.TotalAmount.Should().Be(expectedTotal, "total should be subtotal - 20% discount");
    }

    /// <summary>
    /// Tests various quantities in the 10-20 range all receive 20% discount.
    /// Business Rule: Purchases between 10 and 20 identical items have a 20% discount.
    /// </summary>
    [Theory(DisplayName = "Quantities 10-20 should have 20% discount")]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(15)]
    [InlineData(18)]
    [InlineData(20)]
    public void Given_Quantity10To20_When_Validating_Then_ShouldHave20PercentDiscount(int quantity)
    {
        // Arrange
        var unitPrice = 30.00m;
        var subtotal = unitPrice * quantity;
        var expectedDiscount = subtotal * 0.20m; // 20%
        var expectedTotal = subtotal - expectedDiscount;

        var saleItem = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = "PROD-009",
            ProductName = "Test Product",
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = expectedDiscount,
            TotalAmount = expectedTotal
        };

        // Act
        var result = _validator.Validate(saleItem);

        // Assert
        result.IsValid.Should().BeTrue($"quantity {quantity} with 20% discount should be valid");
        saleItem.Discount.Should().Be(expectedDiscount, $"quantity {quantity} should have 20% discount");
    }

    #endregion

    #region Maximum Limit Tests (Above 20 items not allowed)

    /// <summary>
    /// Tests that quantity above 20 should fail validation.
    /// Business Rule: It's not possible to sell above 20 identical items.
    /// </summary>
    [Theory(DisplayName = "Quantities above 20 should be rejected")]
    [InlineData(21)]
    [InlineData(25)]
    [InlineData(30)]
    [InlineData(50)]
    [InlineData(100)]
    public void Given_QuantityAbove20_When_Validating_Then_ShouldBeRejected(int quantity)
    {
        // Arrange
        var unitPrice = 10.00m;
        var subtotal = unitPrice * quantity;

        var saleItem = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = "PROD-010",
            ProductName = "Test Product",
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = 0m, // No discount should be applied
            TotalAmount = subtotal
        };

        // Act
        var result = _validator.Validate(saleItem);

        // Assert
        result.IsValid.Should().BeFalse($"quantity {quantity} should be rejected (max 20 items)");
        result.Errors.Should().NotBeEmpty($"should have validation errors for quantity {quantity}");
    }

    #endregion

    #region Total Amount Calculation Tests

    /// <summary>
    /// Tests that total amount calculation follows the formula: (UnitPrice × Quantity) - Discount
    /// for various scenarios.
    /// </summary>
    [Theory(DisplayName = "Total amount calculation should follow formula: (UnitPrice × Quantity) - Discount")]
    [InlineData(1, 100.00, 0.00)]        // 1 item, no discount
    [InlineData(3, 50.00, 0.00)]         // 3 items, no discount  
    [InlineData(4, 25.00, 10.00)]        // 4 items, 10% discount
    [InlineData(7, 40.00, 28.00)]        // 7 items, 10% discount
    [InlineData(10, 30.00, 60.00)]       // 10 items, 20% discount
    [InlineData(15, 20.00, 60.00)]       // 15 items, 20% discount
    [InlineData(20, 10.00, 40.00)]       // 20 items, 20% discount
    public void Given_VariousScenarios_When_Calculating_Then_TotalShouldFollowFormula(
        int quantity, decimal unitPrice, decimal discount)
    {
        // Arrange
        var expectedTotal = (unitPrice * quantity) - discount;

        var saleItem = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = "PROD-011",
            ProductName = "Test Product",
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = discount,
            TotalAmount = expectedTotal
        };

        // Act
        var result = _validator.Validate(saleItem);

        // Assert
        result.IsValid.Should().BeTrue($"quantity {quantity} scenario should be valid");
        saleItem.TotalAmount.Should().Be(expectedTotal,
            $"total should equal (UnitPrice × Quantity) - Discount = ({unitPrice} × {quantity}) - {discount} = {expectedTotal}");
    }

    /// <summary>
    /// Tests that incorrect total amount calculation should fail validation.
    /// </summary>
    [Fact(DisplayName = "Incorrect total amount calculation should fail validation")]
    public void Given_IncorrectTotalAmount_When_Validating_Then_ShouldFail()
    {
        // Arrange
        var unitPrice = 100.00m;
        var quantity = 5;
        var discount = 50.00m; // 10% of 500
        var incorrectTotal = 400.00m; // Should be 450 (500 - 50)

        var saleItem = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = "PROD-012",
            ProductName = "Test Product",
            Quantity = quantity,
            UnitPrice = unitPrice,
            Discount = discount,
            TotalAmount = incorrectTotal // Intentionally wrong
        };

        // Act
        var result = _validator.Validate(saleItem);

        // Assert
        result.IsValid.Should().BeFalse("incorrect total calculation should be invalid");
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("Total amount calculation"));
    }

    #endregion
}