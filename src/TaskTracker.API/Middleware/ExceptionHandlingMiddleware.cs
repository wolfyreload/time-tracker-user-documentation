using System.Net;
using System.Text.Json;
using Serilog;
using TaskTracker.Business.Model;

namespace TaskTracker.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        var response = context.Response;

        var errorResponse = new ErrorResponse { Success = false };
        switch (exception)
        {
            case BetaExpiredException:
                response.StatusCode = 403;
                errorResponse.Message = exception.Message;
                break;
            default:
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                errorResponse.Message = "Internal Server error.";
                break;
        }
        Log.Error(exception, "unhandled exception");
        var result = JsonSerializer.Serialize(errorResponse);
        await context.Response.WriteAsync(result);
    }
}

internal class ErrorResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
}
