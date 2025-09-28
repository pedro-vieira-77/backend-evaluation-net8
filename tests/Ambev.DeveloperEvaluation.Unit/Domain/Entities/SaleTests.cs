using System;
using System.Linq;
using Xunit;
using FluentAssertions;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Unit.Domain.TestData;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Contains unit tests for the <see cref="Sale"/> entity.
/// </summary>
public class SaleTests
{
    /// <summary>
    /// Tests that a new Sale instance is created with default values.
    /// </summary>
    [Fact(DisplayName = "Should create Sale with default values")]
    public void Constructor_ShouldCreateSaleWithDefaultValues()
    {
        // Act
        var sale = new Sale();

        // Assert
        sale.Id.Should().Be(Guid.Empty); // BaseEntity doesn't auto-generate ID
        sale.SaleNumber.Should().BeEmpty();
        sale.Customer.Should().BeEmpty();
        sale.Branch.Should().BeEmpty();
        sale.TotalAmount.Should().Be(0);
        sale.Status.Should().Be(SaleStatus.Active);
        sale.Items.Should().NotBeNull();
        sale.Items.Should().BeEmpty();
    }

    /// <summary>
    /// Tests that Cancel method updates status and timestamp.
    /// </summary>
    [Fact(DisplayName = "Cancel should update status to Cancelled and update timestamp")]
    public void Cancel_ShouldUpdateStatusAndTimestamp()
    {
        // Arrange
        var sale = new Sale();
        var originalUpdateTime = sale.UpdatedAt;

        // Act
        sale.Cancel();

        // Assert
        sale.Status.Should().Be(SaleStatus.Cancelled);
        sale.UpdatedAt.Should().BeAfter(originalUpdateTime ?? DateTime.MinValue);
    }

    /// <summary>
    /// Tests that Activate method updates status and timestamp.
    /// </summary>
    [Fact(DisplayName = "Activate should update status to Active and update timestamp")]
    public void Activate_ShouldUpdateStatusAndTimestamp()
    {
        // Arrange
        var sale = new Sale { Status = SaleStatus.Cancelled };
        var originalUpdateTime = sale.UpdatedAt;

        // Act
        sale.Activate();

        // Assert
        sale.Status.Should().Be(SaleStatus.Active);
        sale.UpdatedAt.Should().BeAfter(originalUpdateTime ?? DateTime.MinValue);
    }

    /// <summary>
    /// Tests that CalculateTotal method calculates correct total amount.
    /// </summary>
    [Fact(DisplayName = "CalculateTotal should calculate correct total amount")]
    public void CalculateTotal_ShouldCalculateCorrectTotalAmount()
    {
        // Arrange
        var sale = new Sale();
        var item1 = new SaleItem
        {
            ProductName = "Product 1",
            UnitPrice = 10.00m,
            Quantity = 2,
            Discount = 0,
            TotalAmount = 20.00m
        };
        var item2 = new SaleItem
        {
            ProductName = "Product 2",
            UnitPrice = 15.00m,
            Quantity = 1,
            Discount = 0,
            TotalAmount = 15.00m
        };

        sale.Items.Add(item1);
        sale.Items.Add(item2);

        var originalUpdateTime = sale.UpdatedAt;

        // Act
        sale.CalculateTotal();

        // Assert
        sale.TotalAmount.Should().Be(35.00m);
        sale.UpdatedAt.Should().BeAfter(originalUpdateTime ?? DateTime.MinValue);
    }

    /// <summary>
    /// Tests that AddItem method adds item and recalculates total.
    /// </summary>
    [Fact(DisplayName = "AddItem should add item and recalculate total")]
    public void AddItem_ShouldAddItemAndRecalculateTotal()
    {
        // Arrange
        var sale = new Sale();
        var item = DomainTestData.GenerateValidSaleItem();

        // Act
        sale.AddItem(item);

        // Assert
        sale.Items.Should().Contain(item);
        item.Sale.Should().Be(sale);
        sale.TotalAmount.Should().BeGreaterThan(0);
    }

    /// <summary>
    /// Tests that AddItem throws ArgumentNullException when item is null.
    /// </summary>
    [Fact(DisplayName = "AddItem should throw ArgumentNullException when item is null")]
    public void AddItem_NullItem_ShouldThrowArgumentNullException()
    {
        // Arrange
        var sale = new Sale();

        // Act & Assert
        FluentActions
            .Invoking(() => sale.AddItem(null!))
            .Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("item");
    }

    /// <summary>
    /// Tests that RemoveItem method removes item and recalculates total.
    /// </summary>
    [Fact(DisplayName = "RemoveItem should remove item and recalculate total")]
    public void RemoveItem_ShouldRemoveItemAndRecalculateTotal()
    {
        // Arrange
        var sale = new Sale();
        var item1 = new SaleItem
        {
            ProductName = "Product 1",
            UnitPrice = 10.00m,
            Quantity = 2,
            Discount = 0,
            TotalAmount = 20.00m
        };
        var item2 = new SaleItem
        {
            ProductName = "Product 2",
            UnitPrice = 15.00m,
            Quantity = 1,
            Discount = 0,
            TotalAmount = 15.00m
        };

        sale.Items.Add(item1);
        sale.Items.Add(item2);
        sale.CalculateTotal();

        var originalTotal = sale.TotalAmount;

        // Act
        sale.RemoveItem(item1);

        // Assert
        sale.Items.Should().NotContain(item1);
        sale.Items.Should().Contain(item2);
        sale.TotalAmount.Should().Be(15.00m);
        sale.TotalAmount.Should().BeLessThan(originalTotal);
    }

    /// <summary>
    /// Tests that RemoveItem throws ArgumentNullException when item is null.
    /// </summary>
    [Fact(DisplayName = "RemoveItem should throw ArgumentNullException when item is null")]
    public void RemoveItem_NullItem_ShouldThrowArgumentNullException()
    {
        // Arrange
        var sale = new Sale();

        // Act & Assert
        FluentActions
            .Invoking(() => sale.RemoveItem(null!))
            .Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("item");
    }

    /// <summary>
    /// Tests that CalculateTotal works correctly with empty items list.
    /// </summary>
    [Fact(DisplayName = "CalculateTotal should return zero when no items")]
    public void CalculateTotal_NoItems_ShouldReturnZero()
    {
        // Arrange
        var sale = new Sale();

        // Act
        sale.CalculateTotal();

        // Assert
        sale.TotalAmount.Should().Be(0);
    }

    /// <summary>
    /// Tests that Sale validation works correctly.
    /// </summary>
    [Fact(DisplayName = "Validate should return valid result when sale is valid")]
    public void Validate_ValidSale_ShouldReturnValidResult()
    {
        // Arrange - Use complete valid sale with items from DomainTestData
        var sale = DomainTestData.GenerateSaleWithItems(1);

        // Act
        var result = sale.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }
}