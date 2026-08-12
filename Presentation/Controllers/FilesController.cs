using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/files")]
    public class FilesController : ControllerBase
    {
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file is null || file.Length == 0)
                return BadRequest("Dosya seçilmedi.");

            var folder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Media");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            var path = Path.Combine(
                folder,
                file.FileName);

            using (var stream = new FileStream(
                path,
                FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new
            {
                file=file.FileName,
                path=path,
                size=file.Length
            });
            
        }
        [HttpGet]
        public async Task<IActionResult> Download(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest("Dosya adı boş olamaz.");

            fileName = Path.GetFileName(fileName);

            var filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Media",
                fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound("Dosya bulunamadı.");

            var bytes = await System.IO.File.ReadAllBytesAsync(filePath);

            return File(
                bytes,
                "application/octet-stream",
                fileName);
        }
    }

}