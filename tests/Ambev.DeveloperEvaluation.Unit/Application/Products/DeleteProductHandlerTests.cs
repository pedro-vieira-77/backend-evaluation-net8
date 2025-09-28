using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using FluentAssertions;
using Ambev.DeveloperEvaluation.Application.Products.DeleteProduct;
using Ambev.DeveloperEvaluation.Domain.Repositories;

namespace Ambev.DeveloperEvaluation.Unit.Application.Products;

/// <summary>
/// Contains unit tests for the <see cref="DeleteProductHandler"/> class.
/// </summary>
public class DeleteProductHandlerTests
{
    private readonly IProductRepository _productRepositoryMock;
    private readonly DeleteProductHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteProductHandlerTests"/> class.
    /// </summary>
    public DeleteProductHandlerTests()
    {
        _productRepositoryMock = Substitute.For<IProductRepository>();
        _handler = new DeleteProductHandler(_productRepositoryMock);
    }

    /// <summary>
    /// Tests that a valid DeleteProductCommand deletes product successfully.
    /// </summary>
    [Fact(DisplayName = "Handle should delete product successfully when command is valid")]
    public async Task Handle_ValidCommand_DeletesProductSuccessfully()
    {
        // Arrange
        var command = new DeleteProductCommand(Guid.NewGuid());
        _productRepositoryMock.DeleteAsync(command.Id, Arg.Any<CancellationToken>()).Returns(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<DeleteProductResult>();
        await _productRepositoryMock.Received(1).DeleteAsync(command.Id, Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that DeleteProductCommand throws KeyNotFoundException when product is not found.
    /// </summary>
    [Fact(DisplayName = "Handle should throw KeyNotFoundException when product not found")]
    public async Task Handle_ProductNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var command = new DeleteProductCommand(Guid.NewGuid());
        _productRepositoryMock.DeleteAsync(command.Id, Arg.Any<CancellationToken>()).Returns(false);

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, CancellationToken.None))
            .Should()
            .ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Product with ID {command.Id} not found");
    }

    /// <summary>
    /// Tests that cancellation token is properly passed to repository.
    /// </summary>
    [Fact(DisplayName = "Handle should pass cancellation token to repository")]
    public async Task Handle_WithCancellationToken_PassesTokenToRepository()
    {
        // Arrange
        var command = new DeleteProductCommand(Guid.NewGuid());
        var cancellationToken = new CancellationToken();
        _productRepositoryMock.DeleteAsync(command.Id, cancellationToken).Returns(true);

        // Act
        await _handler.Handle(command, cancellationToken);

        // Assert
        await _productRepositoryMock.Received(1).DeleteAsync(command.Id, cancellationToken);
    }

    /// <summary>
    /// Tests delete operation with different product IDs.
    /// </summary>
    [Fact(DisplayName = "Handle should work with different product IDs")]
    public async Task Handle_DifferentProductIds_WorksCorrectly()
    {
        // Arrange
        var productId1 = Guid.NewGuid();
        var productId2 = Guid.NewGuid();
        var command1 = new DeleteProductCommand(productId1);
        var command2 = new DeleteProductCommand(productId2);

        _productRepositoryMock.DeleteAsync(productId1, Arg.Any<CancellationToken>()).Returns(true);
        _productRepositoryMock.DeleteAsync(productId2, Arg.Any<CancellationToken>()).Returns(true);

        // Act
        var result1 = await _handler.Handle(command1, CancellationToken.None);
        var result2 = await _handler.Handle(command2, CancellationToken.None);

        // Assert
        result1.Should().NotBeNull();
        result2.Should().NotBeNull();
        await _productRepositoryMock.Received(1).DeleteAsync(productId1, Arg.Any<CancellationToken>());
        await _productRepositoryMock.Received(1).DeleteAsync(productId2, Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that delete operation returns correct result type.
    /// </summary>
    [Fact(DisplayName = "Handle should return correct result type")]
    public async Task Handle_SuccessfulDelete_ReturnsCorrectResultType()
    {
        // Arrange
        var command = new DeleteProductCommand(Guid.NewGuid());
        _productRepositoryMock.DeleteAsync(command.Id, Arg.Any<CancellationToken>()).Returns(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<DeleteProductResult>();
    }

    /// <summary>
    /// Tests multiple sequential delete operations.
    /// </summary>
    [Fact(DisplayName = "Handle should support multiple sequential delete operations")]
    public async Task Handle_MultipleSequentialDeletes_WorksCorrectly()
    {
        // Arrange
        var productIds = new[] { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };

        foreach (var productId in productIds)
        {
            _productRepositoryMock.DeleteAsync(productId, Arg.Any<CancellationToken>()).Returns(true);
        }

        // Act & Assert
        foreach (var productId in productIds)
        {
            var command = new DeleteProductCommand(productId);
            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeNull();
            await _productRepositoryMock.Received(1).DeleteAsync(productId, Arg.Any<CancellationToken>());
        }
    }
}