using MediatR;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Application.Patients.Commands;
using ClinicPOS.Domain.Entities;

namespace ClinicPOS.Application.Patients.Handlers;

public class CreatePatientHandler : IRequestHandler<CreatePatientCommand, PatientDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ICacheService _cache;
    private readonly ITenantProvider _tenant;
    private readonly ILogger<CreatePatientHandler> _logger;

    public CreatePatientHandler(IApplicationDbContext db, ICacheService cache, ITenantProvider tenant, ILogger<CreatePatientHandler> logger)
    {
        _db = db;
        _cache = cache;
        _tenant = tenant;
        _logger = logger;
    }

    public async Task<PatientDto> Handle(CreatePatientCommand request, CancellationToken ct)
    {
        // Check for duplicate phone number within this tenant
        var exists = await _db.Patients
            .AnyAsync(p => p.PhoneNumber == request.PhoneNumber, ct);

        if (exists)
            throw new InvalidOperationException($"Phone number '{request.PhoneNumber}' already exists in this tenant.");

        var patient = new Patient
        {
            Name = request.Name,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            BranchId = request.BranchId
            // TenantId is auto-set in SaveChangesAsync
        };

        _db.Patients.Add(patient);
        await _db.SaveChangesAsync(ct);

        // Invalidate patient list cache
        await _cache.RemoveAsync($"tenant:{_tenant.TenantId}:patients", ct);

        _logger.LogInformation("Patient created: {PatientId}, Phone: {Phone}", patient.Id, patient.PhoneNumber);

        return patient.Adapt<PatientDto>();
    }
}
