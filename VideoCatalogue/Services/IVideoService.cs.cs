using VideoCatalogue.Models;

namespace VideoCatalogue.Services
{
    public interface IVideoService
    {
        Task<IEnumerable<VideoFileInfo>> GetVideosAsync();

        Task UploadVideosAsync(IEnumerable<IFormFile> files);

        Task DeleteVideoAsync(string fileName);
        Task DeleteAllVideosAsync();
    }
}
