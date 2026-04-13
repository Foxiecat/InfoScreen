using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using InfoScreen.Api.Features.Shared.Interfaces;

namespace InfoScreen.Api.Features.Shared;

/// <summary>
/// A base class for an endpoint class.
/// </summary>
public abstract class BaseEndpoint<TRequest>(IHttpContextAccessor accessor) : IBaseEndpoint
{
    protected HttpContext HttpContext =>
        accessor.HttpContext ?? throw new InvalidOperationException("HttpContext is not available");
    protected IServiceProvider Services => HttpContext.RequestServices;
    protected CancellationToken RequestAborted => HttpContext.RequestAborted;

    // DI helpers
    protected T GetRequired<T>()
        where T : notnull => Services.GetRequiredService<T>();

    protected T? GetService<T>() => Services.GetService<T>();

    /// <summary>
    /// Prefer to Inject ILogger via constructor in derived classes over using this lazy helper.
    /// </summary>
    protected ILogger Logger => field ??= GetRequired<ILoggerFactory>().CreateLogger(GetType());

    protected static ProblemHttpResult Problem(
        string title,
        int status = 500,
        string? detail = null,
        string? instance = null
    ) => TypedResults.Problem(detail: detail, instance: instance, statusCode: status, title: title);

    protected readonly record struct ValidationResult(
        bool IsValid,
        IDictionary<string, string[]>? Errors = null
    )
    {
        public static ValidationResult Ok() => new(true);

        public static ValidationResult Fail(IDictionary<string, string[]> errors) =>
            new(false, errors);
    }

    protected static ValidationProblem ValidationProblem(IDictionary<string, string[]> errors) =>
        TypedResults.ValidationProblem(errors);

    protected virtual ValidationResult ValidateRequest(TRequest request) => ValidationResult.Ok();

    ///<summary>
    ///Safe executor to unify try/catch, logging and validation
    ///</summary>
    protected async Task<IResult> ExecuteAsync(
        TRequest request,
        Func<TRequest, CancellationToken, Task<IResult>> action,
        Func<Exception, IResult>? onError = null,
        CancellationToken ct = default
    )
    {
        ct = ct == default ? RequestAborted : ct;

        var validation = ValidateRequest(request);
        if (!validation.IsValid)
            return ValidationProblem(validation.Errors!);

        try
        {
            return await action(request, ct).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            Logger.LogWarning("Request was cancelled in {Endpoint}", GetType().Name);
            return TypedResults.StatusCode(StatusCodes.Status499ClientClosedRequest);
        }
        catch (ArgumentException ex)
        {
            Logger.LogWarning(ex, "Invalid argument in {Endpoint}", GetType().Name);
            return TypedResults.Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
        catch (KeyNotFoundException ex)
        {
            Logger.LogWarning(ex, "Resource not found in {Endpoint}", GetType().Name);
            return TypedResults.Problem(ex.Message, statusCode: StatusCodes.Status404NotFound);
        }
        catch (UnauthorizedAccessException ex)
        {
            Logger.LogWarning(ex, "Unauthorized access in {Endpoint}", GetType().Name);
            return TypedResults.Problem(ex.Message, statusCode: StatusCodes.Status401Unauthorized);
        }
        catch (Exception e)
        {
            Logger.LogError(e, "Unhandled exception in {Endpoint}", GetType().Name);
            return onError?.Invoke(e) ?? Problem("An unexpected error occurred.");
        }
    }

    public virtual void Configure(IEndpointRouteBuilder app) { }

    // Base class owns this — always mapped in Configure
    public Task<IResult> HandleAsync(TRequest request, CancellationToken ct = default) =>
        ExecuteAsync(request, OnHandleAsync, ct: ct);

    // Derived classes implement this instead
    protected abstract Task<IResult> OnHandleAsync(TRequest request, CancellationToken ct);
}
