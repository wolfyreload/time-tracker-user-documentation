using Microsoft.AspNetCore.Mvc;
using TaskTracker.Business;
using TaskTracker.Business.Model.RetentionSettings;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class RetentionSettingsController : ControllerBase
{
    private readonly RetentionSettingsService _service;

    public RetentionSettingsController(RetentionSettingsService service)
    {
        _service = service;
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
}
