using Ambev.DeveloperEvaluation.Application.Carts.CreateCart;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Application.TestData;

/// <summary>
/// Provides methods for generating test data for Cart operations using the Bogus library.
/// This class centralizes all cart test data generation to ensure consistency
/// across test cases and provide both valid and invalid data scenarios.
/// </summary>
public static class CartTestData
{
    /// <summary>
    /// Configures the Faker to generate valid CreateCartItemRequest entities.
    /// </summary>
    private static readonly Faker<CreateCartItemRequest> validCartItemRequestFaker = new Faker<CreateCartItemRequest>()
        .RuleFor(i => i.ProductId, f => f.Random.Guid())
        .RuleFor(i => i.Quantity, f => f.Random.Int(1, 20));

    /// <summary>
    /// Configures the Faker to generate valid CreateCartCommand entities.
    /// </summary>
    private static readonly Faker<CreateCartCommand> validCreateCartCommandFaker = new Faker<CreateCartCommand>()
        .RuleFor(c => c.UserId, f => f.Random.Guid())
        .RuleFor(c => c.Date, f => f.Date.Recent(30))
        .RuleFor(c => c.Products, f => validCartItemRequestFaker.Generate(f.Random.Int(1, 5)));

    /// <summary>
    /// Configures the Faker to generate invalid CreateCartCommand entities for testing validation.
    /// </summary>
    private static readonly Faker<CreateCartCommand> invalidCreateCartCommandFaker = new Faker<CreateCartCommand>()
        .RuleFor(c => c.UserId, f => f.PickRandom(Guid.Empty))
        .RuleFor(c => c.Date, f => f.Date.Future(30)) // Future date
        .RuleFor(c => c.Products, f => new List<CreateCartItemRequest>()); // Empty products

    /// <summary>
    /// Generates a valid CreateCartCommand with randomized data.
    /// </summary>
    /// <returns>A valid CreateCartCommand with randomly generated data.</returns>
    public static CreateCartCommand GenerateValidCreateCommand()
    {
        return validCreateCartCommandFaker.Generate();
    }

    /// <summary>
    /// Generates an invalid CreateCartCommand for testing validation scenarios.
    /// </summary>
    /// <returns>An invalid CreateCartCommand with randomly generated invalid data.</returns>
    public static CreateCartCommand GenerateInvalidCreateCommand()
    {
        return invalidCreateCartCommandFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid CreateCartCommand entities.
    /// </summary>
    /// <param name="count">Number of commands to generate</param>
    /// <returns>A list of valid CreateCartCommand entities</returns>
    public static List<CreateCartCommand> GenerateValidCreateCommands(int count)
    {
        return validCreateCartCommandFaker.Generate(count);
    }

    /// <summary>
    /// Generates a valid CreateCartItemRequest with randomized data.
    /// </summary>
    /// <returns>A valid CreateCartItemRequest with randomly generated data.</returns>
    public static CreateCartItemRequest GenerateValidCartItem()
    {
        return validCartItemRequestFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid CreateCartItemRequest entities.
    /// </summary>
    /// <param name="count">Number of items to generate</param>
    /// <returns>A list of valid CreateCartItemRequest entities</returns>
    public static List<CreateCartItemRequest> GenerateValidCartItems(int count)
    {
        return validCartItemRequestFaker.Generate(count);
    }

    /// <summary>
    /// Generates a CreateCartCommand with specific user ID for predictable testing.
    /// </summary>
    /// <param name="userId">Specific user ID</param>
    /// <returns>A CreateCartCommand with the specified user ID</returns>
    public static CreateCartCommand GenerateCreateCommandForUser(Guid userId)
    {
        var command = validCreateCartCommandFaker.Generate();
        command.UserId = userId;
        return command;
    }
}