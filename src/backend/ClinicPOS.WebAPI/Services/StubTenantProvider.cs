using ClinicPOS.Application.Interfaces;

namespace ClinicPOS.WebAPI.Services;

/// <summary>
/// Stub tenant provider for Phase 1.
/// Returns a fixed TenantId so the application can boot and create the database.
/// In Phase 2 this will be replaced by a JWT-claims-based implementation.
/// </summary>
public class StubTenantProvider : ITenantProvider
{
    // A deterministic GUID so the same tenant context is used across restarts
    public Guid TenantId => Guid.Parse("00000000-0000-0000-0000-000000000001");
    public Guid? BranchId => null;
}
