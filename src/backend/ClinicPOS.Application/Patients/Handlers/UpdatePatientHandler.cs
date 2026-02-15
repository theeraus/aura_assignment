using MediatR;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Application.Patients.Commands;

namespace ClinicPOS.Application.Patients.Handlers;

public class UpdatePatientHandler : IRequestHandler<UpdatePatientCommand, PatientDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ICacheService _cache;
    private readonly ITenantProvider _tenant;
    private readonly ILogger<UpdatePatientHandler> _logger;

    public UpdatePatientHandler(IApplicationDbContext db, ICacheService cache, ITenantProvider tenant, ILogger<UpdatePatientHandler> logger)
    {
        _db = db;
        _cache = cache;
        _tenant = tenant;
        _logger = logger;
    }

    public async Task<PatientDto> Handle(UpdatePatientCommand request, CancellationToken ct)
    {
        var patient = await _db.Patients.FindAsync([request.Id], ct)
            ?? throw new KeyNotFoundException($"Patient with ID '{request.Id}' not found.");

        // Check for duplicate phone (excluding current patient)
        var duplicate = await _db.Patients
            .AnyAsync(p => p.PhoneNumber == request.PhoneNumber && p.Id != request.Id, ct);

        if (duplicate)
            throw new InvalidOperationException($"Phone number '{request.PhoneNumber}' already exists in this tenant.");

        patient.Name = request.Name;
        patient.LastName = request.LastName;
        patient.PhoneNumber = request.PhoneNumber;
        patient.BranchId = request.BranchId;

        await _db.SaveChangesAsync(ct);

        await _cache.RemoveAsync($"tenant:{_tenant.TenantId}:patients", ct);

        _logger.LogInformation("Patient updated: {PatientId}", patient.Id);

        return patient.Adapt<PatientDto>();
    }
}
