using System.Data;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace InfoScreen.Api.Middleware;

public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment environment
) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        (int statusCode, string title, LogLevel logLevel) = MapException(exception);

        logger.Log(
            logLevel,
            exception,
            "Unhandled {ExceptionType} on {MachineName} | TraceId: {TraceId} | {Method} {Path}",
            exception.GetType().Name,
            Environment.MachineName,
            httpContext.TraceIdentifier,
            httpContext.Request.Method,
            httpContext.Request.Path);

        ProblemDetails problemDetails = new()
        {
            Type    = $"https://httpstatuses.io/{statusCode}",
            Status  = statusCode,
            Title   = title,
            Detail  = environment.IsDevelopment() ? exception.Message : title,
            Instance = httpContext.Request.Path,
            Extensions =
            {
                ["traceId"] = httpContext.TraceIdentifier,
            }
        };

        if (environment.IsDevelopment())
        {
            problemDetails.Extensions["exceptionType"] = exception.GetType().FullName;
            problemDetails.Extensions["stackTrace"]    = exception.StackTrace;
        }

        httpContext.Response.StatusCode = statusCode;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext    = httpContext,
            Exception      = exception,
            ProblemDetails = problemDetails
        });
    }

    private static (int StatusCode, string Title, LogLevel LogLevel) MapException(Exception exception) =>
        exception switch
        {
            OperationCanceledException  => (StatusCodes.Status499ClientClosedRequest, "Request Cancelled",     LogLevel.Information),
            TimeoutException            => (StatusCodes.Status408RequestTimeout,      "Request Timeout",       LogLevel.Warning),
            NoNullAllowedException      => (StatusCodes.Status406NotAcceptable,       "No Null Allowed",       LogLevel.Warning),
            KeyNotFoundException        => (StatusCodes.Status404NotFound,            "Not Found",             LogLevel.Information),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized,        "Unauthorized",          LogLevel.Warning),
            InvalidOperationException   => (StatusCodes.Status400BadRequest,          "Invalid Operation",     LogLevel.Warning),
            ArgumentException           => (StatusCodes.Status400BadRequest,          "Bad Request",           LogLevel.Warning),
            NotImplementedException     => (StatusCodes.Status501NotImplemented,      "Not Implemented",       LogLevel.Error),
            _                           => (StatusCodes.Status500InternalServerError, "Internal Server Error", LogLevel.Error)
        };
}