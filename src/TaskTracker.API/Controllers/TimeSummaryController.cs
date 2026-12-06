using Microsoft.AspNetCore.Mvc;
using TaskTracker.Business;
using TaskTracker.Business.Model.TimeSummary;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class TimeSummaryController : ControllerBase
{
    private const string XlsxContentType =
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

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

    [HttpGet]
    [Produces(XlsxContentType)]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    public IActionResult ExportTimeSummaryForDayXlsx(string? date = null)
    {
        var dateLabel = date ?? DateTime.Now.ToString("yyyy-MM-dd");
        var startDate = DateTime.Parse(dateLabel);
        var bytes = _service.ExportTimeSummaryForDayXlsx(startDate);
        return File(bytes, XlsxContentType, $"time-summary-{dateLabel}.xlsx");
    }

    [HttpGet]
    [Produces(XlsxContentType)]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    public IActionResult ExportTimeSummaryForMonthXlsx(
        string? startDate = null,
        string? endDate = null
    )
    {
        var startDateInternal = DateTime.Parse(startDate ?? DateTime.Now.ToString("yyyy-MM-01"));
        var endDateLabel =
            endDate ?? startDateInternal.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
        var endDateInternal = DateTime.Parse(endDateLabel).AddDays(1);
        var startDateLabel = startDateInternal.ToString("yyyy-MM-dd");
        var bytes = _service.ExportTimeSummaryForMonthXlsx(startDateInternal, endDateInternal);
        return File(
            bytes,
            XlsxContentType,
            $"time-summary-{startDateLabel}_to_{endDateLabel}.xlsx"
        );
    }
}
