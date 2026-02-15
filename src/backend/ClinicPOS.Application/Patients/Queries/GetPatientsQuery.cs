using MediatR;
using ClinicPOS.Application.DTOs;

namespace ClinicPOS.Application.Patients.Queries;

public record GetPatientsQuery(Guid? BranchId = null, string? Search = null) : IRequest<List<PatientDto>>;
