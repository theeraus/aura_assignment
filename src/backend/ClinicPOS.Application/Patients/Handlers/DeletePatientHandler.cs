using MediatR;
using Microsoft.Extensions.Logging;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Application.Patients.Commands;

namespace ClinicPOS.Application.Patients.Handlers;

public class DeletePatientHandler : IRequestHandler<DeletePatientCommand, bool>
{
    private readonly IApplicationDbContext _db;
    private readonly ICacheService _cache;
    private readonly ITenantProvider _tenant;
    private readonly ILogger<DeletePatientHandler> _logger;

    public DeletePatientHandler(IApplicationDbContext db, ICacheService cache, ITenantProvider tenant, ILogger<DeletePatientHandler> logger)
    {
        _db = db;
        _cache = cache;
        _tenant = tenant;
        _logger = logger;
    }

    public async Task<bool> Handle(DeletePatientCommand request, CancellationToken ct)
    {
        var patient = await _db.Patients.FindAsync([request.Id], ct);
        if (patient is null)
            return false;

        _db.Patients.Remove(patient);
        await _db.SaveChangesAsync(ct);

        await _cache.RemoveAsync($"tenant:{_tenant.TenantId}:patients", ct);

        _logger.LogInformation("Patient deleted: {PatientId}", request.Id);

        return true;
    }
}
