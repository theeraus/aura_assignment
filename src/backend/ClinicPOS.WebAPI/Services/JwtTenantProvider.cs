using System.Security.Claims;
using ClinicPOS.Application.Interfaces;

namespace ClinicPOS.WebAPI.Services;

/// <summary>
/// Reads TenantId and BranchId from the authenticated user's JWT claims.
/// Replaces StubTenantProvider for production use.
/// Falls back to empty GUID for unauthenticated requests (e.g., login endpoint).
/// </summary>
public class JwtTenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public JwtTenantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid TenantId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User.FindFirst("tenantId")?.Value;
            return Guid.TryParse(claim, out var id) ? id : Guid.Empty;
        }
    }

    public Guid? BranchId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User.FindFirst("branchId")?.Value;
            return Guid.TryParse(claim, out var id) ? id : null;
        }
    }
}
