using MediatR;
using ClinicPOS.Application.DTOs;

namespace ClinicPOS.Application.Appointments.Commands;

public record CancelAppointmentCommand(Guid Id) : IRequest<AppointmentDto>;
