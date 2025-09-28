using System.Net;
using System.Net.Http;
using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Application.Users.GetUser;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Functional.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.GetUser;
using Bogus;
using FluentAssertions;
using Xunit;
using CreateUserResponse = Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser.CreateUserResponse;
using GetUserResponse = Ambev.DeveloperEvaluation.WebApi.Features.Users.GetUser.GetUserResponse;

namespace Ambev.DeveloperEvaluation.Functional.Controllers;

/// <summary>
/// Functional tests for User-related API endpoints.
/// </summary>
public class UsersControllerTests : FunctionalTestBase
{
    [Fact]
    public async Task POST_Users_Should_Create_User_Successfully()
    {
        // Arrange
        var faker = new Faker();
        var createUserCommand = new CreateUserCommand
        {
            Username = faker.Internet.UserName(),
            Email = faker.Internet.Email(),
            Phone = "+5511999999999", // Valid Brazilian phone format
            Password = "Password123!",  // Meets all password requirements
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        // Act
        var response = await Client.PostAsync("/api/users",
            TestHelpers.CreateJsonContent(createUserCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await TestHelpers.DeserializeApiResponse<CreateUserResponse>(response);
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.Email.Should().Be(createUserCommand.Email);
        result.Phone.Should().Be(createUserCommand.Phone);
        result.Role.Should().Be(createUserCommand.Role);
    }

    [Fact]
    public async Task POST_Users_Should_Return_BadRequest_For_Invalid_Email()
    {
        // Arrange
        var faker = new Faker();
        var createUserCommand = new CreateUserCommand
        {
            Username = faker.Internet.UserName(),
            Email = "invalid-email",
            Phone = "+5511987654321",
            Password = "ValidPassword123!",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        // Act
        var response = await Client.PostAsync("/api/users",
            TestHelpers.CreateJsonContent(createUserCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task POST_Users_Should_Return_BadRequest_For_Weak_Password()
    {
        // Arrange
        var faker = new Faker();
        var createUserCommand = new CreateUserCommand
        {
            Username = faker.Internet.UserName(),
            Email = faker.Internet.Email(),
            Phone = "+5511987654321",
            Password = "weak", // Too weak password
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        // Act
        var response = await Client.PostAsync("/api/users",
            TestHelpers.CreateJsonContent(createUserCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GET_Users_Should_Return_User_Successfully()
    {
        // Arrange - First create a user
        var faker = new Faker();
        var createUserCommand = new CreateUserCommand
        {
            Username = faker.Internet.UserName(),
            Email = faker.Internet.Email(),
            Phone = "+5511987654321",
            Password = "ValidPassword123!",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        var createResponse = await Client.PostAsync("/api/users",
            TestHelpers.CreateJsonContent(createUserCommand));
        var createdUser = await TestHelpers.DeserializeApiResponse<CreateUserResponse>(createResponse);

        // Act - Get the created user
        var response = await Client.GetAsync($"/api/users/{createdUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await TestHelpers.DeserializeApiResponse<GetUserResponse>(response);
        result.Should().NotBeNull();
        result.Id.Should().Be(createdUser.Id);
        result.Email.Should().Be(createUserCommand.Email);
        result.Phone.Should().Be(createUserCommand.Phone);
        result.Role.Should().Be(createUserCommand.Role);
    }

    [Fact]
    public async Task GET_Users_Should_Return_NotFound_For_NonExistent_User()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/users/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DELETE_Users_Should_Delete_User_Successfully()
    {
        // Arrange - First create a user
        var faker = new Faker();
        var createUserCommand = new CreateUserCommand
        {
            Username = faker.Internet.UserName(),
            Email = faker.Internet.Email(),
            Phone = "+5511987654321",
            Password = "ValidPassword123!",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        var createResponse = await Client.PostAsync("/api/users",
            TestHelpers.CreateJsonContent(createUserCommand));
        var createdUser = await TestHelpers.DeserializeApiResponse<CreateUserResponse>(createResponse);

        // Act - Delete the user
        var response = await Client.DeleteAsync($"/api/users/{createdUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify the user is actually deleted
        var getResponse = await Client.GetAsync($"/api/users/{createdUser.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DELETE_Users_Should_Return_NotFound_For_NonExistent_User()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/users/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task POST_Users_Should_Prevent_Duplicate_Username()
    {
        // Arrange - Create first user
        var faker = new Faker();
        var username = faker.Internet.UserName();
        var firstUserCommand = new CreateUserCommand
        {
            Username = username,
            Email = faker.Internet.Email(),
            Phone = "+5511987654321",
            Password = "ValidPassword123!",
            Role = UserRole.Customer
        };

        await Client.PostAsync("/api/users", TestHelpers.CreateJsonContent(firstUserCommand));

        // Create second user with same username but different email
        var secondUserCommand = new CreateUserCommand
        {
            Username = username, // Same username
            Email = faker.Internet.Email(),
            Phone = "+5511987654322",
            Password = "ValidPassword123!",
            Role = UserRole.Customer
        };

        // Act
        var response = await Client.PostAsync("/api/users",
            TestHelpers.CreateJsonContent(secondUserCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task POST_Users_Should_Prevent_Duplicate_Email()
    {
        // Arrange - Create first user
        var faker = new Faker();
        var email = faker.Internet.Email();
        var firstUserCommand = new CreateUserCommand
        {
            Username = faker.Internet.UserName(),
            Email = email,
            Phone = "+5511987654321",
            Password = "ValidPassword123!",
            Role = UserRole.Customer
        };

        await Client.PostAsync("/api/users", TestHelpers.CreateJsonContent(firstUserCommand));

        // Create second user with same email but different username
        var secondUserCommand = new CreateUserCommand
        {
            Username = faker.Internet.UserName(),
            Email = email, // Same email
            Phone = "+5511987654322",
            Password = "ValidPassword123!",
            Role = UserRole.Customer
        };

        // Act
        var response = await Client.PostAsync("/api/users",
            TestHelpers.CreateJsonContent(secondUserCommand));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
