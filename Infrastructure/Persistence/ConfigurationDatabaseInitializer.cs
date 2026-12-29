using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Intek_BackofficeConfig.Infrastructure.Configurations;
using Intek_BackofficeConfig.Infrastructure.Persistence.Seeding;

namespace Intek_BackofficeConfig.Infrastructure.Persistence;

public sealed class ConfigurationDatabaseInitializer
{
    private readonly ConfigurationDbContext _db;
    private readonly IConfigurationSeeder _seeder;
    private readonly DatabaseOptions _options;

    public ConfigurationDatabaseInitializer(
        ConfigurationDbContext db,
        IConfigurationSeeder seeder,
        IOptions<DatabaseOptions> options)
    {
        _db = db;
        _seeder = seeder;
        _options = options.Value;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_options.AutoCreate)
            await _db.Database.EnsureCreatedAsync(cancellationToken);
        else
            await _db.Database.MigrateAsync(cancellationToken);

        await _seeder.SeedAsync(cancellationToken);
    }
}
