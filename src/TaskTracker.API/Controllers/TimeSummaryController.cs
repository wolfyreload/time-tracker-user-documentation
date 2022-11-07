using Microsoft.AspNetCore.Mvc;
using TaskTracker.Business;
using TaskTracker.Business.Model.TimeSummary;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class TimeSummaryController : ControllerBase
{
    private readonly TimeSummaryService _service;

    public TimeSummaryController(TimeSummaryService service)
    {
        _service = service;
    }

    [HttpGet]
    public TimeSummaryItemModel GetTimeSummaryItem(string? date = null)
    {
        var startDate = DateTime.Parse(date ?? DateTime.Now.ToString("yyyy-MM-dd"));
        var model = _service.GetTimeSummaryItem(startDate);
        return model;
    }
}
