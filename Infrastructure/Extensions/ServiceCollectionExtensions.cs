using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Intek_BackofficeConfig.Application.Configuration;
using Intek_BackofficeConfig.Application.Customization;
using Intek_BackofficeConfig.Application.Customization.Handler;
using Intek_BackofficeConfig.Application.Customization.Options;
using Intek_BackofficeConfig.Application.Ports;
using Intek_BackofficeConfig.Application.Services;
using Intek_BackofficeConfig.Infrastructure.Configuration;
using Intek_BackofficeConfig.Infrastructure.Configurations;
using Intek_BackofficeConfig.Infrastructure.Customization;
using Intek_BackofficeConfig.Infrastructure.Services;
using Intek_BackofficeConfig.Infrastructure.Strategies.Navigation;

namespace Intek_BackofficeConfig.Infrastructure.Extensions;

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

        // Configuration catalog and resolver. The catalogs are in-memory adapters,
        // not a database repository or a database abstraction.
        services.AddSingleton<IFeatureCatalog, FeatureCatalog>();
        services.AddSingleton<IPspConfigurationCatalog, PspConfigurationCatalog>();
        services.AddSingleton<IPspMetadataProvider, PspRegistry>();
        services.AddSingleton<IConfigurationResolver, ConfigurationResolver>();
        services.AddScoped<IConfigProvider, ConfigProvider>();

        // Navigation strategies and provider
        services.AddSingleton<IClientNavigationStrategy, IranKishNavigationStrategy>();
        services.AddSingleton<IClientNavigationStrategy, PnaNavigationStrategy>();
        services.AddSingleton<IClientNavigationStrategy, BNPLPnaNavigationStrategy>();
        services.AddSingleton<IClientNavigationStrategy, PecNavigationStrategy>();
        services.AddSingleton<IClientNavigationStrategy, RefahNavigationStrategy>();
        services.AddSingleton<INavigationProvider, NavigationProvider>();

        // Feature column service
        services.AddScoped<IFeatureColumnService, FeatureColumnService>();

        return services;
    }
}
