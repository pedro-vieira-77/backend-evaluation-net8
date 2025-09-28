using System.Net;
using System.Net.Http;
using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Application.Products.GetProduct;
using Ambev.DeveloperEvaluation.Functional.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.GetProduct;
using Bogus;
using FluentAssertions;
using Xunit;
using CreateProductResponse = Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct.CreateProductResponse;
using GetProductResponse = Ambev.DeveloperEvaluation.WebApi.Features.Products.GetProduct.GetProductResponse;

namespace Ambev.DeveloperEvaluation.Functional.Controllers;

/// <summary>
/// Functional tests for Product-related API endpoints.
/// </summary>
public class ProductsControllerTests : FunctionalTestBase
{
    [Fact]
    public async Task POST_Products_Should_Create_Product_Successfully()
    {
        // Arrange
        var faker = new Faker();
        var createProductCommand = new CreateProductCommand
        {
            Title = faker.Commerce.ProductName(),
            Price = faker.Random.Decimal(1, 1000),
            Description = faker.Commerce.ProductDescription(),
            Category = faker.Commerce.Categories(1).First(),
            Image = faker.Image.PicsumUrl()
        };

        // Act
        var response = await Client.PostAsync("/api/products",
            TestHelpers.CreateJsonContent(createProductCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await TestHelpers.DeserializeApiResponse<CreateProductResponse>(response);
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task POST_Products_Should_Return_BadRequest_For_Invalid_Price()
    {
        // Arrange
        var faker = new Faker();
        var createProductCommand = new CreateProductCommand
        {
            Title = faker.Commerce.ProductName(),
            Price = -10.00m, // Invalid negative price
            Description = faker.Commerce.ProductDescription(),
            Category = faker.Commerce.Categories(1).First(),
            Image = faker.Image.PicsumUrl()
        };

        // Act
        var response = await Client.PostAsync("/api/products",
            TestHelpers.CreateJsonContent(createProductCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task POST_Products_Should_Return_BadRequest_For_Empty_Title()
    {
        // Arrange
        var faker = new Faker();
        var createProductCommand = new CreateProductCommand
        {
            Title = string.Empty, // Invalid empty title
            Price = faker.Random.Decimal(1, 1000),
            Description = faker.Commerce.ProductDescription(),
            Category = faker.Commerce.Categories(1).First(),
            Image = faker.Image.PicsumUrl()
        };

        // Act
        var response = await Client.PostAsync("/api/products",
            TestHelpers.CreateJsonContent(createProductCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GET_Products_Should_Return_Product_Successfully()
    {
        // Arrange - First create a product
        var faker = new Faker();
        var createProductCommand = new CreateProductCommand
        {
            Title = faker.Commerce.ProductName(),
            Price = faker.Random.Decimal(1, 1000),
            Description = faker.Commerce.ProductDescription(),
            Category = faker.Commerce.Categories(1).First(),
            Image = faker.Image.PicsumUrl()
        };

        var createResponse = await Client.PostAsync("/api/products",
            TestHelpers.CreateJsonContent(createProductCommand));
        var createdProduct = await TestHelpers.DeserializeApiResponse<CreateProductResponse>(createResponse);

        // Act - Get the created product
        var response = await Client.GetAsync($"/api/products/{createdProduct.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await TestHelpers.DeserializeApiResponse<GetProductResponse>(response);
        result.Should().NotBeNull();
        result.Id.Should().Be(createdProduct.Id);
        result.Title.Should().Be(createProductCommand.Title);
        result.Price.Should().BeApproximately(createProductCommand.Price, 0.00000001m);
        result.Description.Should().Be(createProductCommand.Description);
        result.Category.Should().Be(createProductCommand.Category);
        result.Image.Should().Be(createProductCommand.Image);
    }

    [Fact]
    public async Task GET_Products_Should_Return_NotFound_For_NonExistent_Product()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/products/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DELETE_Products_Should_Delete_Product_Successfully()
    {
        // Arrange - First create a product
        var faker = new Faker();
        var createProductCommand = new CreateProductCommand
        {
            Title = faker.Commerce.ProductName(),
            Price = faker.Random.Decimal(1, 1000),
            Description = faker.Commerce.ProductDescription(),
            Category = faker.Commerce.Categories(1).First(),
            Image = faker.Image.PicsumUrl()
        };

        var createResponse = await Client.PostAsync("/api/products",
            TestHelpers.CreateJsonContent(createProductCommand));
        var createdProduct = await TestHelpers.DeserializeApiResponse<CreateProductResponse>(createResponse);

        // Act - Delete the product
        var response = await Client.DeleteAsync($"/api/products/{createdProduct.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify the product is actually deleted
        var getResponse = await Client.GetAsync($"/api/products/{createdProduct.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DELETE_Products_Should_Return_NotFound_For_NonExistent_Product()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/products/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task POST_Products_Should_Return_BadRequest_For_Very_Long_Title()
    {
        // Arrange
        var faker = new Faker();
        var createProductCommand = new CreateProductCommand
        {
            Title = new string('A', 201), // Title too long (assuming max 200 chars)
            Price = faker.Random.Decimal(1, 1000),
            Description = faker.Commerce.ProductDescription(),
            Category = faker.Commerce.Categories(1).First(),
            Image = faker.Image.PicsumUrl()
        };

        // Act
        var response = await Client.PostAsync("/api/products",
            TestHelpers.CreateJsonContent(createProductCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PUT_Products_Should_Update_Product_Successfully()
    {
        // Arrange - First create a product
        var faker = new Faker();
        var createProductCommand = new CreateProductCommand
        {
            Title = faker.Commerce.ProductName(),
            Price = faker.Random.Decimal(1, 1000),
            Description = faker.Commerce.ProductDescription(),
            Category = faker.Commerce.Categories(1).First(),
            Image = faker.Image.PicsumUrl()
        };

        var createResponse = await Client.PostAsync("/api/products",
            TestHelpers.CreateJsonContent(createProductCommand));
        var createdProduct = await TestHelpers.DeserializeApiResponse<CreateProductResponse>(createResponse);

        // Prepare update data using proper UpdateProductRequest structure
        var updateProductRequest = new
        {
            Title = faker.Commerce.ProductName(),
            Price = faker.Random.Decimal(1, 1000),
            Description = faker.Commerce.ProductDescription(),
            Category = faker.Commerce.Categories(1).First(),
            Image = faker.Image.PicsumUrl(),
            Rating = new { Rate = 0.0m, Count = 0 }
        };

        // Act - Update the product
        var response = await Client.PutAsync($"/api/products/{createdProduct.Id}",
            TestHelpers.CreateJsonContent(updateProductRequest));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify the product was updated
        var getResponse = await Client.GetAsync($"/api/products/{createdProduct.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedProduct = await TestHelpers.DeserializeApiResponse<GetProductResponse>(getResponse);
        updatedProduct.Title.Should().Be(updateProductRequest.Title);
        updatedProduct.Price.Should().BeApproximately(updateProductRequest.Price, 0.00000001m);
        updatedProduct.Description.Should().Be(updateProductRequest.Description);
        updatedProduct.Category.Should().Be(updateProductRequest.Category);
        updatedProduct.Image.Should().Be(updateProductRequest.Image);
    }
}