using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Configuration.Infrastructure.Persistence;

/// <summary>
/// Applies Code First migrations and the initial seed for the configured
/// SQL Server connection. Presentation only calls this composition-root helper.
/// </summary>
public static class ConfigurationDatabaseInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString("Configuration");
        if (string.IsNullOrWhiteSpace(connectionString) ||
            !configuration.GetValue("Database:AutoInitialize", true))
        {
            return;
        }

        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ConfigurationDbContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);

        var seeder = scope.ServiceProvider.GetRequiredService<ConfigurationDatabaseSeeder>();
        await seeder.SeedAsync(cancellationToken);
    }
}
