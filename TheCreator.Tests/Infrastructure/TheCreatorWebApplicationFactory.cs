
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TheCreator.Api.Data;
using Xunit;

namespace TheCreator.Tests.Infrastructure;

public class TheCreatorWebApplicationFactory
    : WebApplicationFactory<Program>
{
   private static readonly string TestConnectionString =
    Environment.GetEnvironmentVariable("THECREATOR_TEST_CONNECTION")
    ?? "Server=.\\SQLEXPRESS;Database=TheCreatorTestDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
// Override the default configuration for the web host to use a test database and seed test users.
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Test-only configuration for the Identity seeder.
        builder.ConfigureAppConfiguration((context, config) =>
        {
            var settings = new Dictionary<string, string?>
            {
                ["IdentitySeed:Users:Gast:Email"] = "gast-test@example.com",
                ["IdentitySeed:Users:Gast:Password"] = "TestGast123!",

                ["IdentitySeed:Users:Editor:Email"] = "editor-test@example.com",
                ["IdentitySeed:Users:Editor:Password"] = "TestEditor123!",

                ["IdentitySeed:Users:Admin:Email"] = "admin-test@example.com",
                ["IdentitySeed:Users:Admin:Password"] = "TestAdmin123!"
            };

            config.AddInMemoryCollection(settings);
        });

        // Explicitly replace the application's database registration.
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<TheCreatorContext>();
            services.RemoveAll<DbContextOptions<TheCreatorContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<TheCreatorContext>>();

            services.AddDbContext<TheCreatorContext>(options =>
                options.UseSqlServer(TestConnectionString));
        });
    }
}

public class TestDatabaseTests
{
    [Fact]
    public void TestDatabase_UsesTheCreatorTestDb()
    {
        // Arrange
        using var factory = new TheCreatorWebApplicationFactory();
        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<TheCreatorContext>();

        // Act
        var databaseName = db.Database.GetDbConnection().Database;

        // Assert
        Assert.Equal("TheCreatorTestDb", databaseName);
    }
}
