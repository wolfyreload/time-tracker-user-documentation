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


}
