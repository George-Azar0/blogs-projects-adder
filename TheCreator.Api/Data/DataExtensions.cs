using Microsoft.EntityFrameworkCore;

namespace TheCreator.Api.Data;
// Provides extension methods for configuring and managing the database context in TheCreator application.
// The DataExtensions class contains methods to add the database context to the service collection and to apply any pending migrations to the database.
public static class DataExtensions
{// Adds the TheCreatorContext to the service collection with the specified connection string.
    public static void AddTheCreatorDb(
        this WebApplicationBuilder builder)
    { // Retrieves the connection string for the database from the configuration.
        var connectionString =
            builder.Configuration.GetConnectionString("TheCreator")
            ?? throw new InvalidOperationException(
                "Connection string 'TheCreator' was not found.");
// Configures the TheCreatorContext to use SQL Server with the specified connection string.
        builder.Services.AddDbContext<TheCreatorContext>(
            options => options.UseSqlServer(connectionString));
    }
// Applies any pending migrations to the database when the application starts.
    public static void MigrateDb(this WebApplication app)
    {  
        using var scope = app.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<TheCreatorContext>();

        db.Database.Migrate();
    }
}