using Xunit;
using FluentAssertions;
using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Application.TestData;

namespace Ambev.DeveloperEvaluation.Unit.Application.Products;

/// <summary>
/// Contains unit tests for the <see cref="CreateProductValidator"/> class.
/// </summary>
public class CreateProductValidatorTests
{
    private readonly CreateProductValidator _validator;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateProductValidatorTests"/> class.
    /// </summary>
    public CreateProductValidatorTests()
    {
        _validator = new CreateProductValidator();
    }

    /// <summary>
    /// Tests that validation succeeds when provided with valid product data.
    /// </summary>
    [Fact(DisplayName = "Should have no validation errors when command is valid")]
    public void Validate_ValidCommand_ShouldNotHaveValidationErrors()
    {
        // Arrange
        var command = ProductTestData.GenerateValidCreateCommand();

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    /// <summary>
    /// Tests that validation fails when title is empty or null.
    /// </summary>
    [Theory(DisplayName = "Should have validation error when title is invalid")]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_InvalidTitle_ShouldHaveValidationError(string title)
    {
        // Arrange
        var command = ProductTestData.GenerateValidCreateCommand();
        command.Title = title; // Set invalid title for test

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(CreateProductCommand.Title));
    }

    /// <summary>
    /// Tests that validation fails when title is too long.
    /// </summary>
    [Fact(DisplayName = "Should have validation error when title is too long")]
    public void Validate_TitleTooLong_ShouldHaveValidationError()
    {
        // Arrange
        var longTitle = new string('a', 201); // 201 characters
        var command = ProductTestData.GenerateValidCreateCommand();
        command.Title = longTitle; // Set too long title for test

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(CreateProductCommand.Title));
    }

    /// <summary>
    /// Tests that validation fails when price is zero or negative.
    /// </summary>
    [Theory(DisplayName = "Should have validation error when price is invalid")]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10.50)]
    public void Validate_InvalidPrice_ShouldHaveValidationError(decimal price)
    {
        // Arrange
        var command = ProductTestData.GenerateValidCreateCommand();
        command.Price = price; // Set invalid price for test

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(CreateProductCommand.Price));
    }

    /// <summary>
    /// Tests that validation fails when description is empty.
    /// </summary>
    [Theory(DisplayName = "Should have validation error when description is empty")]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_EmptyDescription_ShouldHaveValidationError(string description)
    {
        // Arrange
        var command = ProductTestData.GenerateValidCreateCommand();
        command.Description = description; // Set invalid description for test

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(CreateProductCommand.Description));
    }

    /// <summary>
    /// Tests that validation fails when description is too long.
    /// </summary>
    [Fact(DisplayName = "Should have validation error when description is too long")]
    public void Validate_DescriptionTooLong_ShouldHaveValidationError()
    {
        // Arrange
        var longDescription = new string('a', 1001); // 1001 characters
        var command = ProductTestData.GenerateValidCreateCommand();
        command.Description = longDescription; // Set too long description for test

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(CreateProductCommand.Description));
    }

    /// <summary>
    /// Tests that validation fails when category is empty.
    /// </summary>
    [Theory(DisplayName = "Should have validation error when category is empty")]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_EmptyCategory_ShouldHaveValidationError(string category)
    {
        // Arrange
        var command = ProductTestData.GenerateValidCreateCommand();
        command.Category = category; // Set invalid category for test

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(CreateProductCommand.Category));
    }

    /// <summary>
    /// Tests that validation fails when image URL is empty.
    /// </summary>
    [Theory(DisplayName = "Should have validation error when image is empty")]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_EmptyImage_ShouldHaveValidationError(string image)
    {
        // Arrange
        var command = ProductTestData.GenerateValidCreateCommand();
        command.Image = image; // Set invalid image for test

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(CreateProductCommand.Image));
    }

    /// <summary>
    /// Tests that validation fails when rating is null.
    /// </summary>
    [Fact(DisplayName = "Should have validation error when rating is null")]
    public void Validate_NullRating_ShouldHaveValidationError()
    {
        // Arrange
        var command = ProductTestData.GenerateValidCreateCommand();
        command.Rating = null!; // Set null rating for test

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(CreateProductCommand.Rating));
    }

    /// <summary>
    /// Tests that validation fails when rating rate is invalid.
    /// </summary>
    [Theory(DisplayName = "Should have validation error when rating rate is invalid")]
    [InlineData(-0.1)]
    [InlineData(5.1)]
    [InlineData(10)]
    public void Validate_InvalidRatingRate_ShouldHaveValidationError(decimal rate)
    {
        // Arrange
        var command = ProductTestData.GenerateValidCreateCommand();
        command.Rating = new ProductRating { Rate = rate, Count = 10 }; // Set invalid rate for test

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Rating.Rate");
    }

    /// <summary>
    /// Tests that validation fails when rating count is negative.
    /// </summary>
    [Theory(DisplayName = "Should have validation error when rating count is negative")]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Validate_NegativeRatingCount_ShouldHaveValidationError(int count)
    {
        // Arrange
        var command = ProductTestData.GenerateValidCreateCommand();
        command.Rating = new ProductRating { Rate = 4.5m, Count = count }; // Set invalid count for test

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Rating.Count");
    }
}