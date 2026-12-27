using Intek_BackofficeConfig.Configuration;
using Intek_BackofficeConfig.Contracts.Models;
using Intek_BackofficeConfig.Contracts.Models.Customization;
using Intek_BackofficeConfig.Contracts.Provider;
using Intek_BackofficeConfig.Contracts.Strategies;

namespace Intek_BackofficeConfig.Services;

public sealed class ConfigProvider : IConfigProvider
{
    private readonly IDictionary<string, IClientConfigStrategy> _strategies;
    private readonly IConfigCustomizationService _customizationService;
    private readonly IConfigurationResolver _resolver;

    public ConfigProvider(
        IEnumerable<IClientConfigStrategy> strategies,
        IConfigCustomizationService customizationService)
        : this(strategies, customizationService, new ConfigurationResolver())
    {
    }

    public ConfigProvider(
        IEnumerable<IClientConfigStrategy> strategies,
        IConfigCustomizationService customizationService,
        IConfigurationResolver resolver)
    {
        _strategies = strategies.ToDictionary(
            x => x.ClientName,
            StringComparer.OrdinalIgnoreCase);

        _customizationService = customizationService;
        _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
    }

    public Config GetConfig(string clientName)
    {
        var config = GetStrategy(clientName).Build();
        var resolved = _resolver.Resolve(config);

        // customization پس ازcomposition و قبل از بازگشت پاسخ اعمال می‌شود،
        // بنابراین رفتار endpointهای موجود حفظ می‌شود.
        _customizationService.Customize(resolved.Configuration.Modules);

        return resolved.Configuration;
    }

    private IClientConfigStrategy GetStrategy(string clientName)
    {
        if (!_strategies.TryGetValue(clientName, out var strategy))
        {
            throw new InvalidOperationException(
                $"Client '{clientName}' not supported.");
        }

        return strategy;
    }
}