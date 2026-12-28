using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TradingPro.Domain.Exceptions;

namespace TradingPro.Api.Middleware;

// ONE place that turns exceptions into clean HTTP responses.
// Handlers just throw; they never build error responses themselves.
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception ex, CancellationToken ct)
    {
        // "switch expression": pick status + title by exception type.
        var (status, title) = ex switch
        {
            ValidationException => (400, "Validation failed"),
            DomainException => (400, "Business rule violated"),
            UnauthorizedAccessException => (401, "Unauthorized"),
            _ => (500, "Server error")   // _ = anything else
        };

        if (status == 500)
            logger.LogError(ex, "Unhandled exception");   // only real bugs get logged as errors

        // ProblemDetails = the standard JSON error format (RFC 9457).
        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            // Never leak internal details of a 500 to the browser.
            Detail = status == 500 ? "An unexpected error occurred." : ex.Message
        };

        // For validation, also list errors per field, so React can show them under each input.
        if (ex is ValidationException ve)
        {
            problem.Detail = "One or more fields are invalid.";
            problem.Extensions["errors"] = ve.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
        }

        http.Response.StatusCode = status;
        await http.Response.WriteAsJsonAsync(problem, ct);
        return true;   // "handled", so ASP.NET stops here
    }
}