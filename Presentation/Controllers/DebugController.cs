// using Configuration.Infrastructure.Configurations;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Options;
//
// namespace Configuration.Presentation.Controllers;
//
// [ApiController]
// [Route("[controller]")]
// public class DebugController : ControllerBase
// {
//     private readonly IOptionsMonitor<DebugSettings> _settings;
//
//     public DebugController(IOptionsMonitor<DebugSettings> settings)
//     {
//         _settings = settings;
//     }
//
//     [HttpGet("/api/debugMode")]
//     public IActionResult GetConfig()
//     {
//         return Ok(new
//         {
//             enabled = _settings.CurrentValue.EnabledDebug
//         });
//     }
// }