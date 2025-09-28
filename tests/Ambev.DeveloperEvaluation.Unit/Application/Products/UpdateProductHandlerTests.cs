using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using FluentAssertions;
using AutoMapper;
using FluentValidation.Results;
using Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Application.TestData;
using Ambev.DeveloperEvaluation.Unit.Domain.TestData;

namespace Ambev.DeveloperEvaluation.Unit.Application.Products;

/// <summary>
/// Contains unit tests for the <see cref="UpdateProductHandler"/> class.
/// </summary>
public class UpdateProductHandlerTests
{
    private readonly IProductRepository _productRepositoryMock;
    private readonly IMapper _mapperMock;
    private readonly UpdateProductHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateProductHandlerTests"/> class.
    /// </summary>
    public UpdateProductHandlerTests()
    {
        _productRepositoryMock = Substitute.For<IProductRepository>();
        _mapperMock = Substitute.For<IMapper>();
        _handler = new UpdateProductHandler(_productRepositoryMock, _mapperMock);
    }

    /// <summary>
    /// Tests that a valid UpdateProductCommand updates product successfully.
    /// </summary>
    [Fact(DisplayName = "Handle should update product successfully when command is valid")]
    public async Task Handle_ValidCommand_UpdatesProductSuccessfully()
    {
        // Arrange
        var command = ProductTestData.GenerateValidUpdateCommand();
        var existingProduct = DomainTestData.GenerateValidProduct();
        var updatedProduct = DomainTestData.GenerateValidProduct();
        var expectedResult = new UpdateProductResult
        {
            Id = updatedProduct.Id,
            Title = updatedProduct.Title,
            Price = updatedProduct.Price,
            Description = updatedProduct.Description,
            Category = updatedProduct.Category,
            Image = updatedProduct.Image
        };

        _productRepositoryMock.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingProduct);
        _productRepositoryMock.UpdateAsync(existingProduct, Arg.Any<CancellationToken>()).Returns(updatedProduct);
        _mapperMock.Map<UpdateProductResult>(updatedProduct).Returns(expectedResult);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResult);
        await _productRepositoryMock.Received(1).GetByIdAsync(command.Id, Arg.Any<CancellationToken>());
        _mapperMock.Received(1).Map(command, existingProduct);
        await _productRepositoryMock.Received(1).UpdateAsync(existingProduct, Arg.Any<CancellationToken>());
        _mapperMock.Received(1).Map<UpdateProductResult>(updatedProduct);
    }

    /// <summary>
    /// Tests that UpdateProductCommand throws KeyNotFoundException when product is not found.
    /// </summary>
    [Fact(DisplayName = "Handle should throw KeyNotFoundException when product not found")]
    public async Task Handle_ProductNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var command = ProductTestData.GenerateValidUpdateCommand();
        _productRepositoryMock.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns((Product?)null);

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, CancellationToken.None))
            .Should()
            .ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Product with ID {command.Id} not found");
    }

    /// <summary>
    /// Tests that UpdateProductCommand throws ArgumentException when validation fails.
    /// </summary>
    [Fact(DisplayName = "Handle should throw ArgumentException when validation fails")]
    public async Task Handle_InvalidCommand_ThrowsArgumentException()
    {
        // Arrange
        var command = new UpdateProductCommand
        {
            Id = Guid.NewGuid(),
            Title = "", // Invalid: empty title should fail validation
            Price = -10, // Invalid: negative price should fail validation
            Description = "Test description",
            Category = "Test category",
            Image = "test-image.jpg"
        };

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, CancellationToken.None))
            .Should()
            .ThrowAsync<ArgumentException>();
    }

    /// <summary>
    /// Tests that mapper is called to map command properties to existing product.
    /// </summary>
    [Fact(DisplayName = "Handle should map command properties to existing product")]
    public async Task Handle_ValidCommand_MapsCommandToExistingProduct()
    {
        // Arrange
        var command = ProductTestData.GenerateValidUpdateCommand();
        var existingProduct = DomainTestData.GenerateValidProduct();
        var updatedProduct = DomainTestData.GenerateValidProduct();

        _productRepositoryMock.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingProduct);
        _productRepositoryMock.UpdateAsync(existingProduct, Arg.Any<CancellationToken>()).Returns(updatedProduct);
        _mapperMock.Map<UpdateProductResult>(updatedProduct).Returns(new UpdateProductResult());

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mapperMock.Received(1).Map(Arg.Is<UpdateProductCommand>(c => c == command), Arg.Is<Product>(p => p == existingProduct));
    }

    /// <summary>
    /// Tests that cancellation token is properly passed to repository methods.
    /// </summary>
    [Fact(DisplayName = "Handle should pass cancellation token to repository methods")]
    public async Task Handle_WithCancellationToken_PassesTokenToRepositoryMethods()
    {
        // Arrange
        var command = ProductTestData.GenerateValidUpdateCommand();
        var existingProduct = DomainTestData.GenerateValidProduct();
        var updatedProduct = DomainTestData.GenerateValidProduct();
        var cancellationToken = new CancellationToken();

        _productRepositoryMock.GetByIdAsync(command.Id, cancellationToken).Returns(existingProduct);
        _productRepositoryMock.UpdateAsync(existingProduct, cancellationToken).Returns(updatedProduct);
        _mapperMock.Map<UpdateProductResult>(updatedProduct).Returns(new UpdateProductResult());

        // Act
        await _handler.Handle(command, cancellationToken);

        // Assert
        await _productRepositoryMock.Received(1).GetByIdAsync(command.Id, cancellationToken);
        await _productRepositoryMock.Received(1).UpdateAsync(existingProduct, cancellationToken);
    }

    /// <summary>
    /// Tests update with different product properties.
    /// </summary>
    [Fact(DisplayName = "Handle should update product with different properties correctly")]
    public async Task Handle_DifferentProperties_UpdatesCorrectly()
    {
        // Arrange
        var command = new UpdateProductCommand
        {
            Id = Guid.NewGuid(),
            Title = "Updated Product Title",
            Price = 99.99m,
            Description = "Updated description with special characters: ÄÖÜß",
            Category = "Updated Category",
            Image = "https://example.com/updated-image.jpg"
        };
        var existingProduct = DomainTestData.GenerateValidProduct();
        var updatedProduct = DomainTestData.GenerateValidProduct();
        var expectedResult = new UpdateProductResult
        {
            Id = command.Id,
            Title = command.Title,
            Price = command.Price,
            Description = command.Description,
            Category = command.Category,
            Image = command.Image
        };

        _productRepositoryMock.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingProduct);
        _productRepositoryMock.UpdateAsync(existingProduct, Arg.Any<CancellationToken>()).Returns(updatedProduct);
        _mapperMock.Map<UpdateProductResult>(updatedProduct).Returns(expectedResult);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(expectedResult.Title);
        result.Price.Should().Be(expectedResult.Price);
        result.Description.Should().Be(expectedResult.Description);
        result.Category.Should().Be(expectedResult.Category);
        result.Image.Should().Be(expectedResult.Image);
    }
}