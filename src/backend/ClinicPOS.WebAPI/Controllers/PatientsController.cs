using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Patients.Commands;
using ClinicPOS.Application.Patients.Queries;

namespace ClinicPOS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PatientsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PatientsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>GET /api/patients — Viewer+ can access</summary>
    [HttpGet]
    [Authorize(Policy = "ViewerPolicy")]
    public async Task<ActionResult<List<PatientDto>>> GetAll(
        [FromQuery] Guid? branchId = null,
        [FromQuery] string? search = null)
    {
        var result = await _mediator.Send(new GetPatientsQuery(branchId, search));
        return Ok(result);
    }

    /// <summary>GET /api/patients/{id} — Viewer+ can access</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "ViewerPolicy")]
    public async Task<ActionResult<PatientDto>> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetPatientByIdQuery(id));
        if (result is null)
            return NotFound();
        return Ok(result);
    }

    /// <summary>POST /api/patients — User+ can create</summary>
    [HttpPost]
    [Authorize(Policy = "UserPolicy")]
    public async Task<ActionResult<PatientDto>> Create([FromBody] CreatePatientCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>PUT /api/patients/{id} — User+ can update</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "UserPolicy")]
    public async Task<ActionResult<PatientDto>> Update(Guid id, [FromBody] UpdatePatientCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID in URL must match ID in body.");

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>DELETE /api/patients/{id} — Admin only</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminPolicy")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeletePatientCommand(id));
        if (!result)
            return NotFound();
        return NoContent();
    }
}
