using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Configuration.Application.Configuration;
using Configuration.Application.Customization;
using Configuration.Application.Customization.Handler;
using Configuration.Application.Customization.Options;
using Configuration.Application.Ports;
using Configuration.Application.Services;
using Configuration.Infrastructure.Configuration;
using Configuration.Infrastructure.Configurations;
using Configuration.Infrastructure.Customization;
using Configuration.Infrastructure.Persistence;
using Configuration.Infrastructure.Services;

namespace Configuration.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<SettingOptions>(
            configuration.GetSection("Settings"));

        // User customization
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserProvider, CurrentUserProvider>();

        services.Configure<CustomizationGroupsOptions>(
            configuration.GetSection("CustomizationGroups"));

        services.AddSingleton<ICustomizationGroupProvider, CustomizationGroupProvider>();
        services.AddScoped<IConfigCustomizationHandler, SearchBoxCustomizationHandler>();
        services.AddScoped<IConfigCustomizationHandler, ColumnCustomizationHandler>();
        services.AddScoped<IConfigCustomizationService, ConfigCustomizationService>();

        var connectionString = configuration.GetConnectionString("Configuration");
        services.AddDbContext<ConfigurationDbContext>(options =>
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Configure the SQL Server connection string as 'ConnectionStrings:Configuration' " +
                    "or the ConnectionStrings__Configuration environment variable.");
            }

            options.UseSqlServer(
                connectionString,
                sql => sql.MigrationsAssembly(typeof(ConfigurationDbContext).Assembly.FullName));
        });

        // Database-backed configuration catalog and resolver.
        services.AddScoped<IConfigurationCatalog, DatabaseConfigurationCatalog>();
        services.AddScoped<IPspMetadataProvider, DatabasePspMetadataProvider>();
        services.AddScoped<IConfigurationResolver, ConfigurationResolver>();
        services.AddScoped<IConfigProvider, ConfigProvider>();
        services.AddScoped<ConfigurationDatabaseSeeder>();

        // Database-backed navigation provider.
        services.AddScoped<INavigationProvider, DatabaseNavigationProvider>();

        // Feature column service
        services.AddScoped<IFeatureColumnService, FeatureColumnService>();

        return services;
    }
}
