using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using FluentAssertions;
using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Carts.CreateCart;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;

namespace Ambev.DeveloperEvaluation.Unit.Application.Carts;

/// <summary>
/// Contains unit tests for the <see cref="CreateCartHandler"/> class.
/// </summary>
public class CreateCartHandlerTests
{
    private readonly ICartRepository _cartRepositoryMock;
    private readonly IMapper _mapperMock;
    private readonly CreateCartHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCartHandlerTests"/> class.
    /// </summary>
    public CreateCartHandlerTests()
    {
        _cartRepositoryMock = Substitute.For<ICartRepository>();
        _mapperMock = Substitute.For<IMapper>();
        _handler = new CreateCartHandler(_cartRepositoryMock, _mapperMock);
    }

    /// <summary>
    /// Tests that a valid CreateCartCommand creates a cart successfully.
    /// </summary>
    [Fact(DisplayName = "Handle should create cart successfully when command is valid")]
    public async Task Handle_ValidCommand_CreatesCartSuccessfully()
    {
        // Arrange
        var command = new CreateCartCommand
        {
            UserId = Guid.NewGuid(),
            Products = new List<CreateCartItemRequest>
            {
                new CreateCartItemRequest
                {
                    ProductId = Guid.NewGuid(),
                    Quantity = 2
                }
            }
        };

        var cart = new Cart
        {
            Id = Guid.NewGuid(),
            UserId = command.UserId,
            Date = DateTime.UtcNow
        };

        var createdCart = new Cart
        {
            Id = Guid.NewGuid(),
            UserId = command.UserId,
            Date = DateTime.UtcNow
        };

        var expectedResult = new CreateCartResult
        {
            Id = createdCart.Id,
            UserId = createdCart.UserId,
            Date = createdCart.Date
        };

        _mapperMock.Map<Cart>(command).Returns(cart);
        _cartRepositoryMock.CreateAsync(cart, Arg.Any<CancellationToken>()).Returns(createdCart);
        _mapperMock.Map<CreateCartResult>(createdCart).Returns(expectedResult);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResult);
    }

    /// <summary>
    /// Tests that all dependencies are called with correct parameters.
    /// </summary>
    [Fact(DisplayName = "Handle should call dependencies with correct parameters")]
    public async Task Handle_ValidCommand_CallsDependenciesWithCorrectParameters()
    {
        // Arrange
        var command = new CreateCartCommand
        {
            UserId = Guid.NewGuid(),
            Products = new List<CreateCartItemRequest>()
        };

        var cart = new Cart();
        var createdCart = new Cart();
        var result = new CreateCartResult();

        _mapperMock.Map<Cart>(command).Returns(cart);
        _cartRepositoryMock.CreateAsync(cart, Arg.Any<CancellationToken>()).Returns(createdCart);
        _mapperMock.Map<CreateCartResult>(createdCart).Returns(result);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mapperMock.Received(1).Map<Cart>(command);
        await _cartRepositoryMock.Received(1).CreateAsync(cart, Arg.Any<CancellationToken>());
        _mapperMock.Received(1).Map<CreateCartResult>(createdCart);
    }

    /// <summary>
    /// Tests that the handler handles cancellation token properly.
    /// </summary>
    [Fact(DisplayName = "Handle should respect cancellation token")]
    public async Task Handle_WithCancellationToken_PassesToRepository()
    {
        // Arrange
        var command = new CreateCartCommand
        {
            UserId = Guid.NewGuid(),
            Products = new List<CreateCartItemRequest>()
        };

        var cart = new Cart();
        var createdCart = new Cart();
        var result = new CreateCartResult();
        var cancellationToken = new CancellationToken(true);

        _mapperMock.Map<Cart>(command).Returns(cart);
        _cartRepositoryMock.CreateAsync(cart, cancellationToken).Returns(Task.FromCanceled<Cart>(cancellationToken));
        _mapperMock.Map<CreateCartResult>(createdCart).Returns(result);

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, cancellationToken))
            .Should()
            .ThrowAsync<OperationCanceledException>();
    }
}