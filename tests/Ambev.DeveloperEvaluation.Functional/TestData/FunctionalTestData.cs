using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Bogus;

namespace Ambev.DeveloperEvaluation.Functional.TestData;

/// <summary>
/// Provides faker instances and helper methods for generating test data in functional tests.
/// </summary>
public static class FunctionalTestData
{
    /// <summary>
    /// Faker for generating CreateUserCommand instances.
    /// </summary>
    public static readonly Faker<CreateUserCommand> CreateUserCommandFaker = new Faker<CreateUserCommand>()
        .RuleFor(u => u.Username, f => f.Internet.UserName())
        .RuleFor(u => u.Email, f => f.Internet.Email())
        .RuleFor(u => u.Phone, f => "+5511999999999") // Valid Brazilian phone format
        .RuleFor(u => u.Password, f => "Password123!") // Meets all password requirements
        .RuleFor(u => u.Role, f => UserRole.Customer)
        .RuleFor(u => u.Status, f => UserStatus.Active);

    /// <summary>
    /// Faker for generating CreateProductCommand instances.
    /// </summary>
    public static readonly Faker<CreateProductCommand> CreateProductCommandFaker = new Faker<CreateProductCommand>()
        .RuleFor(p => p.Title, f => f.Commerce.ProductName())
        .RuleFor(p => p.Price, f => f.Random.Decimal(1, 1000))
        .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
        .RuleFor(p => p.Category, f => f.Commerce.Categories(1).First())
        .RuleFor(p => p.Image, f => f.Image.PicsumUrl());

    /// <summary>
    /// Faker for generating CreateSaleCommand instances.
    /// </summary>
    public static readonly Faker<CreateSaleCommand> CreateSaleCommandFaker = new Faker<CreateSaleCommand>()
        .RuleFor(s => s.SaleNumber, f => $"SALE-{f.Random.AlphaNumeric(6)}")
        .RuleFor(s => s.SaleDate, f => DateTime.UtcNow)
        .RuleFor(s => s.Customer, f => f.Company.CompanyName())
        .RuleFor(s => s.Branch, f => f.Address.City())
        .RuleFor(s => s.Items, f => new List<CreateSaleItemCommand>());

    /// <summary>
    /// Faker for generating CreateSaleItemCommand instances.
    /// </summary>
    public static readonly Faker<CreateSaleItemCommand> CreateSaleItemCommandFaker = new Faker<CreateSaleItemCommand>()
        .RuleFor(si => si.ProductId, f => f.Random.Guid().ToString())
        .RuleFor(si => si.ProductName, f => f.Commerce.ProductName())
        .RuleFor(si => si.Quantity, f => f.Random.Int(1, 10))
        .RuleFor(si => si.UnitPrice, f => f.Random.Decimal(1, 100));

    #region User Methods

    /// <summary>
    /// Generates a valid CreateUserCommand with randomized data.
    /// </summary>
    /// <returns>A valid CreateUserCommand with randomly generated data.</returns>
    public static CreateUserCommand GenerateValidCreateUserCommand()
    {
        return CreateUserCommandFaker.Generate();
    }

    #endregion

    #region Product Methods

    /// <summary>
    /// Generates a valid CreateProductCommand with randomized data.
    /// </summary>
    /// <returns>A valid CreateProductCommand with randomly generated data.</returns>
    public static CreateProductCommand GenerateValidCreateProductCommand()
    {
        return CreateProductCommandFaker.Generate();
    }

    /// <summary>
    /// Generates a CreateProductCommand with a specific price.
    /// </summary>
    /// <param name="price">The price for the product.</param>
    /// <returns>A CreateProductCommand with the specified price.</returns>
    public static CreateProductCommand GenerateCreateProductCommandWithPrice(decimal price)
    {
        var command = CreateProductCommandFaker.Generate();
        command.Price = price;
        return command;
    }

    #endregion

    #region Sale Methods

    /// <summary>
    /// Generates a valid CreateSaleCommand with randomized data.
    /// </summary>
    /// <returns>A valid CreateSaleCommand with randomly generated data.</returns>
    public static CreateSaleCommand GenerateValidCreateSaleCommand()
    {
        return CreateSaleCommandFaker.Generate();
    }

    /// <summary>
    /// Generates a CreateSaleCommand with specific items.
    /// </summary>
    /// <param name="items">The items for the sale.</param>
    /// <returns>A CreateSaleCommand with the specified items.</returns>
    public static CreateSaleCommand GenerateCreateSaleCommandWithItems(List<CreateSaleItemCommand> items)
    {
        var command = CreateSaleCommandFaker.Generate();
        command.Items = items;
        return command;
    }

    /// <summary>
    /// Generates a CreateSaleCommand with empty SaleNumber for validation testing.
    /// </summary>
    /// <returns>A CreateSaleCommand with empty SaleNumber.</returns>
    public static CreateSaleCommand GenerateCreateSaleCommandWithEmptySaleNumber()
    {
        var command = CreateSaleCommandFaker.Generate();
        command.SaleNumber = string.Empty;
        return command;
    }

    #endregion

    #region SaleItem Methods

    /// <summary>
    /// Generates a valid CreateSaleItemCommand with randomized data.
    /// </summary>
    /// <returns>A valid CreateSaleItemCommand with randomly generated data.</returns>
    public static CreateSaleItemCommand GenerateValidCreateSaleItemCommand()
    {
        return CreateSaleItemCommandFaker.Generate();
    }

    /// <summary>
    /// Generates a CreateSaleItemCommand for a specific product.
    /// </summary>
    /// <param name="productId">The product ID.</param>
    /// <param name="productName">The product name.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <returns>A CreateSaleItemCommand for the specified product.</returns>
    public static CreateSaleItemCommand GenerateCreateSaleItemCommand(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        return new CreateSaleItemCommand
        {
            ProductId = productId.ToString(),
            ProductName = productName,
            Quantity = quantity,
            UnitPrice = unitPrice
        };
    }

    /// <summary>
    /// Generates a CreateSaleItemCommand with quantity over 20 for validation testing.
    /// </summary>
    /// <param name="productId">The product ID.</param>
    /// <param name="productName">The product name.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <returns>A CreateSaleItemCommand with quantity over 20.</returns>
    public static CreateSaleItemCommand GenerateCreateSaleItemCommandWithExcessiveQuantity(Guid productId, string productName, decimal unitPrice)
    {
        return new CreateSaleItemCommand
        {
            ProductId = productId.ToString(),
            ProductName = productName,
            Quantity = 21, // Over the limit
            UnitPrice = unitPrice
        };
    }

    #endregion
}