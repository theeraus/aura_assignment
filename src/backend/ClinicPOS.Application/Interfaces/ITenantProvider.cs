namespace ClinicPOS.Application.Interfaces;

/// <summary>
/// Provides the current tenant context extracted from the authenticated user's JWT claims.
/// TenantId is never sent from the client — always resolved server-side.
/// </summary>
public interface ITenantProvider
{
    Guid TenantId { get; }
    Guid? BranchId { get; }
}
