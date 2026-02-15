using MediatR;
using Mapster;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Application.Patients.Queries;

namespace ClinicPOS.Application.Patients.Handlers;

public class GetPatientByIdHandler : IRequestHandler<GetPatientByIdQuery, PatientDto?>
{
    private readonly IApplicationDbContext _db;

    public GetPatientByIdHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PatientDto?> Handle(GetPatientByIdQuery request, CancellationToken ct)
    {
        var patient = await _db.Patients.FindAsync([request.Id], ct);
        return patient?.Adapt<PatientDto>();
    }
}
