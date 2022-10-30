using Microsoft.AspNetCore.Mvc;
using TaskTracker.Business;
using TaskTracker.Business.Model.TimeCapture;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class CaptureTimeController : ControllerBase
{
    private readonly CaptureTimeService _service;

    public CaptureTimeController(CaptureTimeService service)
    {
        _service = service;
    }

    [HttpPost]
    public void UpdateTimeCapture([FromBody] TimeCaptureEditModel model)
    {
        _service.UpdateTimeCapture(model);
    }
}
