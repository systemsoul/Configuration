using Configuration.Application.Configuration;
using Configuration.Application.Ports;
using Configuration.Contracts.Models;

namespace Configuration.Application.Services;

/// <summary>
/// Application use case for resolving and customizing a PSP configuration.
/// Infrastructure details are hidden behind application ports.
/// </summary>
public sealed class ConfigProvider : IConfigProvider
{
    private readonly IConfigurationCatalog _catalog;
    private readonly IConfigurationResolver _resolver;
    private readonly IConfigCustomizationService _customizationService;

    public ConfigProvider(
        IConfigurationCatalog catalog,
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
        var config = _catalog.Get(clientName);
        var resolved = _resolver.Resolve(config);

        _customizationService.Customize(resolved.Configuration.Modules);

        return resolved.Configuration;
    }
}
