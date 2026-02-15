using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Application.Appointments.Commands;
using ClinicPOS.Domain.Entities;

namespace ClinicPOS.Application.Appointments.Handlers;

public class CreateAppointmentHandler : IRequestHandler<CreateAppointmentCommand, AppointmentDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IEventPublisher _events;
    private readonly ILogger<CreateAppointmentHandler> _logger;

    public CreateAppointmentHandler(IApplicationDbContext db, IEventPublisher events, ILogger<CreateAppointmentHandler> logger)
    {
        _db = db;
        _events = events;
        _logger = logger;
    }

    public async Task<AppointmentDto> Handle(CreateAppointmentCommand request, CancellationToken ct)
    {
        // Verify patient exists within this tenant
        var patient = await _db.Patients.FindAsync([request.PatientId], ct)
            ?? throw new KeyNotFoundException($"Patient '{request.PatientId}' not found.");

        var appointment = new Appointment
        {
            PatientId = request.PatientId,
            BranchId = request.BranchId,
            AppointmentDate = request.AppointmentDate,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Notes = request.Notes
        };

        _db.Appointments.Add(appointment);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("duplicate key") == true
            || ex.InnerException?.Message.Contains("unique constraint") == true)
        {
            throw new InvalidOperationException(
                $"Time slot {request.StartTime} on {request.AppointmentDate} at this branch is already booked.", ex);
        }

        // Reload with navigation properties for DTO
        var created = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Branch)
            .FirstAsync(a => a.Id == appointment.Id, ct);

        _logger.LogInformation("Appointment created: {AppointmentId}, Patient: {PatientId}, Date: {Date}",
            created.Id, created.PatientId, created.AppointmentDate);

        // Publish event
        await _events.PublishAsync("appointment.created", new
        {
            AppointmentId = created.Id,
            PatientId = created.PatientId,
            PatientName = $"{created.Patient.Name} {created.Patient.LastName}",
            BranchId = created.BranchId,
            BranchName = created.Branch.Name,
            Date = created.AppointmentDate.ToString("yyyy-MM-dd"),
            StartTime = created.StartTime.ToString("HH:mm"),
            EndTime = created.EndTime.ToString("HH:mm"),
            created.TenantId,
            Timestamp = DateTime.UtcNow
        }, ct);

        return ToDto(created);
    }

    private static AppointmentDto ToDto(Appointment a) => new(
        a.Id, a.PatientId, $"{a.Patient.Name} {a.Patient.LastName}",
        a.BranchId, a.Branch.Name,
        a.AppointmentDate, a.StartTime, a.EndTime,
        a.Status.ToString(), a.Notes, a.RowVersion,
        a.TenantId, a.CreatedAt, a.UpdatedAt
    );
}
