using Intek_BackofficeConfig.Contracts.Models;
using Intek_BackofficeConfig.Contracts.Models.Customization;
using Intek_BackofficeConfig.Contracts.Provider;
using Intek_BackofficeConfig.Contracts.Strategies;

namespace Intek_BackofficeConfig.Services;

public sealed class ConfigProvider : IConfigProvider
{
    private readonly IDictionary<string, IClientConfigStrategy> _strategies;
    private readonly IConfigCustomizationService _customizationService;

    public ConfigProvider(
        IEnumerable<IClientConfigStrategy> strategies,
        IConfigCustomizationService customizationService)
    {
        _strategies = strategies.ToDictionary(
            x => x.ClientName,
            StringComparer.OrdinalIgnoreCase);

        _customizationService = customizationService;
    }

    public Config GetConfig(string clientName)
    {
        var config = GetStrategy(clientName).Build();

        _customizationService.Customize(config.Modules);

        return config;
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