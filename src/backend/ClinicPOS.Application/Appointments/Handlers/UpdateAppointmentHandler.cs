using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Application.Appointments.Commands;
using ClinicPOS.Domain.Entities;

namespace ClinicPOS.Application.Appointments.Handlers;

public class UpdateAppointmentHandler : IRequestHandler<UpdateAppointmentCommand, AppointmentDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ILogger<UpdateAppointmentHandler> _logger;

    public UpdateAppointmentHandler(IApplicationDbContext db, ILogger<UpdateAppointmentHandler> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<AppointmentDto> Handle(UpdateAppointmentCommand request, CancellationToken ct)
    {
        var appointment = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Branch)
            .FirstOrDefaultAsync(a => a.Id == request.Id, ct)
            ?? throw new KeyNotFoundException($"Appointment '{request.Id}' not found.");

        // Set the expected RowVersion for optimistic concurrency
        appointment.RowVersion = request.RowVersion;

        appointment.PatientId = request.PatientId;
        appointment.BranchId = request.BranchId;
        appointment.AppointmentDate = request.AppointmentDate;
        appointment.StartTime = request.StartTime;
        appointment.EndTime = request.EndTime;
        appointment.Notes = request.Notes;

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new DbUpdateConcurrencyException(
                "This appointment was modified by another user. Please refresh and try again.");
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("duplicate key") == true
            || ex.InnerException?.Message.Contains("unique constraint") == true)
        {
            throw new InvalidOperationException(
                $"Time slot {request.StartTime} on {request.AppointmentDate} at this branch is already booked.", ex);
        }

        // Reload to get updated navigation properties
        await _db.Appointments.Entry(appointment).ReloadAsync(ct);
        await _db.Appointments.Entry(appointment).Reference(a => a.Patient).LoadAsync(ct);
        await _db.Appointments.Entry(appointment).Reference(a => a.Branch).LoadAsync(ct);

        _logger.LogInformation("Appointment updated: {AppointmentId}", appointment.Id);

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
