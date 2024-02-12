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

    [HttpGet]
    public List<ProjectInformationList> GetProjectInformationList()
    {
        var list = _service.GetProjectInformationList();
        return list;
    }

    [HttpGet]
    public string[] GetTicketLookupList(
        string? clientName,
        string? projectName,
        string? activityName
    )
    {
        var list = _service.GetTicketLookupList(clientName, projectName, activityName);
        return list;
    }

    [HttpGet]
    public string GetLastDescription(
        string? clientName,
        string? projectName,
        string? activityName,
        string? ticketNumber
    )
    {
        var lastDescription = _service.GetLastDescription(
            clientName,
            projectName,
            activityName,
            ticketNumber
        );
        return lastDescription;
    }

    [HttpPost]
    public void UpdateTimeCapture([FromBody] TimeCaptureEditModel model)
    {
        _service.UpdateTimeCapture(model);
    }

    [HttpGet]
    public List<RecentlyCapturedListModel> GetRecentlyCapturedList()
    {
        var results = _service.GetRecentlyCapturedList();
        return results;
    }
}
