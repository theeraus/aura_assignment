using Serilog.Context;

namespace ClinicPOS.WebAPI.Middleware;

/// <summary>
/// Reads or generates a CorrelationId (X-Correlation-Id header) for every request.
/// Pushes it into Serilog's LogContext so all downstream log entries include it.
/// </summary>
public class CorrelationIdMiddleware
{
    private const string HeaderName = "X-Correlation-Id";
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers[HeaderName].FirstOrDefault()
                            ?? Guid.NewGuid().ToString("N");

        context.Response.Headers[HeaderName] = correlationId;

        // Push CorrelationId into Serilog LogContext for structured logs
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }
}
