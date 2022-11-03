using Microsoft.AspNetCore.Mvc;
using TaskTracker.Business;
using TaskTracker.Business.Model.TimeExporter;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class TimeExporterController : ControllerBase
{
    private readonly TimeExporterService _service;

    public TimeExporterController(TimeExporterService service)
    {
        _service = service;
    }

    [HttpGet]
    public TimeExporterItemModel GetTimeExportItem(string? date = null)
    {
        var startDate = DateTime.Parse(date ?? DateTime.Now.ToString("yyyy-MM-dd"));
        var model = _service.GetTimeExportItem(startDate);
        return model;
    }
}
