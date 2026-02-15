namespace ClinicPOS.Application.DTOs;

public record AuthResponse(
    string Token,
    string Email,
    string FullName,
    string Role,
    Guid TenantId,
    Guid BranchId
);

public record LoginRequest(string Email, string Password);
