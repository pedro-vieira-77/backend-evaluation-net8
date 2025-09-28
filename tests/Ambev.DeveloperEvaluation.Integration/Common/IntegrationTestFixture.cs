using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Common;

public class IntegrationTestFixture : IDisposable
{
    public IServiceProvider ServiceProvider { get; private set; }

    public IntegrationTestFixture()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);

        ServiceProvider = services.BuildServiceProvider();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // Configuration
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                {"ConnectionStrings:DefaultConnection", "Server=(localdb)\\mssqllocaldb;Database=AmbevIntegrationTests;Trusted_Connection=true;MultipleActiveResultSets=true"}
            })
            .Build();

        services.AddSingleton<IConfiguration>(configuration);

        // Logging
        services.AddLogging(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Warning));

        // Database - Using In-Memory for integration tests (new for each context)
        services.AddDbContext<DefaultContext>(options =>
            options.UseInMemoryDatabase(databaseName: $"IntegrationTestDb_{Guid.NewGuid()}"));

        // Repository registrations
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ISaleRepository, SaleRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
    }

    public T GetService<T>() where T : notnull
    {
        return ServiceProvider.GetRequiredService<T>();
    }

    public void Dispose()
    {
        (ServiceProvider as IDisposable)?.Dispose();
        GC.SuppressFinalize(this);
    }
}

public class IntegrationTestBase : IClassFixture<IntegrationTestFixture>, IDisposable
{
    protected readonly IntegrationTestFixture Fixture;

    public IntegrationTestBase(IntegrationTestFixture fixture)
    {
        Fixture = fixture;
    }

    public void Dispose()
    {
        // No cleanup needed - each test uses a fresh context
        GC.SuppressFinalize(this);
    }
}