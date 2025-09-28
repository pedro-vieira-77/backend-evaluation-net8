using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain.TestData;

/// <summary>
/// Provides methods for generating test data for Domain entities using the Bogus library.
/// This class centralizes all domain entity test data generation to ensure consistency
/// across test cases and provide both valid and invalid data scenarios.
/// </summary>
public static class DomainTestData
{
    /// <summary>
    /// Configures the Faker to generate valid User entities.
    /// </summary>
    private static readonly Faker<User> validUserFaker = new Faker<User>()
        .RuleFor(u => u.Id, f => f.Random.Guid())
        .RuleFor(u => u.Username, f => f.Internet.UserName())
        .RuleFor(u => u.Email, f => f.Internet.Email())
        .RuleFor(u => u.Phone, f => $"+55{f.Random.Number(11, 99)}{f.Random.Number(100000000, 999999999)}")
        .RuleFor(u => u.Status, f => f.PickRandom<UserStatus>())
        .RuleFor(u => u.Role, f => f.PickRandom<UserRole>())
        .RuleFor(u => u.Password, f => f.Internet.Password());

    /// <summary>
    /// Configures the Faker to generate valid Product entities.
    /// </summary>
    private static readonly Faker<Product> validProductFaker = new Faker<Product>()
        .RuleFor(p => p.Id, f => f.Random.Guid())
        .RuleFor(p => p.Title, f => f.Commerce.ProductName())
        .RuleFor(p => p.Price, f => f.Random.Decimal(1, 1000))
        .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
        .RuleFor(p => p.Category, f => f.Commerce.Categories(1)[0])
        .RuleFor(p => p.Image, f => f.Image.PicsumUrl());

    /// <summary>
    /// Configures the Faker to generate valid Sale entities.
    /// </summary>
    private static readonly Faker<Sale> validSaleFaker = new Faker<Sale>()
        .RuleFor(s => s.Id, f => f.Random.Guid())
        .RuleFor(s => s.SaleNumber, f => f.Random.AlphaNumeric(10).ToUpper())
        .RuleFor(s => s.SaleDate, f => f.Date.Recent(30))
        .RuleFor(s => s.Customer, f => f.Person.FullName)
        .RuleFor(s => s.Branch, f => f.Address.City())
        .RuleFor(s => s.TotalAmount, f => f.Random.Decimal(1, 10000))
        .RuleFor(s => s.Status, f => f.PickRandom(SaleStatus.Active, SaleStatus.Cancelled))
        .RuleFor(s => s.CreatedAt, f => f.Date.Recent(60))
        .RuleFor(s => s.UpdatedAt, f => f.Date.Recent(30));

    /// <summary>
    /// Configures the Faker to generate valid SaleItem entities.
    /// </summary>
    private static readonly Faker<SaleItem> validSaleItemFaker = new Faker<SaleItem>()
        .RuleFor(si => si.Id, f => f.Random.Guid())
        .RuleFor(si => si.ProductId, f => f.Commerce.Ean13())
        .RuleFor(si => si.ProductName, f => f.Commerce.ProductName())
        .RuleFor(si => si.Quantity, f => f.Random.Int(1, 20))
        .RuleFor(si => si.UnitPrice, f => f.Random.Decimal(1, 1000))
        .RuleFor(si => si.Discount, (f, si) => CalculateValidDiscount(si.Quantity, si.UnitPrice))
        .RuleFor(si => si.TotalAmount, (f, si) => (si.UnitPrice * si.Quantity) - si.Discount);

    /// <summary>
    /// Configures the Faker to generate valid Cart entities.
    /// </summary>
    private static readonly Faker<Cart> validCartFaker = new Faker<Cart>()
        .RuleFor(c => c.Id, f => f.Random.Guid())
        .RuleFor(c => c.UserId, f => f.Random.Guid())
        .RuleFor(c => c.Date, f => f.Date.Recent(30));

