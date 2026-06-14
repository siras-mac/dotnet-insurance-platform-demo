using System.Text.Json;
using Insurance.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;
using ValidationException = Insurance.Application.Common.Exceptions.ValidationException;

namespace Insurance.Api.Middleware;

/// <summary>
/// Converts unhandled exceptions into consistent RFC 7807 ProblemDetails responses.
/// Registered first in the pipeline so it wraps the entire request.
/// </summary>
public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await WriteProblemAsync(context, ex);
        }
    }

    private async Task WriteProblemAsync(HttpContext context, Exception ex)
    {
        var (status, title) = ex switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "One or more validation errors occurred."),
            NotFoundException => (StatusCodes.Status404NotFound, "Resource not found."),
            ConflictException => (StatusCodes.Status409Conflict, "Request conflicts with the current state."),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Authentication failed."),
            ForbiddenAccessException => (StatusCodes.Status403Forbidden, "Access denied."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        if (status == StatusCodes.Status500InternalServerError)
            _logger.LogError(ex, "Unhandled exception");
        else
            _logger.LogWarning("{Title}: {Message}", title, ex.Message);

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = status == StatusCodes.Status500InternalServerError ? null : ex.Message
        };

        if (ex is ValidationException validation)
            problem.Extensions["errors"] = validation.Errors;

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = status;
        await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }
}
