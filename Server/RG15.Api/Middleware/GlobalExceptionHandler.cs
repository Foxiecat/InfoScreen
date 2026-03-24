using System.Data;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace RG15.Api.Middleware;

public class GlobalExceptionHandler(
    IProblemDetailsService problemDetails,
    ILogger<GlobalExceptionHandler> logger
) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(
            exception,
            "Could not process a request on Machine: {MachineName}, TraceId: {TraceId}",
            Environment.MachineName, httpContext.TraceIdentifier);

        (int statusCode, string title) = MapException(exception);

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails()
            {
                Type = exception.GetType().Name,
                Status = statusCode,
                Title = title,
                Detail = exception.Message
            }
        });
    }

    private static (int statusCode, string title) MapException(Exception exception)
    {
        return exception switch
        {
            ArgumentException => (StatusCodes.Status400BadRequest, "Invalid Argument"),
            InvalidOperationException => (StatusCodes.Status400BadRequest, "Invalid Operation"),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
            NotImplementedException => (StatusCodes.Status501NotImplemented, "Not Implemented"),
            OperationCanceledException => (StatusCodes.Status499ClientClosedRequest, "Request Cancelled"),
            TimeoutException => (StatusCodes.Status408RequestTimeout, "Request Timeout"),
            NoNullAllowedException => (StatusCodes.Status406NotAcceptable, "No Null Allowed"),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
        };
    }
}