    /// <summary>
    /// Generates a valid User entity with randomized data.
    /// </summary>
    /// <returns>A valid User entity with randomly generated data.</returns>
    public static User GenerateValidUser()
    {
        return validUserFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid User entities.
    /// </summary>
    /// <param name="count">Number of users to generate</param>
    /// <returns>A list of valid User entities</returns>
    public static List<User> GenerateValidUsers(int count)
    {
        return validUserFaker.Generate(count);
    }

    /// <summary>
    /// Generates a valid Product entity with randomized data.
    /// </summary>
    /// <returns>A valid Product entity with randomly generated data.</returns>
    public static Product GenerateValidProduct()
    {
        return validProductFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid Product entities.
    /// </summary>
    /// <param name="count">Number of products to generate</param>
    /// <returns>A list of valid Product entities</returns>
    public static List<Product> GenerateValidProducts(int count)
    {
        return validProductFaker.Generate(count);
    }

    /// <summary>
    /// Generates a valid Sale entity with randomized data.
    /// </summary>
    /// <returns>A valid Sale entity with randomly generated data.</returns>
    public static Sale GenerateValidSale()
    {
        return validSaleFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid Sale entities.
    /// </summary>
    /// <param name="count">Number of sales to generate</param>
    /// <returns>A list of valid Sale entities</returns>
    public static List<Sale> GenerateValidSales(int count)
    {
        return validSaleFaker.Generate(count);
    }

    /// <summary>
    /// Generates a valid SaleItem entity with randomized data.
    /// </summary>
    /// <returns>A valid SaleItem entity with randomly generated data.</returns>
    public static SaleItem GenerateValidSaleItem()
    {
        return validSaleItemFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid SaleItem entities.
    /// </summary>
    /// <param name="count">Number of sale items to generate</param>
    /// <returns>A list of valid SaleItem entities</returns>
    public static List<SaleItem> GenerateValidSaleItems(int count)
    {
        return validSaleItemFaker.Generate(count);
    }

    /// <summary>
    /// Generates a valid Cart entity with randomized data.
    /// </summary>
    /// <returns>A valid Cart entity with randomly generated data.</returns>
    public static Cart GenerateValidCart()
    {
        return validCartFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid Cart entities.
    /// </summary>
    /// <param name="count">Number of carts to generate</param>
    /// <returns>A list of valid Cart entities</returns>
    public static List<Cart> GenerateValidCarts(int count)
    {
        return validCartFaker.Generate(count);
    }

    /// <summary>
    /// Generates a User with specific status for predictable testing.
    /// </summary>
    /// <param name="status">Specific user status</param>
    /// <returns>A User with the specified status</returns>
    public static User GenerateUserWithStatus(UserStatus status)
    {
        var user = validUserFaker.Generate();
        user.Status = status;
        return user;
    }

    /// <summary>
    /// Generates a Sale with specific items for testing business rules.
    /// </summary>
    /// <param name="itemCount">Number of items to add to the sale</param>
    /// <returns>A Sale with the specified number of items</returns>
    public static Sale GenerateSaleWithItems(int itemCount)
    {
        var sale = validSaleFaker.Generate();
        sale.Items = validSaleItemFaker.Generate(itemCount);

        // Ensure items reference the sale
        foreach (var item in sale.Items)
        {
            item.Sale = sale;
        }

        sale.CalculateTotal();
        return sale;
    }

    /// <summary>
    /// Calculates a valid discount based on business rules.
    /// </summary>
    /// <param name="quantity">Item quantity</param>
    /// <param name="unitPrice">Unit price of the item</param>
    /// <returns>Valid discount amount according to business rules</returns>
    private static decimal CalculateValidDiscount(int quantity, decimal unitPrice)
    {
        var subtotal = unitPrice * quantity;
        var discountPercentage = quantity switch
        {
            >= 10 and <= 20 => 0.20m, // 20% discount
            >= 4 and < 10 => 0.10m,   // 10% discount
            _ => 0m                    // No discount for less than 4 items or more than 20
        };

        return subtotal * discountPercentage;
    }
}