namespace MedRepTracking.API.Common;

using MedRepTracking.Core.Result;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Maps an application <see cref="Result"/> envelope to an HTTP response. Failures become
/// RFC 7807 ProblemDetails with a status derived from <see cref="ErrorType"/>.
/// The machine-readable code is exposed in a dedicated <c>code</c> member; the
/// <c>title</c> and <c>detail</c> members are safe English copy only.
/// </summary>
public static class ApiResultMapper
{
    public static IActionResult ToActionResult<T>(this Result<T> result, HttpContext? httpContext = null)
    {
        return result.IsSuccess
            ? new OkObjectResult(result.Value)
            : result.ToProblemDetails(httpContext);
    }

    public static IActionResult ToActionResult(this Result result, HttpContext? httpContext = null)
    {
        return result.IsSuccess
            ? new OkResult()
            : result.ToProblemDetails(httpContext);
    }

    private static IActionResult ToProblemDetails(this Result result, HttpContext? httpContext)
    {
        var error = result.Error ?? Error.Failure("UnexpectedError", "An unexpected error occurred.");
        var statusCode = error.Code switch
        {
            // Contacts has historically returned 400 for a duplicate name/account.
            // Keep that contract while centralized validation failures use 422.
            "NameAccountDuplicate" => StatusCodes.Status400BadRequest,
            _ => error.Type switch
            {
                ErrorType.Validation => StatusCodes.Status422UnprocessableEntity,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status400BadRequest,
            },
        };

        var title = GetSafeTitle(statusCode);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = GetSafeDetail(error.Description, error.Code, title),
            Type = $"https://httpstatuses.com/{statusCode}",
        };

        // Keep the code separate from user-facing copy so clients can branch on
        // business meaning instead of parsing a message or an HTTP status.
        problemDetails.Extensions["code"] = error.Code;

        if (!string.IsNullOrWhiteSpace(httpContext?.TraceIdentifier))
        {
            problemDetails.Extensions["traceId"] = httpContext!.TraceIdentifier;
        }

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode,
        };
    }

    private static string GetSafeTitle(int statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => "The submitted information is invalid.",
        StatusCodes.Status401Unauthorized => "Authentication is required.",
        StatusCodes.Status403Forbidden => "You don't have permission to perform this action.",
        StatusCodes.Status404NotFound => "The requested item could not be found.",
        StatusCodes.Status409Conflict => "This action conflicts with the current state.",
        StatusCodes.Status422UnprocessableEntity => "Please review the highlighted fields.",
        StatusCodes.Status429TooManyRequests => "Too many requests.",
        StatusCodes.Status500InternalServerError => "Something went wrong on our side.",
        _ => "The request could not be completed.",
    };

    private static string GetSafeDetail(string? description, string code, string title)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return title;
        }

        var text = description.Trim();

        // Localization misses, exception messages and internal implementation
        // details are never shown. Developers still have the full log entry.
        if (text.Length > 240 ||
            !text.Any(char.IsWhiteSpace) ||
            string.Equals(text, code, StringComparison.OrdinalIgnoreCase) ||
            text.Contains("Exception", StringComparison.OrdinalIgnoreCase) ||
            text.Contains("stack", StringComparison.OrdinalIgnoreCase) ||
            text.Contains(" at ", StringComparison.Ordinal) ||
            text.Contains("http://", StringComparison.OrdinalIgnoreCase) ||
            text.Contains("https://", StringComparison.OrdinalIgnoreCase) ||
            text.StartsWith('{') || text.StartsWith('['))
        {
            return title;
        }

        return text;
    }
}
