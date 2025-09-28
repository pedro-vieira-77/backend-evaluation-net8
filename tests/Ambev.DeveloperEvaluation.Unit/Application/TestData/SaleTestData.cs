using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Application.TestData;

/// <summary>
/// Provides methods for generating test data for Sale operations using the Bogus library.
/// This class centralizes all sale test data generation to ensure consistency
/// across test cases and provide both valid and invalid data scenarios.
/// </summary>
public static class SaleTestData
{
    /// <summary>
    /// Configures the Faker to generate valid CreateSaleItemCommand entities.
    /// </summary>
    private static readonly Faker<CreateSaleItemCommand> validSaleItemCommandFaker = new Faker<CreateSaleItemCommand>()
        .RuleFor(i => i.ProductId, f => f.Commerce.Ean13())
        .RuleFor(i => i.ProductName, f => f.Commerce.ProductName())
        .RuleFor(i => i.Quantity, f => f.Random.Int(1, 20))
        .RuleFor(i => i.UnitPrice, f => f.Random.Decimal(1, 1000));

    /// <summary>
    /// Configures the Faker to generate valid CreateSaleCommand entities.
    /// </summary>
    private static readonly Faker<CreateSaleCommand> validCreateSaleCommandFaker = new Faker<CreateSaleCommand>()
        .RuleFor(s => s.SaleNumber, f => f.Random.AlphaNumeric(10).ToUpper())
        .RuleFor(s => s.SaleDate, f => f.Date.Recent(30))
        .RuleFor(s => s.Customer, f => f.Person.FullName)
        .RuleFor(s => s.Branch, f => f.Address.City())
        .RuleFor(s => s.Items, f => validSaleItemCommandFaker.Generate(f.Random.Int(1, 5)));

    /// <summary>
    /// Configures the Faker to generate invalid CreateSaleCommand entities for testing validation.
    /// </summary>
    private static readonly Faker<CreateSaleCommand> invalidCreateSaleCommandFaker = new Faker<CreateSaleCommand>()
        .RuleFor(s => s.SaleNumber, f => f.PickRandom("", new string('A', 51))) // Empty or too long
        .RuleFor(s => s.SaleDate, f => f.Date.Future(30)) // Future date
        .RuleFor(s => s.Customer, f => f.PickRandom("", new string('A', 201))) // Empty or too long
        .RuleFor(s => s.Branch, f => f.PickRandom("", new string('A', 101))) // Empty or too long
        .RuleFor(s => s.Items, f => new List<CreateSaleItemCommand>()); // Empty items

    /// <summary>
    /// Generates a valid CreateSaleCommand with randomized data.
    /// </summary>
    /// <returns>A valid CreateSaleCommand with randomly generated data.</returns>
    public static CreateSaleCommand GenerateValidCreateCommand()
    {
        return validCreateSaleCommandFaker.Generate();
    }

    /// <summary>
    /// Generates an invalid CreateSaleCommand for testing validation scenarios.
    /// </summary>
    /// <returns>An invalid CreateSaleCommand with randomly generated invalid data.</returns>
    public static CreateSaleCommand GenerateInvalidCreateCommand()
    {
        return invalidCreateSaleCommandFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid CreateSaleCommand entities.
    /// </summary>
    /// <param name="count">Number of commands to generate</param>
    /// <returns>A list of valid CreateSaleCommand entities</returns>
    public static List<CreateSaleCommand> GenerateValidCreateCommands(int count)
    {
        return validCreateSaleCommandFaker.Generate(count);
    }

    /// <summary>
    /// Generates a valid CreateSaleItemCommand with randomized data.
    /// </summary>
    /// <returns>A valid CreateSaleItemCommand with randomly generated data.</returns>
    public static CreateSaleItemCommand GenerateValidSaleItem()
    {
        return validSaleItemCommandFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid CreateSaleItemCommand entities.
    /// </summary>
    /// <param name="count">Number of items to generate</param>
    /// <returns>A list of valid CreateSaleItemCommand entities</returns>
    public static List<CreateSaleItemCommand> GenerateValidSaleItems(int count)
    {
        return validSaleItemCommandFaker.Generate(count);
    }

    /// <summary>
    /// Generates a CreateSaleCommand with specific sale number for predictable testing.
    /// </summary>
    /// <param name="saleNumber">Specific sale number</param>
    /// <returns>A CreateSaleCommand with the specified sale number</returns>
    public static CreateSaleCommand GenerateCreateCommandWithSaleNumber(string saleNumber)
    {
        var command = validCreateSaleCommandFaker.Generate();
        command.SaleNumber = saleNumber;
        return command;
    }

    /// <summary>
    /// Generates a CreateSaleCommand with specific customer for predictable testing.
    /// </summary>
    /// <param name="customer">Specific customer name</param>
    /// <returns>A CreateSaleCommand with the specified customer</returns>
    public static CreateSaleCommand GenerateCreateCommandForCustomer(string customer)
    {
        var command = validCreateSaleCommandFaker.Generate();
        command.Customer = customer;
        return command;
    }
}