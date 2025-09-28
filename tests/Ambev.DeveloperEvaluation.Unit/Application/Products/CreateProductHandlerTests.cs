using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using FluentAssertions;
using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Application.TestData;
using Ambev.DeveloperEvaluation.Unit.Domain.TestData;

namespace Ambev.DeveloperEvaluation.Unit.Application.Products;

/// <summary>
/// Contains unit tests for the <see cref="CreateProductHandler"/> class.
/// </summary>
public class CreateProductHandlerTests
{
    private readonly IProductRepository _productRepositoryMock;
    private readonly IMapper _mapperMock;
    private readonly CreateProductHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateProductHandlerTests"/> class.
    /// </summary>
    public CreateProductHandlerTests()
    {
        _productRepositoryMock = Substitute.For<IProductRepository>();
        _mapperMock = Substitute.For<IMapper>();
        _handler = new CreateProductHandler(_productRepositoryMock, _mapperMock);
    }

    /// <summary>
    /// Tests that a valid CreateProductCommand creates a product successfully.
    /// </summary>
    [Fact(DisplayName = "Handle should create product successfully when command is valid")]
    public async Task Handle_ValidCommand_CreatesProductSuccessfully()
    {
        // Arrange
        var command = ProductTestData.GenerateValidCreateCommand();
        var product = DomainTestData.GenerateValidProduct();
        var createdProduct = DomainTestData.GenerateValidProduct();

        var expectedResult = new CreateProductResult
        {
            Id = createdProduct.Id,
            Title = createdProduct.Title,
            Price = createdProduct.Price,
            Description = createdProduct.Description,
            Category = createdProduct.Category,
            Image = createdProduct.Image
        };

        _mapperMock.Map<Product>(command).Returns(product);
        _productRepositoryMock.CreateAsync(product, Arg.Any<CancellationToken>()).Returns(createdProduct);
        _mapperMock.Map<CreateProductResult>(createdProduct).Returns(expectedResult);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResult);
    }

    /// <summary>
    /// Tests that CreateProductCommand throws ArgumentException when validation fails.
    /// </summary>
    [Fact(DisplayName = "Handle should throw ArgumentException when validation fails")]
    public async Task Handle_InvalidCommand_ThrowsArgumentException()
    {
        // Arrange
        var command = ProductTestData.GenerateInvalidCreateCommand();

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, CancellationToken.None))
            .Should()
            .ThrowAsync<ArgumentException>();
    }

    /// <summary>
    /// Tests that all dependencies are called with correct parameters.
    /// </summary>
    [Fact(DisplayName = "Handle should call dependencies with correct parameters")]
    public async Task Handle_ValidCommand_CallsDependenciesWithCorrectParameters()
    {
        // Arrange
        var command = ProductTestData.GenerateValidCreateCommand();
        var product = DomainTestData.GenerateValidProduct();
        var createdProduct = DomainTestData.GenerateValidProduct();
        var result = new CreateProductResult();

        _mapperMock.Map<Product>(command).Returns(product);
        _productRepositoryMock.CreateAsync(product, Arg.Any<CancellationToken>()).Returns(createdProduct);
        _mapperMock.Map<CreateProductResult>(createdProduct).Returns(result);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mapperMock.Received(1).Map<Product>(command);
        await _productRepositoryMock.Received(1).CreateAsync(product, Arg.Any<CancellationToken>());
        _mapperMock.Received(1).Map<CreateProductResult>(createdProduct);
    }

    /// <summary>
    /// Tests that the handler handles cancellation token properly.
    /// </summary>
    [Fact(DisplayName = "Handle should respect cancellation token")]
    public async Task Handle_WithCancellationToken_PassesToRepository()
    {
        // Arrange
        var command = ProductTestData.GenerateValidCreateCommand();
        var product = DomainTestData.GenerateValidProduct();
        var cancellationToken = new CancellationToken(true);

        _mapperMock.Map<Product>(command).Returns(product);
        _productRepositoryMock.CreateAsync(product, cancellationToken).Returns(Task.FromCanceled<Product>(cancellationToken));

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, cancellationToken))
            .Should()
            .ThrowAsync<OperationCanceledException>();
    }
}