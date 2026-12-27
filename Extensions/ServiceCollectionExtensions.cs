using Intek_BackofficeConfig.Application.Customization;
using Intek_BackofficeConfig.Application.Customization.Handler;
using Intek_BackofficeConfig.Application.Customization.Options;
using Intek_BackofficeConfig.Application.Customization.Provider;
using Intek_BackofficeConfig.Configuration;
using Intek_BackofficeConfig.Contracts.Models.Customization;
using Intek_BackofficeConfig.Infrastructure.Configurations;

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

        // Configuration Resolver و Config Provider
        services.AddSingleton<IConfigurationResolver, ConfigurationResolver>();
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

        return services;
    }
}