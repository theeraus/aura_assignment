using MediatR;
using Microsoft.EntityFrameworkCore;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Application.Appointments.Queries;

namespace ClinicPOS.Application.Appointments.Handlers;

public class GetAppointmentByIdHandler : IRequestHandler<GetAppointmentByIdQuery, AppointmentDto?>
{
    private readonly IApplicationDbContext _db;

    public GetAppointmentByIdHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<AppointmentDto?> Handle(GetAppointmentByIdQuery request, CancellationToken ct)
    {
        var a = await _db.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Branch)
            .FirstOrDefaultAsync(a => a.Id == request.Id, ct);

        if (a is null) return null;

        return new AppointmentDto(
            a.Id, a.PatientId, $"{a.Patient.Name} {a.Patient.LastName}",
            a.BranchId, a.Branch.Name,
            a.AppointmentDate, a.StartTime, a.EndTime,
            a.Status.ToString(), a.Notes, a.RowVersion,
            a.TenantId, a.CreatedAt, a.UpdatedAt
        );
    }
}
