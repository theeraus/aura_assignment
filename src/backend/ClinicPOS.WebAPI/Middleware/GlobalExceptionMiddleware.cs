using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicPOS.WebAPI.Middleware;

/// <summary>
/// Catches all unhandled exceptions, logs them with a unique ReferenceId,
/// and returns an RFC 7807 Problem Details response.
/// Handles: ValidationException (400), KeyNotFoundException (404),
/// DbUpdateConcurrencyException (409), InvalidOperationException (409).
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
        catch (ValidationException ex)
        {
            _logger.LogWarning("Validation failed: {Errors}", ex.Errors);
            await WriteProblemAsync(context, 400, "Validation Failed",
                "One or more validation errors occurred.",
                new Dictionary<string, object>
                {
                    ["errors"] = ex.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToArray()
                        )
                });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Resource not found: {Message}", ex.Message);
            await WriteProblemAsync(context, 404, "Not Found", ex.Message);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning("Concurrency conflict: {Message}", ex.Message);
            await WriteProblemAsync(context, 409, "Conflict",
                "The resource was modified by another user. Please refresh and try again.");
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Business rule violation: {Message}", ex.Message);
            await WriteProblemAsync(context, 409, "Conflict", ex.Message);
        }
        catch (Exception ex)
        {
            var referenceId = Guid.NewGuid().ToString("N")[..8];

            _logger.LogError(ex,
                "Unhandled exception. ReferenceId={ReferenceId}, Path={Path}, Method={Method}",
                referenceId, context.Request.Path, context.Request.Method);

            await WriteProblemAsync(context, 500, "An unexpected error occurred.",
                $"Please reference this ID when contacting support: {referenceId}",
                new Dictionary<string, object> { ["referenceId"] = referenceId });
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, int statusCode, string title,
        string detail, Dictionary<string, object>? extensions = null)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        if (extensions is not null)
        {
            foreach (var (key, value) in extensions)
                problem.Extensions[key] = value;
        }

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, JsonOptions));
    }
}
