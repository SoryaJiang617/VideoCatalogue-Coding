using Microsoft.Extensions.Logging;
using VideoCatalogue.Models;

namespace VideoCatalogue.Services
{
    public class VideoService : IVideoService
    {
        private const string MediaFolderName = "media";
        private readonly string _mediaPath;
        private readonly ILogger<VideoService> _logger;

        public VideoService(IWebHostEnvironment env, ILogger<VideoService> logger)
        {
            _logger = logger;

            _mediaPath = Path.Combine(env.ContentRootPath, "media");

            if (!Directory.Exists(_mediaPath))
                Directory.CreateDirectory(_mediaPath);
        }

        public Task<IEnumerable<VideoFileInfo>> GetVideosAsync()
        {
            _logger.LogInformation("Fetching video catalogue");
            // Read files from the media folder and map to model
            var files = Directory.EnumerateFiles(_mediaPath, "*.mp4", SearchOption.TopDirectoryOnly);

            var result = files.Select(f =>
            {
                var info = new FileInfo(f);
                return new VideoFileInfo
                {
                    FileName = info.Name,
                    FileSizeBytes = info.Length
                };
            });

            return Task.FromResult(result);
        }

        public async Task UploadVideosAsync(IEnumerable<IFormFile> files)
        {
            foreach (var file in files)
            {
                _logger.LogInformation("Uploading file {FileName}", file.FileName);
                // Normalize file name to prevent path traversal 
                var safeFileName = Path.GetFileName(file.FileName);

                // Only accept .mp4 (case-insensitive)
                if (!safeFileName.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("Rejected non-mp4 file {FileName}", file.FileName);
                    continue;
                }

                var destinationPath = Path.Combine(_mediaPath, safeFileName);

                await using var stream = new FileStream(
                    destinationPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 1024 * 1024,
                    useAsync: true);

                await file.CopyToAsync(stream);
            }
        }

        public Task DeleteVideoAsync(string fileName)
        {
            _logger.LogInformation("Deleting video {FileName}", fileName);
            var safeFileName = Path.GetFileName(fileName);
            var path = Path.Combine(_mediaPath, safeFileName);

            if (File.Exists(path))
                File.Delete(path);

            return Task.CompletedTask;
        }

        public Task DeleteAllVideosAsync()
        {
            _logger.LogInformation("Deleting all videos");

            var files = Directory.GetFiles(_mediaPath, "*.mp4", SearchOption.TopDirectoryOnly);

            foreach (var file in files)
            {
                try
                {
                    if (File.Exists(file))
                    {
                        File.SetAttributes(file, FileAttributes.Normal);
                        File.Delete(file);

                        _logger.LogInformation("Deleted {File}", file);
                    }
                }
                catch (IOException)
                {
                    _logger.LogWarning("Could not delete {File}", file);
                }
                catch (UnauthorizedAccessException)
                {
                    _logger.LogWarning("Could not delete {File}", file);
                }
            }

            return Task.CompletedTask;
        }
    }
}