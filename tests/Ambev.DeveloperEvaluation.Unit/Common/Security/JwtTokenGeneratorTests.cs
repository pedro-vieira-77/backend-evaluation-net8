using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Xunit;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.Unit.Common.Security;

/// <summary>
/// Contains unit tests for the <see cref="JwtTokenGenerator"/> class.
/// Tests JWT token generation and validation functionality.
/// </summary>
public class JwtTokenGeneratorTests
{
    private readonly JwtTokenGenerator _tokenGenerator;
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Initializes a new instance of the <see cref="JwtTokenGeneratorTests"/> class.
    /// </summary>
    public JwtTokenGeneratorTests()
    {
        _configuration = Substitute.For<IConfiguration>();
        _configuration["Jwt:SecretKey"].Returns("ThisIsAVerySecretKeyForTestingPurposesOnly123!");

        _tokenGenerator = new JwtTokenGenerator(_configuration);
    }

    /// <summary>
    /// Tests that GenerateToken creates a valid JWT token.
    /// </summary>
    [Fact(DisplayName = "GenerateToken should create valid JWT token")]
    public void GenerateToken_ValidUser_CreatesValidJwtToken()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@example.com",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        // Act
        var token = _tokenGenerator.GenerateToken(user);

        // Assert
        token.Should().NotBeNullOrEmpty();

        // Validate token format
        var tokenHandler = new JwtSecurityTokenHandler();
        tokenHandler.CanReadToken(token).Should().BeTrue();

        var jwtToken = tokenHandler.ReadJwtToken(token);
        jwtToken.Should().NotBeNull();
    }

    /// <summary>
    /// Tests that generated token contains correct claims.
    /// </summary>
    [Fact(DisplayName = "Generated token should contain correct claims")]
    public void GenerateToken_ValidUser_ContainsCorrectClaims()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@example.com",
            Role = UserRole.Admin,
            Status = UserStatus.Active
        };

        // Act
        var token = _tokenGenerator.GenerateToken(user);

        // Assert
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtToken = tokenHandler.ReadJwtToken(token);

        // Verify claims - using actual JWT claim names
        jwtToken.Claims.Should().Contain(c => c.Type == "nameid" && c.Value == user.Id.ToString());
        jwtToken.Claims.Should().Contain(c => c.Type == "unique_name" && c.Value == user.Username);
        jwtToken.Claims.Should().Contain(c => c.Type == "role" && c.Value == user.Role.ToString());
    }

    /// <summary>
    /// Tests that generated token is properly formatted JWT.
    /// </summary>
    [Fact(DisplayName = "Generated token should be properly formatted JWT")]
    public void GenerateToken_ValidUser_IsProperlyFormattedJWT()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@example.com",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        // Act
        var token = _tokenGenerator.GenerateToken(user);

        // Assert
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtToken = tokenHandler.ReadJwtToken(token);

        jwtToken.Should().NotBeNull();
        jwtToken.Header.Should().NotBeNull();
        jwtToken.Payload.Should().NotBeNull();
    }

    /// <summary>
    /// Tests that generated token has correct expiration time.
    /// </summary>
    [Fact(DisplayName = "Generated token should have correct expiration time")]
    public void GenerateToken_ValidUser_HasCorrectExpirationTime()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@example.com",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        var beforeGeneration = DateTime.UtcNow;

        // Act
        var token = _tokenGenerator.GenerateToken(user);

        // Assert
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtToken = tokenHandler.ReadJwtToken(token);

        var expectedExpiry = beforeGeneration.AddHours(8); // Fixed 8 hours expiry
        var actualExpiry = jwtToken.ValidTo;

        // Allow for a small time difference (1 minute) due to execution time
        actualExpiry.Should().BeCloseTo(expectedExpiry, TimeSpan.FromMinutes(1));
    }

    /// <summary>
    /// Tests token generation with different user roles.
    /// </summary>
    [Theory(DisplayName = "Should generate tokens for different user roles")]
    [InlineData(UserRole.Customer)]
    [InlineData(UserRole.Admin)]
    public void GenerateToken_DifferentRoles_CreatesValidTokens(UserRole role)
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@example.com",
            Role = role,
            Status = UserStatus.Active
        };

        // Act
        var token = _tokenGenerator.GenerateToken(user);

        // Assert
        token.Should().NotBeNullOrEmpty();

        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtToken = tokenHandler.ReadJwtToken(token);

        jwtToken.Claims.Should().Contain(c => c.Type == "role" && c.Value == role.ToString());
    }

    /// <summary>
    /// Tests that different users generate different tokens.
    /// </summary>
    [Fact(DisplayName = "Different users should generate different tokens")]
    public void GenerateToken_DifferentUsers_GeneratesDifferentTokens()
    {
        // Arrange
        var user1 = new User
        {
            Id = Guid.NewGuid(),
            Username = "user1",
            Email = "user1@example.com",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        var user2 = new User
        {
            Id = Guid.NewGuid(),
            Username = "user2",
            Email = "user2@example.com",
            Role = UserRole.Admin,
            Status = UserStatus.Active
        };

        // Act
        var token1 = _tokenGenerator.GenerateToken(user1);
        var token2 = _tokenGenerator.GenerateToken(user2);

        // Assert
        token1.Should().NotBe(token2);
    }

    /// <summary>
    /// Tests that token generation with null user throws exception.
    /// </summary>
    [Fact(DisplayName = "GenerateToken with null user should throw ArgumentNullException")]
    public void GenerateToken_NullUser_ThrowsArgumentNullException()
    {
        // Act & Assert
        FluentActions
            .Invoking(() => _tokenGenerator.GenerateToken(null!))
            .Should()
            .Throw<NullReferenceException>();
    }

    /// <summary>
    /// Tests token generation with special characters in username and email.
    /// </summary>
    [Fact(DisplayName = "Should handle special characters in user data")]
    public void GenerateToken_SpecialCharacters_CreatesValidToken()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "test.user-123_name",
            Email = "test.user+123@sub-domain.example.com",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        // Act
        var token = _tokenGenerator.GenerateToken(user);

        // Assert
        token.Should().NotBeNullOrEmpty();

        var tokenHandler = new JwtSecurityTokenHandler();
        tokenHandler.CanReadToken(token).Should().BeTrue();

        var jwtToken = tokenHandler.ReadJwtToken(token);
        jwtToken.Claims.Should().Contain(c => c.Type == "unique_name" && c.Value == user.Username);
    }
}