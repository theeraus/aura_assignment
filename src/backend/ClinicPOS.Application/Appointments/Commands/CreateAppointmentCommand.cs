using MediatR;
using ClinicPOS.Application.DTOs;

namespace ClinicPOS.Application.Appointments.Commands;

public record CreateAppointmentCommand(
    Guid PatientId,
    Guid BranchId,
    DateOnly AppointmentDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string? Notes
) : IRequest<AppointmentDto>;
