using Serilog.Context;
using ClinicPOS.Application.Interfaces;

namespace ClinicPOS.WebAPI.Middleware;

/// <summary>
/// Enriches every log entry with TenantId and BranchId from the current tenant context.
/// Must run AFTER authentication so that the ITenantProvider is resolved correctly.
/// </summary>
public class TenantLogEnrichmentMiddleware
{
    private readonly RequestDelegate _next;

    public TenantLogEnrichmentMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantProvider tenantProvider)
    {
        using (LogContext.PushProperty("TenantId", tenantProvider.TenantId))
        using (LogContext.PushProperty("BranchId", tenantProvider.BranchId?.ToString() ?? "N/A"))
        {
            await _next(context);
        }
    }
}
