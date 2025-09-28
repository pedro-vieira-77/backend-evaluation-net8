using Ambev.DeveloperEvaluation.Application.Auth.AuthenticateUser;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Application.TestData;

/// <summary>
/// Provides methods for generating test data for AuthenticateUser operations using the Bogus library.
/// This class centralizes all authentication test data generation to ensure consistency
/// across test cases and provide both valid and invalid data scenarios.
/// </summary>
public static class AuthenticateUserTestData
{
    /// <summary>
    /// Configures the Faker to generate valid AuthenticateUserCommand entities.
    /// The generated commands will have valid:
    /// - Email (valid email format)
    /// - Password (meeting minimum requirements)
    /// </summary>
    private static readonly Faker<AuthenticateUserCommand> validAuthenticateCommandFaker = new Faker<AuthenticateUserCommand>()
        .RuleFor(c => c.Email, f => f.Internet.Email())
        .RuleFor(c => c.Password, f => f.Internet.Password(8, false, "", "@#$"));

    /// <summary>
    /// Configures the Faker to generate invalid AuthenticateUserCommand entities for testing validation.
    /// </summary>
    private static readonly Faker<AuthenticateUserCommand> invalidAuthenticateCommandFaker = new Faker<AuthenticateUserCommand>()
        .RuleFor(c => c.Email, f => f.PickRandom("", "invalid-email", "test@", "@domain.com"))
        .RuleFor(c => c.Password, f => f.PickRandom("", "123", "short"));

    /// <summary>
    /// Generates a valid AuthenticateUserCommand with randomized data.
    /// </summary>
    /// <returns>A valid AuthenticateUserCommand with randomly generated data.</returns>
    public static AuthenticateUserCommand GenerateValidCommand()
    {
        return validAuthenticateCommandFaker.Generate();
    }

    /// <summary>
    /// Generates an invalid AuthenticateUserCommand for testing validation scenarios.
    /// </summary>
    /// <returns>An invalid AuthenticateUserCommand with randomly generated invalid data.</returns>
    public static AuthenticateUserCommand GenerateInvalidCommand()
    {
        return invalidAuthenticateCommandFaker.Generate();
    }

    /// <summary>
    /// Generates multiple valid AuthenticateUserCommand entities.
    /// </summary>
    /// <param name="count">Number of commands to generate</param>
    /// <returns>A list of valid AuthenticateUserCommand entities</returns>
    public static List<AuthenticateUserCommand> GenerateValidCommands(int count)
    {
        return validAuthenticateCommandFaker.Generate(count);
    }
}