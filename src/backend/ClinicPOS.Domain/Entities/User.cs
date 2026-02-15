using ClinicPOS.Domain.Enums;

namespace ClinicPOS.Domain.Entities;

/// <summary>
/// Represents an authenticated user in the system.
/// Users belong to a specific tenant and branch, with a role for RBAC.
/// </summary>
public class User : TenantEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Viewer;
    public Guid BranchId { get; set; }

    // Navigation
    public Branch Branch { get; set; } = null!;
}
