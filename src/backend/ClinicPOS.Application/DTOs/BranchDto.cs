namespace ClinicPOS.Application.DTOs;

public record BranchDto(
    Guid Id,
    string Name,
    string Address,
    string Phone,
    Guid TenantId,
    DateTime CreatedAt
);
