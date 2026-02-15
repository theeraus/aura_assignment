using MediatR;
using Mapster;
using Microsoft.EntityFrameworkCore;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Application.Branches.Queries;

namespace ClinicPOS.Application.Branches.Handlers;

public class GetBranchesHandler : IRequestHandler<GetBranchesQuery, List<BranchDto>>
{
    private readonly IApplicationDbContext _db;

    public GetBranchesHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<BranchDto>> Handle(GetBranchesQuery request, CancellationToken ct)
    {
        return await _db.Branches
            .AsNoTracking()
            .OrderBy(b => b.Name)
            .ProjectToType<BranchDto>()
            .ToListAsync(ct);
    }
}
