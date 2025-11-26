using Microsoft.AspNetCore.Mvc;
using TaskTracker.Business;
using TaskTracker.Business.Model.HourglassIntegration;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class HourglassIntegrationController : ControllerBase
{
    private readonly HourglassIntegrationService _service;

    public HourglassIntegrationController(HourglassIntegrationService service)
    {
        _service = service;
    }

    [HttpGet]
    public HourglassIntegrationEditModel GetHourglassIntegrationSettings()
    {
        return _service.GetHourglassIntegrationSettings();
    }

    [HttpPost]
    public void UpdateHourglassIntegrationSettings([FromBody] HourglassIntegrationEditModel model)
    {
        _service.UpdateHourglassIntegrationSettings(model);
    }

    [HttpPost]
    public async Task<HourglassApiTestResult> TestHourglassApiKey(
        [FromBody] HourglassIntegrationEditModel model
    )
    {
        return await _service.TestHourglassApiKey(model.HourglassUrl, model.HourglassApiKey);
    }

    [HttpPost]
    public async Task<HourglassImportResult> ImportHourglassProjectData()
    {
        return await _service.ImportHourglassProjectData();
    }

    [HttpPost]
    public string CaptureHourglassTimeForDay(string date)
    {
        var dataConverted = DateTime.Parse(date);
        var results = _service.CaptureHourglassTimeForDay(dataConverted);
        return results;
    }
}
