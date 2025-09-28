using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Integration.Common;
using Ambev.DeveloperEvaluation.Integration.TestData;
using Bogus;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Repositories;

/// <summary>
/// Integration tests for SaleRepository
/// Tests the repository operations with real Entity Framework operations
/// </summary>
public class SaleRepositoryIntegrationTests : IntegrationTestBase
{
    private readonly ISaleRepository _saleRepository;

    public SaleRepositoryIntegrationTests(IntegrationTestFixture fixture) : base(fixture)
    {
        _saleRepository = Fixture.GetService<ISaleRepository>();
    }

    [Fact]
    public async Task CreateAsync_Should_Save_Sale_To_Database()
    {
        // Arrange
        var sale = IntegrationTestData.GenerateValidSale();
        var saleItem = IntegrationTestData.GenerateValidSaleItem();
        sale.AddItem(saleItem);

        // Act
        var createdSale = await _saleRepository.CreateAsync(sale, CancellationToken.None);

        // Assert
        createdSale.Should().NotBeNull();
        createdSale.Id.Should().Be(sale.Id);
        createdSale.SaleNumber.Should().Be(sale.SaleNumber);
        createdSale.Customer.Should().Be(sale.Customer);
        createdSale.Branch.Should().Be(sale.Branch);
        createdSale.Status.Should().Be(SaleStatus.Active);
        createdSale.Items.Should().HaveCount(1);
        createdSale.Items.First().ProductId.Should().Be(sale.Items.First().ProductId);
        createdSale.Items.First().ProductName.Should().Be(sale.Items.First().ProductName);
        createdSale.Items.First().Quantity.Should().Be(sale.Items.First().Quantity);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Sale_When_Exists()
    {
        // Arrange
        var sale = IntegrationTestData.GenerateValidSale();
        var saleItem = IntegrationTestData.GenerateValidSaleItem();
        sale.AddItem(saleItem);
        await _saleRepository.CreateAsync(sale, CancellationToken.None);

        // Act
        var retrievedSale = await _saleRepository.GetByIdAsync(sale.Id, CancellationToken.None);

        // Assert
        retrievedSale.Should().NotBeNull();
        retrievedSale!.Id.Should().Be(sale.Id);
        retrievedSale.SaleNumber.Should().Be(sale.SaleNumber);
        retrievedSale.Customer.Should().Be(sale.Customer);
        retrievedSale.Branch.Should().Be(sale.Branch);
        retrievedSale.Status.Should().Be(SaleStatus.Active);
        retrievedSale.Items.Should().HaveCount(1);
        retrievedSale.Items.First().ProductId.Should().Be(sale.Items.First().ProductId);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Null_When_Sale_Not_Exists()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _saleRepository.GetByIdAsync(nonExistentId, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetBySaleNumberAsync_Should_Return_Sale_When_Exists()
    {
        // Arrange
        var uniqueSaleNumber = IntegrationTestData.GenerateUniqueIdentifier("SALE");
        var sale = IntegrationTestData.GenerateSaleWithNumber(uniqueSaleNumber);
        var saleItem = IntegrationTestData.GenerateValidSaleItem();
        sale.AddItem(saleItem);
        await _saleRepository.CreateAsync(sale, CancellationToken.None);

        // Act
        var retrievedSale = await _saleRepository.GetBySaleNumberAsync(uniqueSaleNumber, CancellationToken.None);

        // Assert
        retrievedSale.Should().NotBeNull();
        retrievedSale!.SaleNumber.Should().Be(uniqueSaleNumber);
        retrievedSale.Customer.Should().Be(sale.Customer);
        retrievedSale.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetBySaleNumberAsync_Should_Return_Null_When_Sale_Not_Exists()
    {
        // Arrange
        var nonExistentSaleNumber = IntegrationTestData.GenerateUniqueIdentifier("NONEXISTENT");

        // Act
        var result = await _saleRepository.GetBySaleNumberAsync(nonExistentSaleNumber, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_Should_Modify_Sale_Information()
    {
        // Arrange
        var faker = new Faker();
        var sale = IntegrationTestData.GenerateValidSale();
        var saleItem = IntegrationTestData.GenerateValidSaleItem();
        sale.AddItem(saleItem);
        await _saleRepository.CreateAsync(sale, CancellationToken.None);

        // Modify sale data using Bogus
        var newCustomer = faker.Person.FullName;
        sale.Customer = newCustomer;
        sale.Status = SaleStatus.Cancelled;
        sale.UpdatedAt = DateTime.UtcNow;

        // Act
        var updatedSale = await _saleRepository.UpdateAsync(sale, CancellationToken.None);

        // Assert
        updatedSale.Should().NotBeNull();
        updatedSale.Customer.Should().Be(newCustomer);
        updatedSale.Status.Should().Be(SaleStatus.Cancelled);
        updatedSale.UpdatedAt.Should().NotBeNull();

        // Verify in database
        var retrievedSale = await _saleRepository.GetByIdAsync(sale.Id, CancellationToken.None);
        retrievedSale!.Customer.Should().Be(newCustomer);
        retrievedSale.Status.Should().Be(SaleStatus.Cancelled);
    }

    [Fact]
    public async Task DeleteAsync_Should_Remove_Sale_From_Database()
    {
        // Arrange
        var sale = IntegrationTestData.GenerateValidSale();
        var saleItem = IntegrationTestData.GenerateValidSaleItem();
        sale.AddItem(saleItem);
        await _saleRepository.CreateAsync(sale, CancellationToken.None);

        // Act
        var deleteResult = await _saleRepository.DeleteAsync(sale.Id, CancellationToken.None);

        // Assert
        deleteResult.Should().BeTrue();

        // Verify sale is deleted (including cascade delete of items)
        var retrievedSale = await _saleRepository.GetByIdAsync(sale.Id, CancellationToken.None);
        retrievedSale.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_Should_Return_False_When_Sale_Not_Exists()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var deleteResult = await _saleRepository.DeleteAsync(nonExistentId, CancellationToken.None);

        // Assert
        deleteResult.Should().BeFalse();
    }

    [Fact]
    public async Task GetAllAsync_Should_Return_Sales_With_Pagination()
    {
        // Arrange - Create multiple sales with unique identifiers using Bogus
        var uniquePrefix = IntegrationTestData.GenerateUniqueIdentifier("PAGINATION");
        var sales = new List<Sale>();

        for (int i = 1; i <= 3; i++)
        {
            var sale = IntegrationTestData.GenerateValidSale();
            sale.SaleNumber = $"{uniquePrefix}_SALE_{i}";
            sale.Customer = $"{uniquePrefix}_Customer_{i}";

            var saleItem = IntegrationTestData.GenerateValidSaleItem();
            sale.AddItem(saleItem);
            sales.Add(sale);
            await _saleRepository.CreateAsync(sale, CancellationToken.None);
        }

        // Act
        var paginatedSales = await _saleRepository.GetAllAsync(1, 10, null, CancellationToken.None);

        // Assert
        paginatedSales.Should().NotBeNull();
        var salesList = paginatedSales.ToList();
        salesList.Should().NotBeEmpty();

        // Verify our test sales are included
        var testSales = salesList.Where(s => s.SaleNumber.StartsWith(uniquePrefix)).ToList();
        testSales.Should().HaveCount(3);
        testSales.Should().OnlyContain(s => s.Customer.StartsWith(uniquePrefix));
    }

    [Fact]
    public async Task GetTotalCountAsync_Should_Return_Correct_Count()
    {
        // Arrange - Get initial count
        var initialCount = await _saleRepository.GetTotalCountAsync(CancellationToken.None);

        // Create a test sale using Bogus
        var sale = IntegrationTestData.GenerateValidSale();
        var saleItem = IntegrationTestData.GenerateValidSaleItem();
        sale.AddItem(saleItem);
        await _saleRepository.CreateAsync(sale, CancellationToken.None);

        // Act
        var newCount = await _saleRepository.GetTotalCountAsync(CancellationToken.None);

        // Assert
        newCount.Should().Be(initialCount + 1);
    }
}