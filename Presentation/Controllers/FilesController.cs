// using Microsoft.AspNetCore.Mvc;
//
// namespace Intek_BackofficeConfig.Presentation.Controllers;
//
//
// /// <summary>
// /// 
// /// </summary>
// [ApiController]
// [Route("api/[controller]")]
// public class FilesController : ControllerBase
// {
//     //private readonly IWebHostEnvironment _environment;
//
//     //public DownloadController(IWebHostEnvironment environment) => _environment = environment;
//
//     [HttpGet("{fileName}")]
//     public IActionResult Get(string fileName)
//     {
//         // مسیر فولدر فایل‌ها (در اینجا فرض بر این است که فایل‌ها در پوشه wwwroot/files قرار دارند)
//         //var folderPath = Path.Combine(_environment.WebRootPath, "files");
//         //var filePath = Path.Combine(folderPath, fileName);
//
//
//         var filePath = Path.Combine(@"D:\\report\\charge", fileName);
//
//         if (!System.IO.File.Exists(filePath))
//             return NotFound();
//
//         // نوع فایل (می‌توانید بر اساس پسوند فایل تعیین کنید)
//         //var contentType = "application/octet-stream";
//
//         // نوع محتوا برای اکسل
//         var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
//
//         var fileBytes = System.IO.File.ReadAllBytes(filePath);
//
//         return File(fileBytes, contentType, fileName);
//     }
// }