using Microsoft.AspNetCore.Mvc;
using TaskTracker.Business;
using TaskTracker.Business.Model.CaptureView;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class CaptureViewController : ControllerBase
{
    private readonly CaptureViewService _service;

    public CaptureViewController(CaptureViewService service)
    {
        _service = service;
    }

    [HttpGet]
    public CaptureViewListModel[] GetCaptureList(string? date = null)
    {
        var startDate = DateTime.Parse(date ?? DateTime.Now.ToString("yyyy-MM-dd"));
        var list = _service.GetCaptureList(startDate);
        return list;
    }

    [HttpGet]
    [Route("{timeCaptureID}")]
    [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Any)]
    public ScreenshotModel? GetScreenshot(long timeCaptureID)
    {
        var model = _service.GetScreenshot(timeCaptureID);
        return model;
    }

    [HttpDelete]
    [Route("{timeCaptureID}")]
    public void DeleteScreenshot(long timeCaptureID)
    {
        _service.DeleteScreenshot(timeCaptureID);
    }
}
