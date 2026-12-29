using Microsoft.AspNetCore.Mvc;
using Intek_BackofficeConfig.Application.Configuration;

namespace Intek_BackofficeConfig.Controllers;

[ApiController]
[Route("api/features")]
public sealed class FeatureConfigurationController : ControllerBase
{
    private readonly IConfigurationResolver _resolver;

    public FeatureConfigurationController(IConfigurationResolver resolver)
    {
        _resolver = resolver;
    }

    [HttpGet("{featureCode}/configuration")]
    public async Task<ActionResult<FeatureConfigurationDto>> Get(
        string featureCode,
        [FromQuery] string? moduleCode,
        [FromQuery] string? pspCode,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _resolver.ResolveAsync(
                new ResolveFeatureConfigurationRequest(featureCode, moduleCode, pspCode),
                cancellationToken);
            return Ok(result);
        }
        catch (AmbiguousFeatureConfigurationException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
        catch (FeatureNotFoundException exception)
        {
            return NotFound(new { error = exception.Message });
        }
        catch (FeatureNotActiveException exception)
        {
            return NotFound(new { error = exception.Message });
        }
        catch (PspNotFoundException exception)
        {
            return NotFound(new { error = exception.Message });
        }
        catch (ConfigurationCompositionException exception)
        {
            return Conflict(new { error = exception.Message });
        }
    }
}
