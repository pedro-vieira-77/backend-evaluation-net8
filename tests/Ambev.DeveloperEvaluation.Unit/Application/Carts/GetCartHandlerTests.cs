using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using FluentAssertions;
using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Carts.GetCart;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;

namespace Ambev.DeveloperEvaluation.Unit.Application.Carts;

/// <summary>
/// Contains unit tests for the <see cref="GetCartHandler"/> class.
/// </summary>
public class GetCartHandlerTests
{
    private readonly ICartRepository _cartRepositoryMock;
    private readonly IMapper _mapperMock;
    private readonly GetCartHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetCartHandlerTests"/> class.
    /// </summary>
    public GetCartHandlerTests()
    {
        _cartRepositoryMock = Substitute.For<ICartRepository>();
        _mapperMock = Substitute.For<IMapper>();
        _handler = new GetCartHandler(_cartRepositoryMock, _mapperMock);
    }

    /// <summary>
    /// Tests that a valid GetCartQuery returns the cart when it exists.
    /// </summary>
    [Fact(DisplayName = "Handle should return cart when cart exists")]
    public async Task Handle_ValidQuery_ReturnsCart()
    {
        // Arrange
        var cartId = Guid.NewGuid();
        var query = new GetCartQuery(cartId);

        var cart = new Cart
        {
            Id = cartId,
            UserId = Guid.NewGuid(),
            Date = DateTime.UtcNow
        };

        var expectedResult = new GetCartResult
        {
            Id = cart.Id,
            UserId = cart.UserId,
            Date = cart.Date
        };

        _cartRepositoryMock.GetByIdAsync(cartId, Arg.Any<CancellationToken>()).Returns(cart);
        _mapperMock.Map<GetCartResult>(cart).Returns(expectedResult);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResult);
    }

    /// <summary>
    /// Tests that GetCartQuery returns null when cart does not exist.
    /// </summary>
    [Fact(DisplayName = "Handle should return null when cart does not exist")]
    public async Task Handle_CartNotFound_ReturnsNull()
    {
        // Arrange
        var cartId = Guid.NewGuid();
        var query = new GetCartQuery(cartId);

        _cartRepositoryMock.GetByIdAsync(cartId, Arg.Any<CancellationToken>()).Returns((Cart?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// Tests that all dependencies are called with correct parameters.
    /// </summary>
    [Fact(DisplayName = "Handle should call repository with correct parameters")]
    public async Task Handle_ValidQuery_CallsRepositoryWithCorrectParameters()
    {
        // Arrange
        var cartId = Guid.NewGuid();
        var query = new GetCartQuery(cartId);
        var cart = new Cart();

        _cartRepositoryMock.GetByIdAsync(cartId, Arg.Any<CancellationToken>()).Returns(cart);
        _mapperMock.Map<GetCartResult>(cart).Returns(new GetCartResult());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        await _cartRepositoryMock.Received(1).GetByIdAsync(cartId, Arg.Any<CancellationToken>());
        _mapperMock.Received(1).Map<GetCartResult>(cart);
    }

    /// <summary>
    /// Tests that mapper is not called when cart is not found.
    /// </summary>
    [Fact(DisplayName = "Handle should not call mapper when cart is not found")]
    public async Task Handle_CartNotFound_DoesNotCallMapper()
    {
        // Arrange
        var cartId = Guid.NewGuid();
        var query = new GetCartQuery(cartId);

        _cartRepositoryMock.GetByIdAsync(cartId, Arg.Any<CancellationToken>()).Returns((Cart?)null);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        await _cartRepositoryMock.Received(1).GetByIdAsync(cartId, Arg.Any<CancellationToken>());
        _mapperMock.DidNotReceive().Map<GetCartResult>(Arg.Any<Cart>());
    }

    /// <summary>
    /// Tests that the handler handles cancellation token properly.
    /// </summary>
    [Fact(DisplayName = "Handle should respect cancellation token")]
    public async Task Handle_WithCancellationToken_PassesToRepository()
    {
        // Arrange
        var cartId = Guid.NewGuid();
        var query = new GetCartQuery(cartId);
        var cancellationToken = new CancellationToken(true);

        _cartRepositoryMock.GetByIdAsync(cartId, cancellationToken).Returns(Task.FromCanceled<Cart?>(cancellationToken));

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(query, cancellationToken))
            .Should()
            .ThrowAsync<OperationCanceledException>();
    }
}