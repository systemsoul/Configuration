using System.Security.Claims;
using Intek_BackofficeConfig.Application.Ports;
using Microsoft.AspNetCore.Authorization;

namespace Intek_BackofficeConfig.Presentation.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ConfigurationController : ControllerBase
    {
        private readonly IConfigProvider _configProvider;
        private readonly INavigationProvider _navigationProvider;
        private readonly IFeatureColumnService _featureColumnService;

        private readonly IHttpContextAccessor _httpContextAccessor;

        public ConfigurationController(
            IConfigProvider configProvider,
            INavigationProvider navigationProvider,
            IFeatureColumnService featureColumnService,
            IHttpContextAccessor httpContextAccessor
            
            )
        {
            _configProvider = configProvider;
            _navigationProvider = navigationProvider;
            _featureColumnService = featureColumnService;
            _httpContextAccessor = httpContextAccessor;
        }

       // [Authorize]
        [HttpGet("/api/configs/{client}")]
        public IActionResult Get(string client)
        {
            // var user = _httpContextAccessor.HttpContext?.User;
            // var userId = user?.FindFirstValue(
            //                  "id")
            //              ?? user?.FindFirstValue("sub");

            var config = _configProvider.GetConfig(client);
            return Ok(config);
        }

        [HttpGet("/api/navigations/{client}")]
        public IActionResult Nav(string client)
        {
            var navigation = _navigationProvider.GetNavigation(client);
            return Ok(navigation);
        }

        [HttpGet("/api/columns/{featureKey}")]
        public IActionResult GetColumns(string featureKey)
        {
            return Ok(_featureColumnService.GetColumns(featureKey));
        }
    }
}