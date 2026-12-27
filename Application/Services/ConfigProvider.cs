using Intek_BackofficeConfig.Application.Configuration;
using Intek_BackofficeConfig.Application.Ports;
using Intek_BackofficeConfig.Contracts.Models;

namespace Intek_BackofficeConfig.Application.Services;

/// <summary>
/// Application use case for resolving and customizing a PSP configuration.
/// Infrastructure details are hidden behind application ports.
/// </summary>
public sealed class ConfigProvider : IConfigProvider
{
    private readonly IPspConfigurationCatalog _catalog;
    private readonly IConfigurationResolver _resolver;
    private readonly IConfigCustomizationService _customizationService;

    public ConfigProvider(
        IPspConfigurationCatalog catalog,
        IConfigurationResolver resolver,
        IConfigCustomizationService customizationService)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        _customizationService = customizationService
            ?? throw new ArgumentNullException(nameof(customizationService));
    }

    public Config GetConfig(string clientName)
    {
        var config = _catalog.Build(clientName);
        var resolved = _resolver.Resolve(config);

        _customizationService.Customize(resolved.Configuration.Modules);

        return resolved.Configuration;
    }
}
