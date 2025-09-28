using System.Net;
using System.Net.Http;
using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Functional.Common;
using Ambev.DeveloperEvaluation.Functional.TestData;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.CreateSale;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSale;
using Bogus;
using FluentAssertions;
using Xunit;
using CreateUserResponse = Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser.CreateUserResponse;
using CreateProductResponse = Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct.CreateProductResponse;
using CreateSaleResponse = Ambev.DeveloperEvaluation.WebApi.Features.Sales.CreateSale.CreateSaleResponse;
using GetSaleResponse = Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSale.GetSaleResponse;

namespace Ambev.DeveloperEvaluation.Functional.Controllers;

/// <summary>
/// Functional tests for Sale-related API endpoints.
/// </summary>
public class SalesControllerTests : FunctionalTestBase
{
    private async Task<Guid> CreateTestUser()
    {
        var createUserCommand = FunctionalTestData.GenerateValidCreateUserCommand();

        var response = await Client.PostAsync("/api/users",
            TestHelpers.CreateJsonContent(createUserCommand));

        var user = await TestHelpers.DeserializeApiResponse<CreateUserResponse>(response);
        return user.Id;
    }

    private async Task<Guid> CreateTestProduct(decimal price = 10.00m)
    {
        var createProductCommand = FunctionalTestData.GenerateCreateProductCommandWithPrice(price);

        var response = await Client.PostAsync("/api/products",
            TestHelpers.CreateJsonContent(createProductCommand));

        var product = await TestHelpers.DeserializeApiResponse<CreateProductResponse>(response);
        return product.Id;
    }

    [Fact]
    public async Task POST_Sales_Should_Create_Sale_Successfully()
    {
        // Arrange
        var productId = await CreateTestProduct(15.00m);
        var productCommand = FunctionalTestData.GenerateCreateProductCommandWithPrice(15.00m);

        var saleItem = FunctionalTestData.GenerateCreateSaleItemCommand(productId, productCommand.Title, 2, 15.00m);
        var createSaleCommand = FunctionalTestData.GenerateCreateSaleCommandWithItems(new List<CreateSaleItemCommand> { saleItem });

        // Act
        var response = await Client.PostAsync("/api/sales",
            TestHelpers.CreateJsonContent(createSaleCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await TestHelpers.DeserializeApiResponse<CreateSaleResponse>(response);
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task POST_Sales_Should_Apply_Discount_For_Large_Quantity()
    {
        // Arrange
        var productId = await CreateTestProduct(10.00m);
        var productCommand = FunctionalTestData.GenerateCreateProductCommandWithPrice(10.00m);

        // Create sale with 5 items (should get 10% discount)
        var saleItem = FunctionalTestData.GenerateCreateSaleItemCommand(productId, productCommand.Title, 5, 10.00m);
        var createSaleCommand = FunctionalTestData.GenerateCreateSaleCommandWithItems(new List<CreateSaleItemCommand> { saleItem });

        // Act
        var response = await Client.PostAsync("/api/sales",
            TestHelpers.CreateJsonContent(createSaleCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await TestHelpers.DeserializeApiResponse<CreateSaleResponse>(response);
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();

        // Verify the sale was created - we can check details by getting the sale
        var getResponse = await Client.GetAsync($"/api/sales/{result.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var saleDetails = await TestHelpers.DeserializeApiResponse<GetSaleResponse>(getResponse);

        // Expected: 5 * 10.00 = 50.00, with 10% discount = 45.00
        saleDetails.TotalAmount.Should().Be(45.00m);
    }

    [Fact]
    public async Task POST_Sales_Should_Return_BadRequest_For_Quantity_Over_20()
    {
        // Arrange
        var productId = await CreateTestProduct(10.00m);
        var productCommand = FunctionalTestData.GenerateCreateProductCommandWithPrice(10.00m);

        var saleItem = FunctionalTestData.GenerateCreateSaleItemCommandWithExcessiveQuantity(productId, productCommand.Title, 10.00m);
        var createSaleCommand = FunctionalTestData.GenerateCreateSaleCommandWithItems(new List<CreateSaleItemCommand> { saleItem });

        // Act
        var response = await Client.PostAsync("/api/sales",
            TestHelpers.CreateJsonContent(createSaleCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GET_Sales_Should_Return_Sale_Successfully()
    {
        // Arrange - First create a sale
        var productId = await CreateTestProduct(20.00m);
        var productCommand = FunctionalTestData.GenerateCreateProductCommandWithPrice(20.00m);

        var saleItem = FunctionalTestData.GenerateCreateSaleItemCommand(productId, productCommand.Title, 3, 20.00m);
        var createSaleCommand = FunctionalTestData.GenerateCreateSaleCommandWithItems(new List<CreateSaleItemCommand> { saleItem });

        var createResponse = await Client.PostAsync("/api/sales",
            TestHelpers.CreateJsonContent(createSaleCommand));
        var createdSale = await TestHelpers.DeserializeApiResponse<CreateSaleResponse>(createResponse);

        // Act - Get the created sale
        var response = await Client.GetAsync($"/api/sales/{createdSale.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await TestHelpers.DeserializeApiResponse<GetSaleResponse>(response);
        result.Should().NotBeNull();
        result.Id.Should().Be(createdSale.Id);
        result.Customer.Should().Be(createSaleCommand.Customer);
        result.Branch.Should().Be(createSaleCommand.Branch);
        result.Items.Should().HaveCount(1);
        result.Items.First().ProductId.Should().Be(productId.ToString());
        result.Items.First().Quantity.Should().Be(3);
        result.Items.First().UnitPrice.Should().Be(20.00m);
        result.TotalAmount.Should().Be(60.00m); // 3 * 20.00, no discount for qty < 4
    }

    [Fact]
    public async Task GET_Sales_Should_Return_NotFound_For_NonExistent_Sale()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/sales/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task POST_Sales_Should_Return_BadRequest_For_Empty_SaleNumber()
    {
        // Arrange
        var productId = await CreateTestProduct(10.00m);
        var productCommand = FunctionalTestData.GenerateCreateProductCommandWithPrice(10.00m);

        var saleItem = FunctionalTestData.GenerateCreateSaleItemCommand(productId, productCommand.Title, 2, 10.00m);
        var createSaleCommand = FunctionalTestData.GenerateCreateSaleCommandWithEmptySaleNumber();
        createSaleCommand.Items = new List<CreateSaleItemCommand> { saleItem };

        // Act
        var response = await Client.PostAsync("/api/sales",
            TestHelpers.CreateJsonContent(createSaleCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}