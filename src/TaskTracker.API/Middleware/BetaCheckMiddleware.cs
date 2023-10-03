using TaskTracker.Business;
using TaskTracker.Business.Model;

namespace TaskTracker.API.Middleware;

public class BetaCheckMiddleware
{
    private readonly RequestDelegate _next;

    public BetaCheckMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (
            context.Request.Path != "/api/Version/GetVersionNumber"
            && context.Request.Path != "/api/Version/GetBetaEndDate"
            && DateTime.Now >= GlobalConfigurationSettings.BetaEndDate
        )
        {
            throw new BetaExpiredException();
        }

        // Call the next middleware in the pipeline
        await _next(context);
    }
}
