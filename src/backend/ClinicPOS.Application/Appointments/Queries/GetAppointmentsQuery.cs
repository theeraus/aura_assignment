using MediatR;
using ClinicPOS.Domain.Enums;
using ClinicPOS.Application.DTOs;

namespace ClinicPOS.Application.Appointments.Queries;

public record GetAppointmentsQuery(
    Guid? BranchId = null,
    DateOnly? Date = null,
    AppointmentStatus? Status = null
) : IRequest<List<AppointmentDto>>;
