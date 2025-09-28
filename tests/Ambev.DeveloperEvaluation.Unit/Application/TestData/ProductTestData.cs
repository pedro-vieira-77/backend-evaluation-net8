using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Application.TestData;

/// <summary>
/// Provides methods for generating test data for Product operations using the Bogus library.
/// This class centralizes all product test data generation to ensure consistency
/// across test cases and provide both valid and invalid data scenarios.
/// </summary>
public static class ProductTestData
{
    /// <summary>
    /// Configures the Faker to generate valid CreateProductCommand entities.
    /// </summary>
    private static readonly Faker<CreateProductCommand> validCreateProductCommandFaker = new Faker<CreateProductCommand>()
        .RuleFor(p => p.Title, f => f.Commerce.ProductName())
        .RuleFor(p => p.Price, f => f.Random.Decimal(1, 1000))
        .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
        .RuleFor(p => p.Category, f => f.Commerce.Categories(1)[0])
        .RuleFor(p => p.Image, f => f.Image.PicsumUrl())
        .RuleFor(p => p.Rating, f => new ProductRating
        {
            Rate = f.Random.Decimal(0, 5),
            Count = f.Random.Int(0, 1000)
        });

    /// <summary>
    /// Configures the Faker to generate invalid CreateProductCommand entities for testing validation.
    /// </summary>
    private static readonly Faker<CreateProductCommand> invalidCreateProductCommandFaker = new Faker<CreateProductCommand>()
        .RuleFor(p => p.Title, f => f.PickRandom("", new string('a', 201))) // Empty or too long
        .RuleFor(p => p.Price, f => f.PickRandom(0m, -1m, -10.50m)) // Zero or negative
        .RuleFor(p => p.Description, f => f.PickRandom("", new string('a', 1001))) // Empty or too long
        .RuleFor(p => p.Category, f => f.PickRandom("", new string('a', 101))) // Empty or too long
        .RuleFor(p => p.Image, f => f.PickRandom("", " ")) // Empty
        .RuleFor(p => p.Rating, f => f.PickRandom(
            null,
            new ProductRating { Rate = -0.1m, Count = 10 }, // Invalid rate
            new ProductRating { Rate = 5.1m, Count = 10 },  // Invalid rate
            new ProductRating { Rate = 4.5m, Count = -1 }   // Invalid count
        ));

    /// <summary>
    /// Generates a valid CreateProductCommand with randomized data.
    /// </summary>
    /// <returns>A valid CreateProductCommand with randomly generated data.</returns>
    public static CreateProductCommand GenerateValidCreateCommand()
    {
        return validCreateProductCommandFaker.Generate();
    }

    /// <summary>
    /// Generates an invalid CreateProductCommand for testing validation scenarios.
    /// </summary>
    /// <returns>An invalid CreateProductCommand with randomly generated invalid data.</returns>
    public static CreateProductCommand GenerateInvalidCreateCommand()
    {
        return invalidCreateProductCommandFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid CreateProductCommand entities.
    /// </summary>
    /// <param name="count">Number of commands to generate</param>
    /// <returns>A list of valid CreateProductCommand entities</returns>
    public static List<CreateProductCommand> GenerateValidCreateCommands(int count)
    {
        return validCreateProductCommandFaker.Generate(count);
    }

    /// <summary>
    /// Generates a valid CreateProductCommand with specific values for predictable testing.
    /// </summary>
    /// <param name="title">Product title</param>
    /// <param name="price">Product price</param>
    /// <returns>A CreateProductCommand with specified values</returns>
    public static CreateProductCommand GenerateCreateCommandWithValues(string title, decimal price)
    {
        var command = validCreateProductCommandFaker.Generate();
        command.Title = title;
        command.Price = price;
        return command;
    }

    /// <summary>
    /// Configures the Faker to generate valid UpdateProductCommand entities.
    /// </summary>
    private static readonly Faker<UpdateProductCommand> validUpdateProductCommandFaker = new Faker<UpdateProductCommand>()
        .RuleFor(p => p.Id, f => f.Random.Guid())
        .RuleFor(p => p.Title, f => f.Commerce.ProductName())
        .RuleFor(p => p.Price, f => f.Random.Decimal(1, 1000))
        .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
        .RuleFor(p => p.Category, f => f.Commerce.Categories(1)[0])
        .RuleFor(p => p.Image, f => f.Image.PicsumUrl());

    /// <summary>
    /// Generates a valid UpdateProductCommand with randomized data.
    /// </summary>
    /// <returns>A valid UpdateProductCommand with randomly generated data.</returns>
    public static UpdateProductCommand GenerateValidUpdateCommand()
    {
        return validUpdateProductCommandFaker.Generate();
    }

    /// <summary>
    /// Generates a valid UpdateProductCommand with specific values for predictable testing.
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <param name="title">Product title</param>
    /// <param name="price">Product price</param>
    /// <returns>An UpdateProductCommand with specified values</returns>
    public static UpdateProductCommand GenerateUpdateCommandWithValues(Guid id, string title, decimal price)
    {
        var command = validUpdateProductCommandFaker.Generate();
        command.Id = id;
        command.Title = title;
        command.Price = price;
        return command;
    }
}