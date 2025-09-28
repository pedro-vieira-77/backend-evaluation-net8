using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using FluentAssertions;
using AutoMapper;
using FluentValidation;
using Ambev.DeveloperEvaluation.Application.Users.GetUser;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.TestData;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.Unit.Application.Users;

/// <summary>
/// Contains unit tests for the <see cref="GetUserHandler"/> class.
/// </summary>
public class GetUserHandlerTests
{
    private readonly IUserRepository _userRepositoryMock;
    private readonly IMapper _mapperMock;
    private readonly GetUserHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetUserHandlerTests"/> class.
    /// </summary>
    public GetUserHandlerTests()
    {
        _userRepositoryMock = Substitute.For<IUserRepository>();
        _mapperMock = Substitute.For<IMapper>();
        _handler = new GetUserHandler(_userRepositoryMock, _mapperMock);
    }

    /// <summary>
    /// Tests that a valid GetUserCommand returns the user when it exists.
    /// </summary>
    [Fact(DisplayName = "Handle should return user when user exists")]
    public async Task Handle_ValidCommand_ReturnsUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new GetUserCommand(userId);

        var user = DomainTestData.GenerateValidUser();
        user.Id = userId; // Mantém o ID do comando para consistência

        var expectedResult = new GetUserResult
        {
            Id = user.Id,
            Name = user.Username,
            Email = user.Email,
            Role = user.Role,
            Status = user.Status
        };

        _userRepositoryMock.GetByIdAsync(userId, Arg.Any<CancellationToken>()).Returns(user);
        _mapperMock.Map<GetUserResult>(user).Returns(expectedResult);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResult);
    }

    /// <summary>
    /// Tests that GetUserCommand throws ArgumentException when user is not found.
    /// </summary>
    [Fact(DisplayName = "Handle should throw ArgumentException when user not found")]
    public async Task Handle_UserNotFound_ThrowsArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new GetUserCommand(userId);

        _userRepositoryMock.GetByIdAsync(userId, Arg.Any<CancellationToken>()).Returns((User?)null);

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, CancellationToken.None))
            .Should()
            .ThrowAsync<KeyNotFoundException>();
    }

    /// <summary>
    /// Tests that GetUserCommand throws ValidationException when validation fails.
    /// </summary>
    [Fact(DisplayName = "Handle should throw ValidationException when validation fails")]
    public async Task Handle_InvalidCommand_ThrowsValidationException()
    {
        // Arrange
        var command = new GetUserCommand(Guid.Empty); // Invalid - empty GUID

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, CancellationToken.None))
            .Should()
            .ThrowAsync<ValidationException>();
    }

    /// <summary>
    /// Tests that all dependencies are called with correct parameters.
    /// </summary>
    [Fact(DisplayName = "Handle should call dependencies with correct parameters")]
    public async Task Handle_ValidCommand_CallsDependenciesWithCorrectParameters()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new GetUserCommand(userId);
        var user = new User { Id = userId };
        var result = new GetUserResult();

        _userRepositoryMock.GetByIdAsync(userId, Arg.Any<CancellationToken>()).Returns(user);
        _mapperMock.Map<GetUserResult>(user).Returns(result);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        await _userRepositoryMock.Received(1).GetByIdAsync(userId, Arg.Any<CancellationToken>());
        _mapperMock.Received(1).Map<GetUserResult>(user);
    }
}