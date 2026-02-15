namespace ClinicPOS.Domain.Entities;

/// <summary>
/// Represents a patient record.
/// PhoneNumber is unique per Tenant (not globally unique).
/// </summary>
public class Patient : TenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public Guid BranchId { get; set; }

    // Navigation
    public Branch Branch { get; set; } = null!;
    public ICollection<Appointment> Appointments { get; set; } = [];
}
