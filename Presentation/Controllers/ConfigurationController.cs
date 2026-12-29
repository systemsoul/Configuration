using Microsoft.AspNetCore.Mvc;
using Intek_BackofficeConfig.Contracts.Provider;
namespace Intek_BackofficeConfig.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class ConfigurationController : ControllerBase
{
    private readonly IConfigProvider _configProvider;
    private readonly INavigationProvider _navigationProvider;
    private readonly IFeatureColumnService _featureColumnService;

    public ConfigurationController(
        IConfigProvider configProvider,
        INavigationProvider navigationProvider,
        IFeatureColumnService featureColumnService)
    {
        _configProvider = configProvider;
        _navigationProvider = navigationProvider;
        _featureColumnService = featureColumnService;
    }

    [HttpGet("/api/configs/{client}")]
    public async Task<IActionResult> Get(string client, CancellationToken cancellationToken)
    {
        return Ok(await _configProvider.GetConfigAsync(client, cancellationToken));
    }

    [HttpGet("/api/navigations/{client}")]
    public IActionResult Nav(string client)
    {
        return Ok(_navigationProvider.GetNavigation(client));
    }

    [HttpGet("/api/columns/{featureKey}")]
    public async Task<IActionResult> GetColumns(
        string featureKey,
        CancellationToken cancellationToken)
    {
        return Ok(await _featureColumnService.GetColumnsAsync(featureKey, cancellationToken));
    }
}
