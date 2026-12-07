namespace MedRepTracking.API.Middleware;

using MedRepTracking.Core.Exceptions;
using MedRepTracking.Entities.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Global exception handler mapping every unhandled exception to an RFC 7807 ProblemDetails.
/// Unexpected exceptions are logged in full but only ever produce a generic 500 response.
/// Exception messages, stack traces and internal implementation details are never returned.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        (int StatusCode, string Code, string Title, string Detail, Dictionary<string, object>? Extensions) problem = exception switch
        {
            FluentValidation.ValidationException validation =>
                (StatusCodes.Status422UnprocessableEntity,
                 "ValidationFailed",
                 "Please review the highlighted fields.",
                 "One or more validation errors occurred.",
                 validation.Errors
                     .GroupBy(error => error.PropertyName)
                     .ToDictionary(
                         group => group.Key,
                         group => (object)group.Select(error => error.ErrorMessage).Distinct().ToArray())),

            ForbiddenAccessException _ =>
                (StatusCodes.Status403Forbidden,
                 "Forbidden",
                 "You don't have permission to perform this action.",
                 "You don't have permission to perform this action.",
                 null),

            UnauthorizedAccessException _ =>
                (StatusCodes.Status401Unauthorized,
                 "Unauthorized",
                 "Your session has expired. Please sign in again.",
                 "Your session has expired. Please sign in again.",
                 null),

            DomainException _ =>
                (StatusCodes.Status400BadRequest,
                 "BadRequest",
                 "The submitted information is invalid. Please review your input.",
                 "The submitted information is invalid. Please review your input.",
                 null),

            KeyNotFoundException _ =>
                (StatusCodes.Status404NotFound,
                 "NotFound",
                 "The requested item could not be found.",
                 "The requested item could not be found.",
                 null),

            _ =>
                (StatusCodes.Status500InternalServerError,
                 "InternalError",
                 "Something went wrong on our side.",
                 "Something went wrong on our side. Please try again later.",
                 null),
        };

        // Full technical context remains available to developers only.
        _logger.LogError(exception, "Unhandled exception for {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

        var problemDetails = new ProblemDetails
        {
            Status = problem.StatusCode,
            Title = problem.Title,
            Detail = problem.Detail,
        };

        problemDetails.Extensions["code"] = problem.Code;

        if (!string.IsNullOrWhiteSpace(httpContext.TraceIdentifier))
        {
            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
        }

        if (problem.Extensions is not null)
        {
            foreach (var (key, value) in problem.Extensions)
            {
                problemDetails.Extensions[key] = value;
            }
        }

        httpContext.Response.StatusCode = problem.StatusCode;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
