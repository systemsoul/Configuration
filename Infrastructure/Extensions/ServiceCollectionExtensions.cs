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
using Configuration.Infrastructure.Services;
using Configuration.Infrastructure.Strategies.Navigation;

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
