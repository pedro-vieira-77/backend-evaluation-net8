using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using FluentAssertions;
using Ambev.DeveloperEvaluation.Application.Auth.AuthenticateUser;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Unit.Application.TestData;
using Ambev.DeveloperEvaluation.Unit.Domain.TestData;

namespace Ambev.DeveloperEvaluation.Unit.Application.Auth;

/// <summary>
/// Contains unit tests for the <see cref="AuthenticateUserHandler"/> class.
/// </summary>
public class AuthenticateUserHandlerTests
{
    private readonly IUserRepository _userRepositoryMock;
    private readonly IPasswordHasher _passwordHasherMock;
    private readonly IJwtTokenGenerator _jwtTokenGeneratorMock;
    private readonly AuthenticateUserHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticateUserHandlerTests"/> class.
    /// </summary>
    public AuthenticateUserHandlerTests()
    {
        _userRepositoryMock = Substitute.For<IUserRepository>();
        _passwordHasherMock = Substitute.For<IPasswordHasher>();
        _jwtTokenGeneratorMock = Substitute.For<IJwtTokenGenerator>();
        _handler = new AuthenticateUserHandler(
            _userRepositoryMock,
            _passwordHasherMock,
            _jwtTokenGeneratorMock);
    }

    /// <summary>
    /// Tests that a valid authentication request returns success result when user exists and credentials are correct.
    /// </summary>
    [Fact(DisplayName = "Handle should return success when credentials are valid")]
    public async Task Handle_ValidCredentials_ReturnsSuccessResult()
    {
        // Arrange
        var command = AuthenticateUserTestData.GenerateValidCommand();
        var user = DomainTestData.GenerateUserWithStatus(UserStatus.Active);
        user.Email = command.Email;

        var expectedToken = "jwt-token-12345";

        _userRepositoryMock.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasherMock.VerifyPassword(command.Password, user.Password).Returns(true);
        _jwtTokenGeneratorMock.GenerateToken(user).Returns(expectedToken);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be(expectedToken);
        result.Email.Should().Be(user.Email);
        result.Name.Should().Be(user.Username);
        result.Role.Should().Be(user.Role.ToString());
    }

    /// <summary>
    /// Tests that authentication throws UnauthorizedAccessException when user is not found.
    /// </summary>
    [Fact(DisplayName = "Handle should throw UnauthorizedAccessException when user not found")]
    public async Task Handle_UserNotFound_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var command = AuthenticateUserTestData.GenerateValidCommand();

        _userRepositoryMock.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns((User?)null);

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, CancellationToken.None))
            .Should()
            .ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid credentials");
    }

    /// <summary>
    /// Tests that authentication throws UnauthorizedAccessException when password is incorrect.
    /// </summary>
    [Fact(DisplayName = "Handle should throw UnauthorizedAccessException when password is incorrect")]
    public async Task Handle_IncorrectPassword_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var command = AuthenticateUserTestData.GenerateValidCommand();
        var user = DomainTestData.GenerateUserWithStatus(UserStatus.Active);
        user.Email = command.Email;

        _userRepositoryMock.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasherMock.VerifyPassword(command.Password, user.Password).Returns(false);

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, CancellationToken.None))
            .Should()
            .ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid credentials");
    }

    /// <summary>
    /// Tests that authentication throws UnauthorizedAccessException when user is not active.
    /// </summary>
    [Fact(DisplayName = "Handle should throw UnauthorizedAccessException when user is not active")]
    public async Task Handle_InactiveUser_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var command = AuthenticateUserTestData.GenerateValidCommand();
        var user = DomainTestData.GenerateUserWithStatus(UserStatus.Suspended); // Not active
        user.Email = command.Email;

        _userRepositoryMock.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasherMock.VerifyPassword(command.Password, user.Password).Returns(true);

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, CancellationToken.None))
            .Should()
            .ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("User is not active");
    }
}