using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using FluentAssertions;
using AutoMapper;
using FluentValidation;
using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;

namespace Ambev.DeveloperEvaluation.Unit.Application.Sales;

/// <summary>
/// Contains unit tests for the <see cref="CreateSaleHandler"/> class.
/// </summary>
public class CreateSaleHandlerTests
{
    private readonly ISaleRepository _saleRepositoryMock;
    private readonly IMapper _mapperMock;
    private readonly CreateSaleHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSaleHandlerTests"/> class.
    /// </summary>
    public CreateSaleHandlerTests()
    {
        _saleRepositoryMock = Substitute.For<ISaleRepository>();
        _mapperMock = Substitute.For<IMapper>();
        _handler = new CreateSaleHandler(_saleRepositoryMock, _mapperMock);
    }

    /// <summary>
    /// Tests that a valid CreateSaleCommand creates a sale successfully.
    /// </summary>
    [Fact(DisplayName = "Handle should create sale successfully when command is valid")]
    public async Task Handle_ValidCommand_CreatesSaleSuccessfully()
    {
        // Arrange
        var command = new CreateSaleCommand
        {
            SaleNumber = "SALE-001",
            Customer = "John Doe",
            Branch = "Main Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new CreateSaleItemCommand
                {
                    ProductId = "PROD-001",
                    ProductName = "Product 1",
                    UnitPrice = 10.00m,
                    Quantity = 2
                }
            }
        };

        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            SaleNumber = command.SaleNumber,
            Customer = command.Customer,
            Branch = command.Branch
        };

        var createdSale = new Sale
        {
            Id = Guid.NewGuid(),
            SaleNumber = command.SaleNumber,
            Customer = command.Customer,
            Branch = command.Branch
        };

        var expectedResult = new CreateSaleResult
        {
            Id = createdSale.Id,
            SaleNumber = createdSale.SaleNumber,
            TotalAmount = 0
        };

        _saleRepositoryMock.GetBySaleNumberAsync(command.SaleNumber, Arg.Any<CancellationToken>()).Returns((Sale?)null);
        _mapperMock.Map<Sale>(command).Returns(sale);
        _saleRepositoryMock.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>()).Returns(createdSale);
        _mapperMock.Map<CreateSaleResult>(createdSale).Returns(expectedResult);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedResult);
    }

    /// <summary>
    /// Tests that CreateSaleCommand throws ValidationException when validation fails.
    /// </summary>
    [Fact(DisplayName = "Handle should throw ValidationException when validation fails")]
    public async Task Handle_InvalidCommand_ThrowsValidationException()
    {
        // Arrange
        var command = new CreateSaleCommand
        {
            SaleNumber = "", // Invalid - empty sale number
            Customer = "",   // Invalid - empty customer
            Branch = "",     // Invalid - empty branch
            Items = new List<CreateSaleItemCommand>()
        };

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, CancellationToken.None))
            .Should()
            .ThrowAsync<ValidationException>();
    }

    /// <summary>
    /// Tests that CreateSaleCommand throws InvalidOperationException when sale number already exists.
    /// </summary>
    [Fact(DisplayName = "Handle should throw InvalidOperationException when sale number already exists")]
    public async Task Handle_DuplicateSaleNumber_ThrowsInvalidOperationException()
    {
        // Arrange
        var command = new CreateSaleCommand
        {
            SaleNumber = "SALE-001",
            Customer = "John Doe",
            Branch = "Main Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new CreateSaleItemCommand
                {
                    ProductId = "PROD-001",
                    ProductName = "Product 1",
                    UnitPrice = 10.00m,
                    Quantity = 2
                }
            }
        };

        var existingSale = new Sale
        {
            Id = Guid.NewGuid(),
            SaleNumber = command.SaleNumber
        };

        _saleRepositoryMock.GetBySaleNumberAsync(command.SaleNumber, Arg.Any<CancellationToken>()).Returns(existingSale);

        // Act & Assert
        await FluentActions
            .Invoking(() => _handler.Handle(command, CancellationToken.None))
            .Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage($"Sale with number {command.SaleNumber} already exists");
    }

    /// <summary>
    /// Tests that all dependencies are called with correct parameters.
    /// </summary>
    [Fact(DisplayName = "Handle should call dependencies with correct parameters")]
    public async Task Handle_ValidCommand_CallsDependenciesWithCorrectParameters()
    {
        // Arrange
        var command = new CreateSaleCommand
        {
            SaleNumber = "SALE-001",
            Customer = "John Doe",
            Branch = "Main Branch",
            Items = new List<CreateSaleItemCommand>
            {
                new CreateSaleItemCommand
                {
                    ProductId = "PROD-001",
                    ProductName = "Product 1",
                    UnitPrice = 10.00m,
                    Quantity = 2
                }
            }
        };

        var sale = new Sale();
        var createdSale = new Sale();
        var result = new CreateSaleResult();

        _saleRepositoryMock.GetBySaleNumberAsync(command.SaleNumber, Arg.Any<CancellationToken>()).Returns((Sale?)null);
        _mapperMock.Map<Sale>(command).Returns(sale);
        _saleRepositoryMock.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>()).Returns(createdSale);
        _mapperMock.Map<CreateSaleResult>(createdSale).Returns(result);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        await _saleRepositoryMock.Received(1).GetBySaleNumberAsync(command.SaleNumber, Arg.Any<CancellationToken>());
        _mapperMock.Received(1).Map<Sale>(command);
        await _saleRepositoryMock.Received(1).CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
        _mapperMock.Received(1).Map<CreateSaleResult>(createdSale);
    }
}