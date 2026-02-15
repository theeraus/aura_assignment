namespace ClinicPOS.Application.DTOs;

public record PatientDto(
    Guid Id,
    string Name,
    string LastName,
    string PhoneNumber,
    Guid TenantId,
    Guid BranchId,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
