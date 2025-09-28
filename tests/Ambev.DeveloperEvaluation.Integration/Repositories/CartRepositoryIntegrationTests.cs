using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Integration.Common;
using Ambev.DeveloperEvaluation.Integration.TestData;
using Bogus;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Repositories;

public class CartRepositoryIntegrationTests : IntegrationTestBase
{
    private readonly ICartRepository _cartRepository;
    private readonly IUserRepository _userRepository;
    private readonly IProductRepository _productRepository;

    public CartRepositoryIntegrationTests(IntegrationTestFixture fixture) : base(fixture)
    {
        _cartRepository = Fixture.GetService<ICartRepository>();
        _userRepository = Fixture.GetService<IUserRepository>();
        _productRepository = Fixture.GetService<IProductRepository>();
    }

    [Fact]
    public async Task CreateAsync_Should_Save_Cart_To_Database()
    {
        // Arrange
        var user = IntegrationTestData.GenerateValidUser();
        var product = IntegrationTestData.GenerateValidProduct();

        await _userRepository.CreateAsync(user, CancellationToken.None);
        await _productRepository.CreateAsync(product, CancellationToken.None);

        var cart = IntegrationTestData.GenerateCartForUser(user.Id);
        cart.Products = new List<CartItem>
        {
            IntegrationTestData.GenerateCartItemForProduct(product.Id, 2)
        };

        // Act
        var createdCart = await _cartRepository.CreateAsync(cart, CancellationToken.None);

        // Assert
        createdCart.Should().NotBeNull();
        createdCart.Id.Should().Be(cart.Id);
        createdCart.UserId.Should().Be(user.Id);
        createdCart.Products.Should().HaveCount(1);
        createdCart.Products.First().ProductId.Should().Be(product.Id);
        createdCart.Products.First().Quantity.Should().Be(2);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Cart_With_Products()
    {
        // Arrange
        var user = IntegrationTestData.GenerateValidUser();
        var product = IntegrationTestData.GenerateValidProduct();

        await _userRepository.CreateAsync(user, CancellationToken.None);
        await _productRepository.CreateAsync(product, CancellationToken.None);

        var cart = IntegrationTestData.GenerateCartForUser(user.Id);
        cart.Products = new List<CartItem>
        {
            IntegrationTestData.GenerateCartItemForProduct(product.Id, 3)
        };

        await _cartRepository.CreateAsync(cart, CancellationToken.None);

        // Act
        var retrievedCart = await _cartRepository.GetByIdAsync(cart.Id, CancellationToken.None);

        // Assert
        retrievedCart.Should().NotBeNull();
        retrievedCart!.Id.Should().Be(cart.Id);
        retrievedCart.UserId.Should().Be(user.Id);
        retrievedCart.Products.Should().HaveCount(1);
        retrievedCart.Products.Should().Contain(item => item.ProductId == product.Id && item.Quantity == 3);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Null_When_Cart_Not_Exists()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _cartRepository.GetByIdAsync(nonExistentId, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_Should_Remove_Cart_From_Database()
    {
        // Arrange
        var user = IntegrationTestData.GenerateValidUser();
        var product = IntegrationTestData.GenerateValidProduct();

        await _userRepository.CreateAsync(user, CancellationToken.None);
        await _productRepository.CreateAsync(product, CancellationToken.None);

        var cart = IntegrationTestData.GenerateCartForUser(user.Id);
        cart.Products = new List<CartItem>
        {
            IntegrationTestData.GenerateCartItemForProduct(product.Id, 1)
        };

        await _cartRepository.CreateAsync(cart, CancellationToken.None);

        // Act
        var deleteResult = await _cartRepository.DeleteAsync(cart.Id, CancellationToken.None);

        // Assert
        deleteResult.Should().BeTrue();

        // Verify cart is deleted
        var retrievedCart = await _cartRepository.GetByIdAsync(cart.Id, CancellationToken.None);
        retrievedCart.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_Should_Return_False_When_Cart_Not_Exists()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _cartRepository.DeleteAsync(nonExistentId, CancellationToken.None);

        // Assert
        result.Should().BeFalse();
    }
}