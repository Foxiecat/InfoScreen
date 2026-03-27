using Microsoft.Extensions.Logging;

namespace RG15.Api.Middleware;

public class RequestLoggingMiddleware(ILogger<RequestLoggingMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var startTime = DateTime.UtcNow;
        
        logger.LogInformation("Starting {Method} {Path}", context.Request.Method, context.Request.Path);
        
        try
        {
            await next(context);
            
            TimeSpan duration = DateTime.UtcNow - startTime;
            LogLevel logLevel = context.Response.StatusCode >= 400 ? LogLevel.Warning : LogLevel.Information;
            logger.Log(logLevel, "Completed {Method} {Path} with {StatusCode} in {Duration}ms",
                context.Request.Method, context.Request.Path, context.Response.StatusCode, duration.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            var duration = DateTime.UtcNow - startTime;
            logger.LogError(ex, "Failed {Method} {Path} after {Duration}ms",
                context.Request.Method, context.Request.Path, duration.TotalMilliseconds);
            throw;
        }
    }
}
