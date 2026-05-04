using MBGold.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace MBGold.WebApi.Controllers;

[ApiController]
[Route("api/media")]
[Produces("application/json")]
public class MediaController : ControllerBase
{
    private readonly IImageStorageService _imageStorageService;

    public MediaController(IImageStorageService imageStorageService)
    {
        _imageStorageService = imageStorageService;
    }

    [HttpPost("images")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UploadImage([FromForm] IFormFile file, [FromForm] string? folder = null)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new
            {
                type = "https://httpstatuses.com/400",
                title = "Bad Request",
                status = 400,
                detail = "Image file is required.",
                errors = new Dictionary<string, string[]>
                {
                    [nameof(file)] = ["Image file is required."]
                }
            });
        }

        try
        {
            var resolvedFolder = string.IsNullOrWhiteSpace(folder) ? "mbgold/uploads" : folder.Trim();
            var result = await _imageStorageService.UploadAsync(file, resolvedFolder);

            return Ok(new
            {
                data = new
                {
                    publicId = result.PublicId,
                    secureUrl = result.SecureUrl,
                    originalFileName = result.OriginalFileName
                }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                type = "https://httpstatuses.com/500",
                title = "Internal Server Error",
                status = 500,
                detail = ex.Message,
                errors = new Dictionary<string, string[]>()
            });
        }
    }
}