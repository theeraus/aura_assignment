namespace ClinicPOS.Domain.Entities;

/// <summary>
/// Abstract base for all tenant-scoped entities.
/// EF Core Global Query Filters use TenantId for automatic row-level isolation.
/// </summary>
public abstract class TenantEntity : BaseEntity
{
    public Guid TenantId { get; set; }

    // Navigation
    public Tenant Tenant { get; set; } = null!;
}
