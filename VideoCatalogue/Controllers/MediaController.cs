using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using VideoCatalogue.Models;
using VideoCatalogue.Services;

namespace VideoCatalogue.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MediaController : ControllerBase
{
    private readonly IVideoService _videoService;
    private readonly UploadValidator _validator;
    private readonly ILogger<MediaController> _logger;

    public MediaController(
        IVideoService videoService,
        UploadValidator validator,
    ILogger<MediaController> logger)
    {
        _videoService = videoService;
        _validator = validator;
        _logger = logger;
    }

    [HttpPost("upload")]
    [RequestSizeLimit(UploadValidator.MaxUploadBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadValidator.MaxUploadBytes)]
    public async Task<IActionResult> Upload(List<IFormFile> files)
    {
        _logger.LogInformation("Upload request received");
        if (files == null || files.Count == 0)
            return BadRequest("No files uploaded.");

        long totalSize = files.Sum(f => f.Length);

        if (!_validator.IsWithinSizeLimit(totalSize))
            return StatusCode(StatusCodes.Status413PayloadTooLarge);

        foreach (var file in files)
        {
            if (!_validator.IsValidExtension(file.FileName))
                return BadRequest("Only .mp4 files allowed.");
        }

        await _videoService.UploadVideosAsync(files);

        return Ok();
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete(string fileName)
    {
        await _videoService.DeleteVideoAsync(fileName);
        return Ok();
    }
    [HttpDelete("deleteAll")]
    public async Task<IActionResult> DeleteAll()
    {
        await _videoService.DeleteAllVideosAsync();
        return Ok(new { success = true });
    }
}