using Microsoft.AspNetCore.Mvc;
using TaskTracker.Business;
using TaskTracker.Business.Model.TimeCapture;
using TaskTracker.Business.Model.TimeCaptureBulk;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class CaptureTimeBulkController : ControllerBase
{
    private readonly CaptureTimeBulkService _service;

    public CaptureTimeBulkController(CaptureTimeBulkService service)
    {
        _service = service;
    }

    [HttpDelete]
    public void BulkDeleteTimeCapture([FromBody] TimeCaptureBulkDeleteModel model)
    {
        _service.BulkDeleteTimeCapture(model);
    }
}
