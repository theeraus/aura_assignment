using ClinicPOS.Domain.Enums;

namespace ClinicPOS.Application.DTOs;

public record AppointmentDto(
    Guid Id,
    Guid PatientId,
    string PatientName,
    Guid BranchId,
    string BranchName,
    DateOnly AppointmentDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string Status,
    string? Notes,
    uint RowVersion,
    Guid TenantId,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
