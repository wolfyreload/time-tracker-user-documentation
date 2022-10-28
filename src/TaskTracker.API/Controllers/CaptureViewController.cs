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
    public FileStreamResult GetScreenshot(long timeCaptureID)
    {
        var mimeType = "image/jpeg";
        var model = _service.GetScreenshot(timeCaptureID);
        return new FileStreamResult(model.ScreenshotFileStream, mimeType)
        {
            FileDownloadName = model.ScreenshotName
        };
    }
}