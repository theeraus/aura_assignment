namespace ClinicPOS.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(Guid userId, string email, string fullName, Guid tenantId, Guid branchId, string role);
}
