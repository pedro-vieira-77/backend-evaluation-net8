using System.Net;
using System.Net.Http;
using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Functional.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCart;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCarts;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct;
using Ambev.DeveloperEvaluation.WebApi.Features.Products;
using Bogus;
using FluentAssertions;
using Xunit;
using CreateUserResponse = Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser.CreateUserResponse;
using CreateProductResponse = Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct.CreateProductResponse;
using CreateCartItemDto = Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart.CartItemDto;
using UpdateCartItemDto = Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart.CartItemDto;

namespace Ambev.DeveloperEvaluation.Functional.Controllers;

/// <summary>
/// Functional tests for Cart-related API endpoints.
/// </summary>
public class CartsControllerTests : FunctionalTestBase
{
    /// <summary>
    /// Helper method to create a test user for cart operations
    /// </summary>
    private async Task<Guid> CreateTestUser()
    {
        var faker = new Faker();
        var createUserCommand = new Application.Users.CreateUser.CreateUserCommand
        {
            Username = faker.Internet.UserName(),
            Email = faker.Internet.Email(),
            Phone = "+5511999999999",
            Password = "Password123!",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        var response = await Client.PostAsync("/api/users",
            TestHelpers.CreateJsonContent(createUserCommand));

        var result = await TestHelpers.DeserializeApiResponse<CreateUserResponse>(response);
        return result.Id;
    }

    /// <summary>
    /// Helper method to create a test product for cart operations
    /// </summary>
    private async Task<Guid> CreateTestProduct(decimal price = 10.00m)
    {
        var faker = new Faker();
        var createProductRequest = new CreateProductRequest
        {
            Title = faker.Commerce.ProductName(),
            Category = faker.Commerce.Categories(1).First(),
            Price = price,
            Description = faker.Commerce.ProductDescription(),
            Image = faker.Image.PicsumUrl(),
            Rating = new ProductRatingRequest
            {
                Rate = faker.Random.Decimal(1, 5),
                Count = faker.Random.Int(1, 100)
            }
        };

        var response = await Client.PostAsync("/api/products",
            TestHelpers.CreateJsonContent(createProductRequest));

        var result = await TestHelpers.DeserializeApiResponse<CreateProductResponse>(response);
        return result.Id;
    }

    [Fact]
    public async Task POST_Carts_Should_Create_Cart_Successfully()
    {
        // Arrange
        var faker = new Faker();
        var userId = await CreateTestUser();
        var productId = await CreateTestProduct();

        var CreateCartRequest = new CreateCartRequest
        {
            UserId = userId,
            Date = DateTime.UtcNow,
            Products = new List<CreateCartItemDto>
            {
                new CreateCartItemDto
                {
                    ProductId = productId,
                    Quantity = 2
                }
            }
        };

        // Act
        var response = await Client.PostAsync("/api/carts",
            TestHelpers.CreateJsonContent(CreateCartRequest));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await TestHelpers.DeserializeApiResponse<CreateCartResponse>(response);
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.UserId.Should().Be(CreateCartRequest.UserId);
        result.Products.Should().HaveCount(1);
        result.Products.First().ProductId.Should().Be(productId);
        result.Products.First().Quantity.Should().Be(2);
    }

    [Fact]
    public async Task GET_Carts_Should_Return_Cart_Successfully()
    {
        // Arrange - First create a cart
        var faker = new Faker();
        var userId = await CreateTestUser();
        var productId = await CreateTestProduct();

        var CreateCartRequest = new CreateCartRequest
        {
            UserId = userId,
            Date = DateTime.UtcNow,
            Products = new List<CreateCartItemDto>
            {
                new CreateCartItemDto
                {
                    ProductId = productId,
                    Quantity = 3
                }
            }
        };

        var createResponse = await Client.PostAsync("/api/carts",
            TestHelpers.CreateJsonContent(CreateCartRequest));
        var createdCart = await TestHelpers.DeserializeApiResponse<CreateCartResponse>(createResponse);

        // Act - Get the created cart
        var response = await Client.GetAsync($"/api/carts/{createdCart.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await TestHelpers.DeserializeApiResponse<GetCartResponse>(response);
        result.Should().NotBeNull();
        result.Id.Should().Be(createdCart.Id);
        result.UserId.Should().Be(CreateCartRequest.UserId);
        result.Products.Should().HaveCount(1);
        result.Products.First().ProductId.Should().Be(productId);
        result.Products.First().Quantity.Should().Be(3);
    }

    [Fact]
    public async Task GET_Carts_Should_Return_NotFound_For_NonExistent_Cart()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/carts/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PUT_Carts_Should_Update_Cart_Successfully()
    {
        // Arrange - First create a cart
        var faker = new Faker();
        var userId = await CreateTestUser();
        var productId1 = await CreateTestProduct(15.00m);
        var productId2 = await CreateTestProduct(25.00m);

        var CreateCartRequest = new CreateCartRequest
        {
            UserId = userId,
            Date = DateTime.UtcNow,
            Products = new List<CreateCartItemDto>
            {
                new CreateCartItemDto
                {
                    ProductId = productId1,
                    Quantity = 1
                }
            }
        };

        var createResponse = await Client.PostAsync("/api/carts",
            TestHelpers.CreateJsonContent(CreateCartRequest));
        var createdCart = await TestHelpers.DeserializeApiResponse<CreateCartResponse>(createResponse);

        // Prepare update
        var updateCartCommand = new UpdateCartRequest
        {
            UserId = userId,
            Date = DateTime.UtcNow.AddDays(1),
            Products = new List<UpdateCartItemDto>
            {
                new UpdateCartItemDto
                {
                    ProductId = productId1,
                    Quantity = 2
                },
                new UpdateCartItemDto
                {
                    ProductId = productId2,
                    Quantity = 1
                }
            }
        };

        // Act - Update the cart
        var response = await Client.PutAsync($"/api/carts/{createdCart.Id}",
            TestHelpers.CreateJsonContent(updateCartCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await TestHelpers.DeserializeApiResponse<GetCartResponse>(response);
        result.Should().NotBeNull();
        result.Id.Should().Be(createdCart.Id);
        result.UserId.Should().Be(updateCartCommand.UserId);
        result.Products.Should().HaveCount(2);

        var updatedProduct1 = result.Products.First(p => p.ProductId == productId1);
        updatedProduct1.Quantity.Should().Be(2);

        var addedProduct2 = result.Products.First(p => p.ProductId == productId2);
        addedProduct2.Quantity.Should().Be(1);
    }

    [Fact]
    public async Task PUT_Carts_Should_Return_NotFound_For_NonExistent_Cart()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var faker = new Faker();
        var userId = await CreateTestUser();
        var productId = await CreateTestProduct();

        var updateCartCommand = new UpdateCartRequest
        {
            UserId = userId,
            Date = DateTime.UtcNow,
            Products = new List<UpdateCartItemDto>
            {
                new UpdateCartItemDto
                {
                    ProductId = productId,
                    Quantity = 1
                }
            }
        };

        // Act
        var response = await Client.PutAsync($"/api/carts/{nonExistentId}",
            TestHelpers.CreateJsonContent(updateCartCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DELETE_Carts_Should_Delete_Cart_Successfully()
    {
        // Arrange - First create a cart
        var faker = new Faker();
        var userId = await CreateTestUser();
        var productId = await CreateTestProduct();

        var CreateCartRequest = new CreateCartRequest
        {
            UserId = userId,
            Date = DateTime.UtcNow,
            Products = new List<CreateCartItemDto>
            {
                new CreateCartItemDto
                {
                    ProductId = productId,
                    Quantity = 1
                }
            }
        };

        var createResponse = await Client.PostAsync("/api/carts",
            TestHelpers.CreateJsonContent(CreateCartRequest));
        var createdCart = await TestHelpers.DeserializeApiResponse<CreateCartResponse>(createResponse);

        // Act - Delete the cart
        var response = await Client.DeleteAsync($"/api/carts/{createdCart.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify the cart is actually deleted
        var getResponse = await Client.GetAsync($"/api/carts/{createdCart.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GET_Carts_Should_Return_Paginated_Results()
    {
        // Arrange - Create multiple carts for pagination test
        var faker = new Faker();
        var userId1 = await CreateTestUser();
        var userId2 = await CreateTestUser();
        var productId = await CreateTestProduct();

        // Create first cart
        var CreateCartRequest1 = new CreateCartRequest
        {
            UserId = userId1,
            Date = DateTime.UtcNow,
            Products = new List<CreateCartItemDto>
            {
                new CreateCartItemDto { ProductId = productId, Quantity = 1 }
            }
        };

        // Create second cart
        var CreateCartRequest2 = new CreateCartRequest
        {
            UserId = userId2,
            Date = DateTime.UtcNow,
            Products = new List<CreateCartItemDto>
            {
                new CreateCartItemDto { ProductId = productId, Quantity = 2 }
            }
        };

        await Client.PostAsync("/api/carts", TestHelpers.CreateJsonContent(CreateCartRequest1));
        await Client.PostAsync("/api/carts", TestHelpers.CreateJsonContent(CreateCartRequest2));

        // Act - Get paginated carts
        var response = await Client.GetAsync("/api/carts?page=1&size=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await TestHelpers.DeserializeApiResponse<GetCartsResponse>(response);
        result.Should().NotBeNull();
        result.Data.Should().NotBeEmpty();
        result.CurrentPage.Should().Be(1);
        result.TotalItems.Should().BeGreaterOrEqualTo(2);
    }

    [Fact]
    public async Task POST_Carts_Should_Return_BadRequest_For_Empty_Products()
    {
        // Arrange
        var faker = new Faker();
        var userId = await CreateTestUser();

        var CreateCartRequest = new CreateCartRequest
        {
            UserId = userId,
            Date = DateTime.UtcNow,
            Products = new List<CreateCartItemDto>() // Empty products list
        };

        // Act
        var response = await Client.PostAsync("/api/carts",
            TestHelpers.CreateJsonContent(CreateCartRequest));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task POST_Carts_Should_Return_BadRequest_For_Invalid_UserId()
    {
        // Arrange
        var faker = new Faker();
        var productId = await CreateTestProduct();

        var CreateCartRequest = new CreateCartRequest
        {
            UserId = Guid.Empty, // Invalid user ID
            Date = DateTime.UtcNow,
            Products = new List<CreateCartItemDto>
            {
                new CreateCartItemDto
                {
                    ProductId = productId,
                    Quantity = 1
                }
            }
        };

        // Act
        var response = await Client.PostAsync("/api/carts",
            TestHelpers.CreateJsonContent(CreateCartRequest));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
