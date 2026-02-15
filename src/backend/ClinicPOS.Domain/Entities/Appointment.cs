using ClinicPOS.Domain.Enums;

namespace ClinicPOS.Domain.Entities;

/// <summary>
/// Represents a scheduled appointment.
/// Uses RowVersion for optimistic concurrency to prevent double-booking.
/// A unique constraint on (BranchId, AppointmentDate, StartTime) provides DB-level protection.
/// </summary>
public class Appointment : TenantEntity
{
    public Guid PatientId { get; set; }
    public Guid BranchId { get; set; }
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    public string? Notes { get; set; }

    /// <summary>
    /// Optimistic concurrency token — EF Core compares this value on every update.
    /// </summary>
    public uint RowVersion { get; set; }

    // Navigation
    public Patient Patient { get; set; } = null!;
    public Branch Branch { get; set; } = null!;
}
