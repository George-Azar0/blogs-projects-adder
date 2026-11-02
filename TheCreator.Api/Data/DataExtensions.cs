using Microsoft.EntityFrameworkCore;

namespace TheCreator.Api.Data;

public static class DataExtensions
{
    public static void AddTheCreatorDb(
        this WebApplicationBuilder builder)
    {
        var connectionString =
            builder.Configuration.GetConnectionString("TheCreator")
            ?? throw new InvalidOperationException(
                "Connection string 'TheCreator' was not found.");

        builder.Services.AddDbContext<TheCreatorContext>(
            options => options.UseSqlServer(connectionString));
    }

    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<TheCreatorContext>();

        db.Database.Migrate();
    }
}