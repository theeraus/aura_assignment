using MediatR;

namespace ClinicPOS.Application.Patients.Commands;

public record DeletePatientCommand(Guid Id) : IRequest<bool>;
