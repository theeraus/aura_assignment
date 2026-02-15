using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Branches.Queries;

namespace ClinicPOS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BranchesController : ControllerBase
{
    private readonly IMediator _mediator;

    public BranchesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>GET /api/branches — list branches for current tenant</summary>
    [HttpGet]
    [Authorize(Policy = "ViewerPolicy")]
    public async Task<ActionResult<List<BranchDto>>> GetAll()
    {
        var result = await _mediator.Send(new GetBranchesQuery());
        return Ok(result);
    }
}
