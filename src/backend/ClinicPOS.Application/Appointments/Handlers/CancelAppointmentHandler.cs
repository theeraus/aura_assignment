using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Application.Appointments.Commands;
using ClinicPOS.Domain.Entities;
using ClinicPOS.Domain.Enums;

namespace ClinicPOS.Application.Appointments.Handlers;

public class CancelAppointmentHandler : IRequestHandler<CancelAppointmentCommand, AppointmentDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ILogger<CancelAppointmentHandler> _logger;

    public CancelAppointmentHandler(IApplicationDbContext db, ILogger<CancelAppointmentHandler> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<AppointmentDto> Handle(CancelAppointmentCommand request, CancellationToken ct)
    {
        var appointment = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Branch)
            .FirstOrDefaultAsync(a => a.Id == request.Id, ct)
            ?? throw new KeyNotFoundException($"Appointment '{request.Id}' not found.");

        if (appointment.Status == AppointmentStatus.Cancelled)
            throw new InvalidOperationException("Appointment is already cancelled.");

        appointment.Status = AppointmentStatus.Cancelled;
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Appointment cancelled: {AppointmentId}", appointment.Id);

        return ToDto(appointment);
    }

    private static AppointmentDto ToDto(Appointment a) => new(
        a.Id, a.PatientId, $"{a.Patient.Name} {a.Patient.LastName}",
        a.BranchId, a.Branch.Name,
        a.AppointmentDate, a.StartTime, a.EndTime,
        a.Status.ToString(), a.Notes, a.RowVersion,
        a.TenantId, a.CreatedAt, a.UpdatedAt
    );
}
