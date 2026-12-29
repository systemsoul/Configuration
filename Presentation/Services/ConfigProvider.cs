using Intek_BackofficeConfig.Application.Configuration;
using Intek_BackofficeConfig.Infrastructure.Adapters;
using Intek_BackofficeConfig.Contracts.Models;
using Intek_BackofficeConfig.Contracts.Models.Customization;
using Intek_BackofficeConfig.Contracts.Provider;

namespace Intek_BackofficeConfig.Services;

public sealed class ConfigProvider : IConfigProvider
{
    private readonly IClientConfigurationResolver _clientResolver;
    private readonly IConfigCustomizationService _customizationService;

    public ConfigProvider(
        IClientConfigurationResolver clientResolver,
        IConfigCustomizationService customizationService)
    {
        _clientResolver = clientResolver;
        _customizationService = customizationService;
    }

    public async Task<Config> GetConfigAsync(
        string clientName,
        CancellationToken cancellationToken = default)
    {
        var resolved = await _clientResolver.ResolveAsync(clientName, cancellationToken);
        var config = LegacyConfigurationDtoMapper.ToConfig(resolved);
        _customizationService.Customize(config.Modules);
        return config;
    }
}
