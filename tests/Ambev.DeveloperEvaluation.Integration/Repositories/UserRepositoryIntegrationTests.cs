using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Integration.Common;
using Ambev.DeveloperEvaluation.Integration.TestData;
using Bogus;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Repositories;

public class UserRepositoryIntegrationTests : IntegrationTestBase
{
    private readonly IUserRepository _userRepository;

    public UserRepositoryIntegrationTests(IntegrationTestFixture fixture) : base(fixture)
    {
        _userRepository = Fixture.GetService<IUserRepository>();
    }

    [Fact]
    public async Task CreateAsync_Should_Save_User_To_Database()
    {
        // Arrange
        var user = IntegrationTestData.GenerateValidUser();

        // Act
        var createdUser = await _userRepository.CreateAsync(user, CancellationToken.None);

        // Assert
        createdUser.Should().NotBeNull();
        createdUser.Id.Should().Be(user.Id);
        createdUser.Username.Should().Be(user.Username);
        createdUser.Email.Should().Be(user.Email);
        createdUser.Phone.Should().Be(user.Phone);
        createdUser.Status.Should().Be(UserStatus.Active);
        createdUser.Role.Should().Be(UserRole.Customer);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_User_When_Exists()
    {
        // Arrange
        var user = IntegrationTestData.GenerateValidUser();

        await _userRepository.CreateAsync(user, CancellationToken.None);

        // Act
        var retrievedUser = await _userRepository.GetByIdAsync(user.Id, CancellationToken.None);

        // Assert
        retrievedUser.Should().NotBeNull();
        retrievedUser!.Id.Should().Be(user.Id);
        retrievedUser.Username.Should().Be(user.Username);
        retrievedUser.Email.Should().Be(user.Email);
        retrievedUser.Status.Should().Be(user.Status);
        retrievedUser.Role.Should().Be(user.Role);
    }

    [Fact]
    public async Task GetByEmailAsync_Should_Return_User_When_Email_Exists()
    {
        // Arrange
        var user = IntegrationTestData.GenerateValidUser();

        await _userRepository.CreateAsync(user, CancellationToken.None);

        // Act
        var retrievedUser = await _userRepository.GetByEmailAsync(user.Email, CancellationToken.None);

        // Assert
        retrievedUser.Should().NotBeNull();
        retrievedUser!.Id.Should().Be(user.Id);
        retrievedUser.Username.Should().Be(user.Username);
        retrievedUser.Email.Should().Be(user.Email);
    }

    [Fact]
    public async Task GetByEmailAsync_Should_Return_Null_When_Email_Not_Exists()
    {
        // Arrange
        var faker = new Faker();
        var nonExistentEmail = faker.Internet.Email();

        // Act
        var result = await _userRepository.GetByEmailAsync(nonExistentEmail, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_Should_Remove_User_From_Database()
    {
        // Arrange
        var user = IntegrationTestData.GenerateValidUser();

        await _userRepository.CreateAsync(user, CancellationToken.None);

        // Act
        var deleteResult = await _userRepository.DeleteAsync(user.Id, CancellationToken.None);

        // Assert
        deleteResult.Should().BeTrue();

        // Verify user is deleted
        var retrievedUser = await _userRepository.GetByIdAsync(user.Id, CancellationToken.None);
        retrievedUser.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_Should_Modify_User_Information()
    {
        // Arrange
        var faker = new Faker();
        var user = IntegrationTestData.GenerateValidUser();

        await _userRepository.CreateAsync(user, CancellationToken.None);

        // Modify user data using Bogus
        var newUsername = faker.Internet.UserName();
        user.Username = newUsername;
        user.Status = UserStatus.Suspended;
        user.Role = UserRole.Admin;

        // Act
        var updatedUser = await _userRepository.UpdateAsync(user, CancellationToken.None);

        // Assert
        updatedUser.Should().NotBeNull();
        updatedUser.Username.Should().Be(newUsername);
        updatedUser.Status.Should().Be(UserStatus.Suspended);
        updatedUser.Role.Should().Be(UserRole.Admin);

        // Verify in database
        var retrievedUser = await _userRepository.GetByIdAsync(user.Id, CancellationToken.None);
        retrievedUser!.Username.Should().Be(newUsername);
        retrievedUser.Status.Should().Be(UserStatus.Suspended);
        retrievedUser.Role.Should().Be(UserRole.Admin);
    }
}