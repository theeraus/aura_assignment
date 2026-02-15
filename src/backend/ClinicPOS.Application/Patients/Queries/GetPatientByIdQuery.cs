using MediatR;
using ClinicPOS.Application.DTOs;

namespace ClinicPOS.Application.Patients.Queries;

public record GetPatientByIdQuery(Guid Id) : IRequest<PatientDto?>;
