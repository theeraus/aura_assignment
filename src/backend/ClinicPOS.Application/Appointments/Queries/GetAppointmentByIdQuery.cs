using MediatR;
using ClinicPOS.Application.DTOs;

namespace ClinicPOS.Application.Appointments.Queries;

public record GetAppointmentByIdQuery(Guid Id) : IRequest<AppointmentDto?>;
