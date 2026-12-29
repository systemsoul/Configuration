using Intek_BackofficeConfig.Infrastructure.Customization;
using Intek_BackofficeConfig.Infrastructure.Customization.Handler;
using Intek_BackofficeConfig.Infrastructure.Customization.Options;
using Intek_BackofficeConfig.Infrastructure.Customization.Provider;
using Intek_BackofficeConfig.Application.Configuration;
using Intek_BackofficeConfig.Contracts.Models.Customization;
using Intek_BackofficeConfig.Infrastructure.Configurations;
using Intek_BackofficeConfig.Infrastructure.Caching;
using Intek_BackofficeConfig.Infrastructure.Persistence;
using Intek_BackofficeConfig.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;

using Intek_BackofficeConfig.Strategies.Navigation;

namespace Intek_BackofficeConfig.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<SettingOptions>(
            configuration.GetSection("Settings"));
        // services.Configure<DebugSettings>(
        //     configuration.GetSection("DebugSettings")
        // );

        // Client Config Strategies
        services.AddSingleton<IClientConfigStrategy, PnaConfigStrategy>();
        services.AddSingleton<IClientConfigStrategy, RefahConfigStrategy>();
        services.AddSingleton<IClientConfigStrategy, PecConfigStrategy>();
        services.AddSingleton<IClientConfigStrategy, IranKishConfigStrategy>();
        services.AddSingleton<IClientConfigStrategy, BNPLPnaConfigStrategy>();

        // User Customization
        services.AddHttpContextAccessor();

        services.AddScoped<ICurrentUserProvider, CurrentUserProvider>();

        services.Configure<CustomizationGroupsOptions>(
            configuration.GetSection("CustomizationGroups"));

        services.AddSingleton<ICustomizationGroupProvider, CustomizationGroupProvider>();

        services.AddScoped<
            IConfigCustomizationHandler,
            SearchBoxCustomizationHandler>();
        services.AddScoped<IConfigCustomizationHandler, ColumnCustomizationHandler>();

        services.AddScoped<
            IConfigCustomizationService,
            ConfigCustomizationService>();

        // Config Provider
        services.AddScoped<IConfigProvider, ConfigProvider>();

        // Navigation Strategies
        services.AddSingleton<IClientNavigationStrategy, IranKishNavigationStrategy>();
        services.AddSingleton<IClientNavigationStrategy, PnaNavigationStrategy>();
        services.AddSingleton<IClientNavigationStrategy, BNPLPnaNavigationStrategy>();
        services.AddSingleton<IClientNavigationStrategy, PecNavigationStrategy>();
        services.AddSingleton<IClientNavigationStrategy, RefahNavigationStrategy>();

        services.AddSingleton<INavigationProvider, NavigationProvider>();

        // Feature Column Service
        services.AddScoped<IFeatureColumnService, FeatureColumnService>();

        // Relational configuration persistence. SQL Server is the selected
        // provider; SQLite remains available for isolated local tests.
        services.Configure<DatabaseOptions>(configuration.GetSection("Database"));
        services.Configure<ConfigurationSeedOptions>(configuration.GetSection("Seed"));
        services.AddDbContext<ConfigurationDbContext>(options =>
        {
            var provider = configuration["Database:Provider"] ?? "SqlServer";
            var connectionString = configuration.GetConnectionString("Configuration");

            if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(connectionString))
                    throw new InvalidOperationException(
                        "ConnectionStrings:Configuration is required when Database:Provider=SqlServer. " +
                        "Set the ConnectionStrings__Configuration environment variable or user-secrets value.");
                options.UseSqlServer(connectionString);
            }
            else if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
            {
                options.UseSqlite(connectionString ?? "Data Source=configuration.db");
            }
            else
            {
                throw new InvalidOperationException($"Unsupported database provider '{provider}'.");
            }
        });

        services.AddMemoryCache();
        services.AddSingleton<IConfigurationCache, ConfigurationCache>();
        services.AddScoped<IFeatureActivationChecker, FeatureActivationChecker>();
        services.AddScoped<IConfigurationComposer, ConfigurationComposer>();
        services.AddScoped<IConfigurationResolver, ConfigurationResolver>();
        services.AddScoped<IClientConfigurationResolver, ClientConfigurationResolver>();
        services.AddScoped<IConfigurationSeeder, ConfigurationSeeder>();
        services.AddScoped<ConfigurationDatabaseInitializer>();

        return services;
    }
}