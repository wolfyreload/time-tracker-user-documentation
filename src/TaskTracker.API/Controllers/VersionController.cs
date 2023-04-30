using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Business;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class VersionController : Controller
{
    public VersionController() { }

    [HttpGet]
    public string GetVersionNumber()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var versionString = assembly.GetName()!.Version!.ToString();
        return versionString;
    }

    [HttpGet]
    public string GetBetaEndDate()
    {
        var betaEndDate = GlobalConfigurationSettings.BetaEndDate.ToString("yyyy-MM-dd");
        return betaEndDate;
    }
}
