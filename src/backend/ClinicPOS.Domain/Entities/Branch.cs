namespace ClinicPOS.Domain.Entities;

/// <summary>
/// Represents a branch within a tenant.
/// A tenant can have multiple branches (multi-branch support).
/// </summary>
public class Branch : TenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }

    // Navigation
    public ICollection<User> Users { get; set; } = [];
    public ICollection<Patient> Patients { get; set; } = [];
    public ICollection<Appointment> Appointments { get; set; } = [];
}
