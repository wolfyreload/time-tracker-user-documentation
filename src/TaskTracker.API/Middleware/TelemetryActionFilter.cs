using Microsoft.AspNetCore.Mvc.Filters;
using TaskTracker.Business.Helpers;

namespace TaskTracker.API.Middleware;

public class TelemetryActionFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        var request = filterContext.HttpContext.Request;
        var controllerPath = request.Path.ToString();
        if (isValidTelemetryCandidate(controllerPath))
            TelemetryHelper.CaptureTelemetry(controllerPath);
    }

    private static bool isValidTelemetryCandidate(string controllerPath)
    {
        return !string.IsNullOrWhiteSpace(controllerPath)
            && (
                controllerPath.Contains("UpdateTimeCapture")
                || controllerPath.Contains("GetVersionNumber")
                || controllerPath.Contains("BulkUpdateTimeCapture")
            );
    }
}
