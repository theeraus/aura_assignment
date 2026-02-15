using MediatR;
using ClinicPOS.Application.DTOs;

namespace ClinicPOS.Application.Patients.Commands;

public record UpdatePatientCommand(
    Guid Id,
    string Name,
    string LastName,
    string PhoneNumber,
    Guid BranchId
) : IRequest<PatientDto>;
