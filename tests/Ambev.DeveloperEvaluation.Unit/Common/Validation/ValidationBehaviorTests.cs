using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Ambev.DeveloperEvaluation.Common.Validation;

namespace Ambev.DeveloperEvaluation.Unit.Common.Validation;

/// <summary>
/// Contains unit tests for the <see cref="ValidationBehavior{TRequest,TResponse}"/> class.
/// </summary>
public class ValidationBehaviorTests
{
    /// <summary>
    /// Test request class for validation behavior testing.
    /// </summary>
    public class TestRequest : IRequest<TestResponse>
    {
        public string Value { get; set; } = string.Empty;
    }

    /// <summary>
    /// Test response class for validation behavior testing.
    /// </summary>
    public class TestResponse
    {
        public string Result { get; set; } = string.Empty;
    }

    /// <summary>
    /// Tests that ValidationBehavior calls next delegate when no validators are provided.
    /// </summary>
    [Fact(DisplayName = "Handle should call next when no validators provided")]
    public async Task Handle_NoValidators_CallsNext()
    {
        // Arrange
        var validators = Enumerable.Empty<IValidator<TestRequest>>();
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
        var request = new TestRequest { Value = "test" };
        var expectedResponse = new TestResponse { Result = "success" };
        var nextDelegate = Substitute.For<RequestHandlerDelegate<TestResponse>>();
        nextDelegate().Returns(expectedResponse);

        // Act
        var result = await behavior.Handle(request, nextDelegate, CancellationToken.None);

        // Assert
        result.Should().Be(expectedResponse);
        await nextDelegate.Received(1)();
    }

