using MediatR;
using ClinicPOS.Application.DTOs;

namespace ClinicPOS.Application.Appointments.Commands;

public record UpdateAppointmentCommand(
    Guid Id,
    Guid PatientId,
    Guid BranchId,
    DateOnly AppointmentDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string? Notes,
    uint RowVersion
) : IRequest<AppointmentDto>;
