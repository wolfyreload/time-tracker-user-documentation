using Microsoft.AspNetCore.Mvc;
using TaskTracker.Business;
using TaskTracker.Business.Model.GlobalConfiguration;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class GlobalConfigurationController : ControllerBase
{
    private readonly GlobalConfigurationService _service;

    public GlobalConfigurationController(GlobalConfigurationService service)
    {
        _service = service;
    }

    [HttpGet]
    public GlobalConfigurationEditModel GetGlobalConfigurationSettings()
    {
        return _service.GetGlobalConfigurationSettings();
    }

    [HttpPost]
    public void UpdateGlobalConfigurationSettings([FromBody] GlobalConfigurationEditModel model)
    {
        _service.UpdateGlobalConfigurationSettings(model);
    }

    [HttpGet]
    public RetentionSettingsEditModel GetRetentionSettings()
    {
        return _service.GetRetentionSettings();
    }

    [HttpPost]
    public void UpdateRetentionSettings([FromBody] RetentionSettingsEditModel model)
    {
        _service.UpdateRetentionSettings(model);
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
    public async Task<HourglassApiTestResult> TestHourglassApiKey([FromBody] HourglassIntegrationEditModel model)
    {
        return await _service.TestHourglassApiKey(model.HourglassUrl, model.HourglassApiKey);
    }

    [HttpPost]
    public async Task<HourglassImportResult> ImportHourglassProjectData()
    {
        return await _service.ImportHourglassProjectData();
    }
}
