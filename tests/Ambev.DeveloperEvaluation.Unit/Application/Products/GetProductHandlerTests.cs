using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using FluentAssertions;
using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Products.GetProduct;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Application.TestData;
using Ambev.DeveloperEvaluation.Unit.Domain.TestData;

namespace Ambev.DeveloperEvaluation.Unit.Application.Products;

/// <summary>
/// Contains unit tests for the <see cref="GetProductHandler"/> class.
/// </summary>
public class GetProductHandlerTests
{
    private readonly IProductRepository _productRepositoryMock;
    private readonly IMapper _mapperMock;
    private readonly GetProductHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetProductHandlerTests"/> class.
    /// </summary>
    public GetProductHandlerTests()
    {
        _productRepositoryMock = Substitute.For<IProductRepository>();
        _mapperMock = Substitute.For<IMapper>();
        _handler = new GetProductHandler(_productRepositoryMock, _mapperMock);
    }

    /// <summary>
    /// Tests that a valid GetProductQuery returns product successfully.
    /// </summary>
    [Fact(DisplayName = "Handle should return product successfully when query is valid")]
    public async Task Handle_ValidQuery_ReturnsProductSuccessfully()
    {
        // Arrange
        var query = new GetProductQuery(Guid.NewGuid());
        var product = DomainTestData.GenerateValidProduct();
        var expectedResult = new GetProductResult
        {
            Id = product.Id,
            Title = product.Title,
            Price = product.Price,
            Description = product.Description,
            Category = product.Category,
            Image = product.Image,
            Rating = new ProductRating
            {
                Rate = 4.5m,
                Count = 100
            }
        };

        _productRepositoryMock.GetByIdAsync(query.Id, Arg.Any<CancellationToken>()).Returns(product);
        _mapperMock.Map<GetProductResult>(product).Returns(expectedResult);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResult);
        await _productRepositoryMock.Received(1).GetByIdAsync(query.Id, Arg.Any<CancellationToken>());
        _mapperMock.Received(1).Map<GetProductResult>(product);
    }

    /// <summary>
    /// Tests that GetProductQuery throws KeyNotFoundException when product is not found.
    /// </summary>
    [Fact(DisplayName = "Handle should throw KeyNotFoundException when product not found")]
    public async Task Handle_ProductNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var query = new GetProductQuery(Guid.NewGuid());
        _productRepositoryMock.GetByIdAsync(query.Id, Arg.Any<CancellationToken>()).Returns((Product?)null);

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(query, CancellationToken.None))
            .Should()
            .ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Product with ID {query.Id} not found");
    }

    /// <summary>
    /// Tests handler behavior with different product IDs.
    /// </summary>
    [Fact(DisplayName = "Handle should work with different product IDs")]
    public async Task Handle_DifferentProductIds_WorksCorrectly()
    {
        // Arrange
        var productId1 = Guid.NewGuid();
        var productId2 = Guid.NewGuid();
        var product1 = DomainTestData.GenerateValidProduct();
        var product2 = DomainTestData.GenerateValidProduct();
        var result1 = new GetProductResult { Id = productId1, Title = "Product 1" };
        var result2 = new GetProductResult { Id = productId2, Title = "Product 2" };

        _productRepositoryMock.GetByIdAsync(productId1, Arg.Any<CancellationToken>()).Returns(product1);
        _productRepositoryMock.GetByIdAsync(productId2, Arg.Any<CancellationToken>()).Returns(product2);
        _mapperMock.Map<GetProductResult>(product1).Returns(result1);
        _mapperMock.Map<GetProductResult>(product2).Returns(result2);

        // Act
        var response1 = await _handler.Handle(new GetProductQuery(productId1), CancellationToken.None);
        var response2 = await _handler.Handle(new GetProductQuery(productId2), CancellationToken.None);

        // Assert
        response1.Should().BeEquivalentTo(result1);
        response2.Should().BeEquivalentTo(result2);
        response1.Id.Should().Be(productId1);
        response2.Id.Should().Be(productId2);
    }

    /// <summary>
    /// Tests that mapper is called correctly with the retrieved product.
    /// </summary>
    [Fact(DisplayName = "Handle should call mapper with correct product")]
    public async Task Handle_ValidQuery_CallsMapperWithCorrectProduct()
    {
        // Arrange
        var query = new GetProductQuery(Guid.NewGuid());
        var product = DomainTestData.GenerateValidProduct();
        var expectedResult = new GetProductResult();

        _productRepositoryMock.GetByIdAsync(query.Id, Arg.Any<CancellationToken>()).Returns(product);
        _mapperMock.Map<GetProductResult>(product).Returns(expectedResult);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _mapperMock.Received(1).Map<GetProductResult>(Arg.Is<Product>(p => p == product));
    }

    /// <summary>
    /// Tests that cancellation token is properly passed to repository.
    /// </summary>
    [Fact(DisplayName = "Handle should pass cancellation token to repository")]
    public async Task Handle_WithCancellationToken_PassesTokenToRepository()
    {
        // Arrange
        var query = new GetProductQuery(Guid.NewGuid());
        var product = DomainTestData.GenerateValidProduct();
        var cancellationToken = new CancellationToken();

        _productRepositoryMock.GetByIdAsync(query.Id, cancellationToken).Returns(product);
        _mapperMock.Map<GetProductResult>(product).Returns(new GetProductResult());

        // Act
        await _handler.Handle(query, cancellationToken);

        // Assert
        await _productRepositoryMock.Received(1).GetByIdAsync(query.Id, cancellationToken);
    }
}