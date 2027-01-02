using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
namespace BookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoversController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;

        public CoversController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost]
        public async Task<IActionResult> UploadCover(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if(extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".webp")
            {
                return BadRequest("Please choose a JPG, PNG or WebP picture");
            }
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "covers");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            var hash = await SHA256.HashDataAsync(file.OpenReadStream());
            var fileName = Convert.ToHexString(hash) + extension;
            var filePath = Path.Combine(uploadsFolder, fileName);
            if (!System.IO.File.Exists(filePath))
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
            }
            var coverUrl = $"/covers/{fileName}";
            return Ok(coverUrl);
        }
    }
}
