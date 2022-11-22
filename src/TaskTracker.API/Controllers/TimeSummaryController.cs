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
    public TimeSummaryItemModel GetTimeSummaryForDay(string? date = null)
    {
        var startDate = DateTime.Parse(date ?? DateTime.Now.ToString("yyyy-MM-dd"));
        var model = _service.GetTimeSummaryForDay(startDate);
        return model;
    }

    [HttpGet]
    public TimeSummaryMonthItemModel GetTimeSummaryForMonth(
        string? startDate = null,
        string? endDate = null
    )
    {
        var startDateInternal = DateTime.Parse(startDate ?? DateTime.Now.ToString("yyyy-MM-01"));
        var endDateInternal = DateTime.Parse(
            endDate ?? startDateInternal.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
        );
        endDateInternal = endDateInternal.AddDays(1);
        var model = _service.GetTimeSummaryForMonth(startDateInternal, endDateInternal);
        return model;
    }
}
