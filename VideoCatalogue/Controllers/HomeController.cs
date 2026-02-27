using Microsoft.AspNetCore.Mvc;
using VideoCatalogue.Services;

namespace VideoCatalogue.Controllers;

public class HomeController : Controller
{
    private readonly IVideoService _videoService;

    public HomeController(IVideoService videoService)
    {
        _videoService = videoService;
    }

    public async Task<IActionResult> Index(string view = "catalogue")
    {
        var files = await _videoService.GetVideosAsync();

        ViewBag.CurrentView = view;
        return View(files.OrderBy(f => f.FileName));
    }
}