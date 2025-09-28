using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.WebApi;

namespace Ambev.DeveloperEvaluation.Functional.Common;

/// <summary>
/// Base class for functional tests that provides a test server and database setup.
/// </summary>
public class FunctionalTestBase : IDisposable
{
    protected readonly WebApplicationFactory<Program> Factory;
    protected readonly HttpClient Client;

    /// <summary>
    /// Initializes a new instance of the FunctionalTestBase class.
    /// </summary>
    public FunctionalTestBase()
    {
        Factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove the existing DbContext registration
                    services.RemoveAll(typeof(DbContextOptions<DefaultContext>));
                    services.RemoveAll(typeof(DefaultContext));

                    // Add in-memory database for testing
                    services.AddDbContext<DefaultContext>(options =>
                        options.UseInMemoryDatabase(databaseName: "TestDatabase"));

                    // Build the service provider and create the database
                    var serviceProvider = services.BuildServiceProvider();
                    using var scope = serviceProvider.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<DefaultContext>();
                    context.Database.EnsureCreated();
                });

                builder.UseEnvironment("Testing");
            });

        Client = Factory.CreateClient();
    }

    /// <summary>
    /// Gets a scoped service from the test server's dependency injection container.
    /// </summary>
    /// <typeparam name="T">The type of service to retrieve.</typeparam>
    /// <returns>The requested service instance.</returns>
    protected T GetService<T>() where T : notnull
    {
        using var scope = Factory.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<T>();
    }

    /// <summary>
    /// Gets the test database context.
    /// </summary>
    /// <returns>The DefaultContext instance for testing.</returns>
    protected DefaultContext GetDbContext()
    {
        return GetService<DefaultContext>();
    }

    /// <summary>
    /// Cleans up resources used by the test.
    /// </summary>
    public virtual void Dispose()
    {
        Client?.Dispose();
        Factory?.Dispose();
    }
}