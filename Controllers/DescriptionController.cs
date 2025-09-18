using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Wardrobe.Model;
using Wardrobe.Repo;

namespace Wardrobe.Controllers
{
    [ApiController]
    [Route("description")]
    public class DescriptionController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly IBlobService _blobService;

        public DescriptionController(IHttpClientFactory httpClientFactory, IBlobService blobService)
        {
            _httpClient = httpClientFactory.CreateClient();
            _blobService = blobService;
        }

        [HttpPost("upload-and-describe")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadAndDescribe([FromForm] IFormFile file, [FromForm] int userId)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var tempFilePath = Path.GetTempFileName();
            using (var stream = System.IO.File.Create(tempFilePath))
            {
                await file.CopyToAsync(stream);
            }

            var blobName = $"{Guid.NewGuid()}_{file.FileName}";
            await _blobService.UploadFileAsync(tempFilePath, blobName);
            var imageUrl = _blobService.GetBlobUrl(blobName);

            dynamic description;
            using (var fileStream = System.IO.File.OpenRead(tempFilePath))
            using (var content = new MultipartFormDataContent())
            {
                content.Add(new StreamContent(fileStream), "file", file.FileName);
                var response = await _httpClient.PostAsync("http://localhost:8000/caption", content);

                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, "Failed to get description from Python service");

                description = await response.Content.ReadFromJsonAsync<ImageDescription>();
            }

            System.IO.File.Delete(tempFilePath);

            Console.WriteLine(JsonSerializer.Serialize(description, new JsonSerializerOptions { WriteIndented = true }));

            return Ok(new
            {
                userId,
                imageUrl,
                file.FileName,
                description?.Type,
                description?.Color,
                description?.Style,
                description?.RawCaption
            });
        }
    }
}