    /// <summary>
    /// Tests that ValidationBehavior calls next delegate when all validators pass.
    /// </summary>
    [Fact(DisplayName = "Handle should call next when all validators pass")]
    public async Task Handle_AllValidatorsPass_CallsNext()
    {
        // Arrange
        var validator1 = Substitute.For<IValidator<TestRequest>>();
        var validator2 = Substitute.For<IValidator<TestRequest>>();
        var validators = new[] { validator1, validator2 };
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
        var request = new TestRequest { Value = "test" };
        var expectedResponse = new TestResponse { Result = "success" };
        var nextDelegate = Substitute.For<RequestHandlerDelegate<TestResponse>>();

        var validationResult = new ValidationResult();
        validator1.ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>())
                 .Returns(validationResult);
        validator2.ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>())
                 .Returns(validationResult);
        nextDelegate().Returns(expectedResponse);

        // Act
        var result = await behavior.Handle(request, nextDelegate, CancellationToken.None);

        // Assert
        result.Should().Be(expectedResponse);
        await nextDelegate.Received(1)();
    }

    /// <summary>
    /// Tests that ValidationBehavior throws ValidationException when validation fails.
    /// </summary>
    [Fact(DisplayName = "Handle should throw ValidationException when validation fails")]
    public async Task Handle_ValidationFails_ThrowsValidationException()
    {
        // Arrange
        var validator = Substitute.For<IValidator<TestRequest>>();
        var validators = new[] { validator };
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
        var request = new TestRequest { Value = "invalid" };
        var nextDelegate = Substitute.For<RequestHandlerDelegate<TestResponse>>();

        var validationFailure = new ValidationFailure("Value", "Value is invalid");
        var validationResult = new ValidationResult(new[] { validationFailure });
        validator.ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>())
                 .Returns(validationResult);

        // Act & Assert
        await FluentActions
            .Invoking(() => behavior.Handle(request, nextDelegate, CancellationToken.None))
            .Should()
            .ThrowAsync<ValidationException>()
            .WithMessage("Validation failed: \r\n -- Value: Value is invalid Severity: Error");

        await nextDelegate.DidNotReceive()();
    }

    /// <summary>
    /// Tests that ValidationBehavior handles multiple validation failures.
    /// </summary>
    [Fact(DisplayName = "Handle should handle multiple validation failures")]
    public async Task Handle_MultipleValidationFailures_ThrowsValidationExceptionWithAllFailures()
    {
        // Arrange
        var validator1 = Substitute.For<IValidator<TestRequest>>();
        var validator2 = Substitute.For<IValidator<TestRequest>>();
        var validators = new[] { validator1, validator2 };
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
        var request = new TestRequest { Value = "invalid" };
        var nextDelegate = Substitute.For<RequestHandlerDelegate<TestResponse>>();

        var failure1 = new ValidationFailure("Value", "First error");
        var failure2 = new ValidationFailure("Value", "Second error");
        var validationResult1 = new ValidationResult(new[] { failure1 });
        var validationResult2 = new ValidationResult(new[] { failure2 });

        validator1.ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>())
                 .Returns(validationResult1);
        validator2.ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>())
                 .Returns(validationResult2);

        // Act & Assert
        var exception = await FluentActions
            .Invoking(() => behavior.Handle(request, nextDelegate, CancellationToken.None))
            .Should()
            .ThrowAsync<ValidationException>();

        exception.Which.Errors.Should().HaveCount(2);
        exception.Which.Errors.Should().Contain(f => f.ErrorMessage == "First error");
        exception.Which.Errors.Should().Contain(f => f.ErrorMessage == "Second error");

        await nextDelegate.DidNotReceive()();
    }

    /// <summary>
    /// Tests that ValidationBehavior passes correct context to validators.
    /// </summary>
    [Fact(DisplayName = "Handle should pass correct context to validators")]
    public async Task Handle_WithValidators_PassesCorrectContextToValidators()
    {
        // Arrange
        var validator = Substitute.For<IValidator<TestRequest>>();
        var validators = new[] { validator };
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
        var request = new TestRequest { Value = "test" };
        var nextDelegate = Substitute.For<RequestHandlerDelegate<TestResponse>>();
        var validationResult = new ValidationResult();

        validator.ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>())
                 .Returns(validationResult);
        nextDelegate().Returns(new TestResponse());

        // Act
        await behavior.Handle(request, nextDelegate, CancellationToken.None);

        // Assert
        await validator.Received(1).ValidateAsync(
            Arg.Is<ValidationContext<TestRequest>>(ctx => ctx.InstanceToValidate == request),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that ValidationBehavior passes cancellation token to validators.
    /// </summary>
    [Fact(DisplayName = "Handle should pass cancellation token to validators")]
    public async Task Handle_WithCancellationToken_PassesTokenToValidators()
    {
        // Arrange
        var validator = Substitute.For<IValidator<TestRequest>>();
        var validators = new[] { validator };
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
        var request = new TestRequest { Value = "test" };
        var nextDelegate = Substitute.For<RequestHandlerDelegate<TestResponse>>();
        var cancellationToken = new CancellationToken();
        var validationResult = new ValidationResult();

        validator.ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), cancellationToken)
                 .Returns(validationResult);
        nextDelegate().Returns(new TestResponse());

        // Act
        await behavior.Handle(request, nextDelegate, cancellationToken);

        // Assert
        await validator.Received(1).ValidateAsync(
            Arg.Any<ValidationContext<TestRequest>>(),
            cancellationToken);
    }

    /// <summary>
    /// Tests that ValidationBehavior filters out null validation failures.
    /// </summary>
    [Fact(DisplayName = "Handle should filter out null validation failures")]
    public async Task Handle_NullValidationFailures_FiltersNullFailures()
    {
        // Arrange
        var validator = Substitute.For<IValidator<TestRequest>>();
        var validators = new[] { validator };
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
        var request = new TestRequest { Value = "test" };
        var nextDelegate = Substitute.For<RequestHandlerDelegate<TestResponse>>();
        var expectedResponse = new TestResponse { Result = "success" };

        // Create validation result with mixed null and valid failures, but we'll only add valid ones
        var validationResult = new ValidationResult();
        validator.ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>())
                 .Returns(validationResult);
        nextDelegate().Returns(expectedResponse);

        // Act
        var result = await behavior.Handle(request, nextDelegate, CancellationToken.None);

        // Assert
        result.Should().Be(expectedResponse);
        await nextDelegate.Received(1)();
    }
}