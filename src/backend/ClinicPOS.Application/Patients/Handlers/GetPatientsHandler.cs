using MediatR;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Application.Patients.Queries;

namespace ClinicPOS.Application.Patients.Handlers;

public class GetPatientsHandler : IRequestHandler<GetPatientsQuery, List<PatientDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICacheService _cache;
    private readonly ITenantProvider _tenant;
    private readonly ILogger<GetPatientsHandler> _logger;

    public GetPatientsHandler(IApplicationDbContext db, ICacheService cache, ITenantProvider tenant, ILogger<GetPatientsHandler> logger)
    {
        _db = db;
        _cache = cache;
        _tenant = tenant;
        _logger = logger;
    }

    public async Task<List<PatientDto>> Handle(GetPatientsQuery request, CancellationToken ct)
    {
        // Only use cache when no filters are applied (full list)
        if (request.BranchId is null && string.IsNullOrWhiteSpace(request.Search))
        {
            var cacheKey = $"tenant:{_tenant.TenantId}:patients";
            var cached = await _cache.GetAsync<List<PatientDto>>(cacheKey, ct);
            if (cached is not null)
            {
                _logger.LogInformation("Cache HIT for {CacheKey}", cacheKey);
                return cached;
            }

            _logger.LogInformation("Cache MISS for {CacheKey}", cacheKey);

            var patients = await _db.Patients
                .AsNoTracking()
                .OrderByDescending(p => p.CreatedAt)
                .ProjectToType<PatientDto>()
                .ToListAsync(ct);

            await _cache.SetAsync(cacheKey, patients, TimeSpan.FromMinutes(10), ct);
            return patients;
        }

        // Filtered query — bypass cache
        var query = _db.Patients.AsNoTracking();

        if (request.BranchId.HasValue)
            query = query.Where(p => p.BranchId == request.BranchId.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(p =>
                p.Name.Contains(request.Search) ||
                p.LastName.Contains(request.Search) ||
                p.PhoneNumber.Contains(request.Search));

        return await query
            .OrderByDescending(p => p.CreatedAt)
            .ProjectToType<PatientDto>()
            .ToListAsync(ct);
    }
}
