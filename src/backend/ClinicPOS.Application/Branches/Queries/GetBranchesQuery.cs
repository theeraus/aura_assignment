using MediatR;
using ClinicPOS.Application.DTOs;

namespace ClinicPOS.Application.Branches.Queries;

public record GetBranchesQuery : IRequest<List<BranchDto>>;
