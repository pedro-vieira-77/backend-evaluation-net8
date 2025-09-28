using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Integration.Common;
using Ambev.DeveloperEvaluation.Integration.TestData;
using Bogus;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Repositories;

public class ProductRepositoryIntegrationTests : IntegrationTestBase
{
    private readonly IProductRepository _productRepository;

    public ProductRepositoryIntegrationTests(IntegrationTestFixture fixture) : base(fixture)
    {
        _productRepository = Fixture.GetService<IProductRepository>();
    }

    [Fact]
    public async Task CreateAsync_Should_Save_Product_To_Database()
    {
        // Arrange
        var product = IntegrationTestData.GenerateValidProduct();

        // Act
        var createdProduct = await _productRepository.CreateAsync(product, CancellationToken.None);

        // Assert
        createdProduct.Should().NotBeNull();
        createdProduct.Id.Should().Be(product.Id);
        createdProduct.Title.Should().Be(product.Title);
        createdProduct.Price.Should().Be(product.Price);
        createdProduct.Category.Should().Be(product.Category);
        createdProduct.Rating.Rate.Should().Be(product.Rating.Rate);
        createdProduct.Rating.Count.Should().Be(product.Rating.Count);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Product_When_Exists()
    {
        // Arrange
        var product = IntegrationTestData.GenerateValidProduct();

        await _productRepository.CreateAsync(product, CancellationToken.None);

        // Act
        var retrievedProduct = await _productRepository.GetByIdAsync(product.Id, CancellationToken.None);

        // Assert
        retrievedProduct.Should().NotBeNull();
        retrievedProduct!.Id.Should().Be(product.Id);
        retrievedProduct.Title.Should().Be(product.Title);
        retrievedProduct.Price.Should().Be(product.Price);
        retrievedProduct.Category.Should().Be(product.Category);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Null_When_Product_Not_Exists()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _productRepository.GetByIdAsync(nonExistentId, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_Should_Return_Paginated_Products()
    {
        // Arrange - Create multiple products with unique names
        var uniquePrefix = Guid.NewGuid().ToString()[..8];
        var products = new[]
        {
            IntegrationTestData.GenerateProductWithTitle($"{uniquePrefix}_Product_1"),
            IntegrationTestData.GenerateProductWithTitle($"{uniquePrefix}_Product_2"),
            IntegrationTestData.GenerateProductWithTitle($"{uniquePrefix}_Product_3")
        };

        foreach (var product in products)
        {
            await _productRepository.CreateAsync(product, CancellationToken.None);
        }

        // Act - Request more items than we created to ensure pagination works correctly
        var paginatedResult = await _productRepository.GetAllAsync(1, 10, null, CancellationToken.None);

        // Assert - Verify pagination structure and that our products are included
        paginatedResult.Should().NotBeNull();
        paginatedResult.Data.Should().NotBeEmpty();
        paginatedResult.TotalItems.Should().BeGreaterOrEqualTo(3);
        paginatedResult.CurrentPage.Should().Be(1);
        paginatedResult.Data.Where(p => p.Title.StartsWith(uniquePrefix)).Should().HaveCount(3);
    }

    [Fact]
    public async Task DeleteAsync_Should_Remove_Product_From_Database()
    {
        // Arrange
        var product = IntegrationTestData.GenerateValidProduct();

        await _productRepository.CreateAsync(product, CancellationToken.None);

        // Act
        var deleteResult = await _productRepository.DeleteAsync(product.Id, CancellationToken.None);

        // Assert
        deleteResult.Should().BeTrue();

        // Verify product is deleted
        var retrievedProduct = await _productRepository.GetByIdAsync(product.Id, CancellationToken.None);
        retrievedProduct.Should().BeNull();
    }
}