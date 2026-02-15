using MediatR;
using Microsoft.EntityFrameworkCore;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Application.Appointments.Queries;
using ClinicPOS.Domain.Entities;

namespace ClinicPOS.Application.Appointments.Handlers;

public class GetAppointmentsHandler : IRequestHandler<GetAppointmentsQuery, List<AppointmentDto>>
{
    private readonly IApplicationDbContext _db;

    public GetAppointmentsHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<AppointmentDto>> Handle(GetAppointmentsQuery request, CancellationToken ct)
    {
        var query = _db.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Branch)
            .AsQueryable();

        if (request.BranchId.HasValue)
            query = query.Where(a => a.BranchId == request.BranchId.Value);

        if (request.Date.HasValue)
            query = query.Where(a => a.AppointmentDate == request.Date.Value);

        if (request.Status.HasValue)
            query = query.Where(a => a.Status == request.Status.Value);

        return await query
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.StartTime)
            .Select(a => new AppointmentDto(
                a.Id, a.PatientId, a.Patient.Name + " " + a.Patient.LastName,
                a.BranchId, a.Branch.Name,
                a.AppointmentDate, a.StartTime, a.EndTime,
                a.Status.ToString(), a.Notes, a.RowVersion,
                a.TenantId, a.CreatedAt, a.UpdatedAt
            ))
            .ToListAsync(ct);
    }
}
