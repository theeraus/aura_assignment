using MediatR;
using ClinicPOS.Application.DTOs;

namespace ClinicPOS.Application.Patients.Commands;

/// <summary>
/// Creates a new patient. TenantId is NOT included — it's set server-side from JWT claims.
/// </summary>
public record CreatePatientCommand(
    string Name,
    string LastName,
    string PhoneNumber,
    Guid BranchId
) : IRequest<PatientDto>;
