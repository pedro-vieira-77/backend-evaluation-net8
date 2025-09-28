using Xunit;
using FluentAssertions;
using Ambev.DeveloperEvaluation.Common.Security;

namespace Ambev.DeveloperEvaluation.Unit.Common.Security;

/// <summary>
/// Contains unit tests for the <see cref="BCryptPasswordHasher"/> class.
/// Tests password hashing and verification functionality.
/// </summary>
public class BCryptPasswordHasherTests
{
    private readonly BCryptPasswordHasher _hasher;

    /// <summary>
    /// Initializes a new instance of the <see cref="BCryptPasswordHasherTests"/> class.
    /// </summary>
    public BCryptPasswordHasherTests()
    {
        _hasher = new BCryptPasswordHasher();
    }

    /// <summary>
    /// Tests that HashPassword returns a non-empty hashed password.
    /// </summary>
    [Fact(DisplayName = "HashPassword should return non-empty hashed password")]
    public void HashPassword_ValidPassword_ReturnsNonEmptyHash()
    {
        // Arrange
        var password = "TestPassword123!";

        // Act
        var hashedPassword = _hasher.HashPassword(password);

        // Assert
        hashedPassword.Should().NotBeNullOrEmpty();
        hashedPassword.Should().NotBe(password);
        hashedPassword.Should().StartWith("$2");
    }

    /// <summary>
    /// Tests that different passwords produce different hashes.
    /// </summary>
    [Fact(DisplayName = "Different passwords should produce different hashes")]
    public void HashPassword_DifferentPasswords_ProduceDifferentHashes()
    {
        // Arrange
        var password1 = "Password123!";
        var password2 = "DifferentPassword456@";

        // Act
        var hash1 = _hasher.HashPassword(password1);
        var hash2 = _hasher.HashPassword(password2);

        // Assert
        hash1.Should().NotBe(hash2);
    }

    /// <summary>
    /// Tests that same password produces different hashes due to salt.
    /// </summary>
    [Fact(DisplayName = "Same password should produce different hashes due to salt")]
    public void HashPassword_SamePassword_ProducesDifferentHashesDueToSalt()
    {
        // Arrange
        var password = "TestPassword123!";

        // Act
        var hash1 = _hasher.HashPassword(password);
        var hash2 = _hasher.HashPassword(password);

        // Assert
        hash1.Should().NotBe(hash2);
    }

    /// <summary>
    /// Tests that VerifyPassword returns true for correct password.
    /// </summary>
    [Fact(DisplayName = "VerifyPassword should return true for correct password")]
    public void VerifyPassword_CorrectPassword_ReturnsTrue()
    {
        // Arrange
        var password = "TestPassword123!";
        var hashedPassword = _hasher.HashPassword(password);

        // Act
        var result = _hasher.VerifyPassword(password, hashedPassword);

        // Assert
        result.Should().BeTrue();
    }

    /// <summary>
    /// Tests that VerifyPassword returns false for incorrect password.
    /// </summary>
    [Fact(DisplayName = "VerifyPassword should return false for incorrect password")]
    public void VerifyPassword_IncorrectPassword_ReturnsFalse()
    {
        // Arrange
        var correctPassword = "CorrectPassword123!";
        var incorrectPassword = "WrongPassword456@";
        var hashedPassword = _hasher.HashPassword(correctPassword);

        // Act
        var result = _hasher.VerifyPassword(incorrectPassword, hashedPassword);

        // Assert
        result.Should().BeFalse();
    }

    /// <summary>
    /// Tests various password formats and special characters.
    /// </summary>
    [Theory(DisplayName = "Should handle various password formats")]
    [InlineData("simple")]
    [InlineData("WithNumbers123")]
    [InlineData("With!Special@Characters#")]
    [InlineData("VeryLongPasswordWith1234567890!@#$%^&*()")]
    public void HashAndVerifyPassword_VariousFormats_WorksCorrectly(string password)
    {
        // Act
        var hashedPassword = _hasher.HashPassword(password);
        var verificationResult = _hasher.VerifyPassword(password, hashedPassword);

        // Assert
        hashedPassword.Should().NotBeNull();
        verificationResult.Should().BeTrue();
    }

    /// <summary>
    /// Tests that null password throws appropriate exception.
    /// </summary>
    [Fact(DisplayName = "HashPassword with null should throw ArgumentNullException")]
    public void HashPassword_NullPassword_ThrowsArgumentNullException()
    {
        // Act & Assert
        FluentActions
            .Invoking(() => _hasher.HashPassword(null!))
            .Should()
            .Throw<ArgumentNullException>();
    }

    /// <summary>
    /// Tests that VerifyPassword with null inputs handles gracefully.
    /// </summary>
    [Fact(DisplayName = "VerifyPassword with null inputs should return false")]
    public void VerifyPassword_NullInputs_ReturnsFalse()
    {
        // Arrange
        var password = "TestPassword123!";
        var hashedPassword = _hasher.HashPassword(password);

        // Act & Assert
        _hasher.VerifyPassword(null!, hashedPassword).Should().BeFalse();
        _hasher.VerifyPassword(password, null!).Should().BeFalse();
        _hasher.VerifyPassword(null!, null!).Should().BeFalse();
    }

    /// <summary>
    /// Tests that empty passwords are handled correctly.
    /// </summary>
    [Fact(DisplayName = "VerifyPassword with empty strings should return false")]
    public void VerifyPassword_EmptyInputs_ReturnsFalse()
    {
        // Act & Assert
        _hasher.VerifyPassword("", "").Should().BeFalse();
        _hasher.VerifyPassword("", "validhash").Should().BeFalse();
        _hasher.VerifyPassword("validpassword", "").Should().BeFalse();
    }
}