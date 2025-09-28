using Xunit;
using FluentAssertions;
using Ambev.DeveloperEvaluation.Application.Auth.AuthenticateUser;

namespace Ambev.DeveloperEvaluation.Unit.Application.Auth;

/// <summary>
/// Contains unit tests for the <see cref="AuthenticateUserValidator"/> class.
/// </summary>
public class AuthenticateUserValidatorTests
{
    private readonly AuthenticateUserValidator _validator;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticateUserValidatorTests"/> class.
    /// </summary>
    public AuthenticateUserValidatorTests()
    {
        _validator = new AuthenticateUserValidator();
    }

    /// <summary>
    /// Tests that validation succeeds when provided with valid email and password.
    /// </summary>
    [Fact(DisplayName = "Should have no validation errors when command is valid")]
    public void Validate_ValidCommand_ShouldNotHaveValidationErrors()
    {
        // Arrange
        var command = new AuthenticateUserCommand
        {
            Email = "test@example.com",
            Password = "password123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    /// <summary>
    /// Tests that validation fails when email is empty.
    /// </summary>
    [Theory(DisplayName = "Should have validation error when email is invalid")]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_EmptyEmail_ShouldHaveValidationError(string email)
    {
        // Arrange
        var command = new AuthenticateUserCommand
        {
            Email = email,
            Password = "password123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(AuthenticateUserCommand.Email));
    }

    /// <summary>
    /// Tests that validation fails when email format is invalid.
    /// </summary>
    [Theory(DisplayName = "Should have validation error when email format is invalid")]
    [InlineData("invalid-email")]
    [InlineData("test@")]
    [InlineData("@example.com")]
    [InlineData("test.example.com")]
    public void Validate_InvalidEmailFormat_ShouldHaveValidationError(string email)
    {
        // Arrange
        var command = new AuthenticateUserCommand
        {
            Email = email,
            Password = "password123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(AuthenticateUserCommand.Email));
    }

    /// <summary>
    /// Tests that validation fails when password is empty or null.
    /// </summary>
    [Theory(DisplayName = "Should have validation error when password is empty")]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_EmptyPassword_ShouldHaveValidationError(string password)
    {
        // Arrange
        var command = new AuthenticateUserCommand
        {
            Email = "test@example.com",
            Password = password
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(AuthenticateUserCommand.Password));
    }

    /// <summary>
    /// Tests that validation fails when email is null.
    /// </summary>
    [Fact(DisplayName = "Should have validation error when email is null")]
    public void Validate_NullEmail_ShouldHaveValidationError()
    {
        // Arrange
        var command = new AuthenticateUserCommand
        {
            Email = null!,
            Password = "password123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(AuthenticateUserCommand.Email));
    }

    /// <summary>
    /// Tests that validation fails when password is null.
    /// </summary>
    [Fact(DisplayName = "Should have validation error when password is null")]
    public void Validate_NullPassword_ShouldHaveValidationError()
    {
        // Arrange
        var command = new AuthenticateUserCommand
        {
            Email = "test@example.com",
            Password = null!
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(AuthenticateUserCommand.Password));
    }

    /// <summary>
    /// Tests that validation fails when password is too short.
    /// </summary>
    [Theory(DisplayName = "Should have validation error when password is too short")]
    [InlineData("1")]
    [InlineData("12")]
    [InlineData("123")]
    [InlineData("1234")]
    [InlineData("12345")]
    public void Validate_ShortPassword_ShouldHaveValidationError(string password)
    {
        // Arrange
        var command = new AuthenticateUserCommand
        {
            Email = "test@example.com",
            Password = password
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(AuthenticateUserCommand.Password));
    }

    /// <summary>
    /// Tests that validation succeeds when password meets minimum length requirement.
    /// </summary>
    [Theory(DisplayName = "Should pass validation when password meets minimum length")]
    [InlineData("123456")]
    [InlineData("password123")]
    [InlineData("verylongpassword")]
    public void Validate_ValidPasswordLength_ShouldNotHaveValidationErrors(string password)
    {
        // Arrange
        var command = new AuthenticateUserCommand
        {
            Email = "test@example.com",
            Password = password
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}