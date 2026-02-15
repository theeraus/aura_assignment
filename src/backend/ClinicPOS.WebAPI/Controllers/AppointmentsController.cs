using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClinicPOS.Application.DTOs;
using ClinicPOS.Application.Appointments.Commands;
using ClinicPOS.Application.Appointments.Queries;
using ClinicPOS.Domain.Enums;

namespace ClinicPOS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AppointmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>GET /api/appointments — Viewer+ can access</summary>
    [HttpGet]
    [Authorize(Policy = "ViewerPolicy")]
    public async Task<ActionResult<List<AppointmentDto>>> GetAll(
        [FromQuery] Guid? branchId = null,
        [FromQuery] DateOnly? date = null,
        [FromQuery] AppointmentStatus? status = null)
    {
        var result = await _mediator.Send(new GetAppointmentsQuery(branchId, date, status));
        return Ok(result);
    }

    /// <summary>GET /api/appointments/{id} — Viewer+ can access</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "ViewerPolicy")]
    public async Task<ActionResult<AppointmentDto>> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetAppointmentByIdQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }

    /// <summary>POST /api/appointments — User+ can create</summary>
    [HttpPost]
    [Authorize(Policy = "UserPolicy")]
    public async Task<ActionResult<AppointmentDto>> Create([FromBody] CreateAppointmentCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>PUT /api/appointments/{id} — User+ can update</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "UserPolicy")]
    public async Task<ActionResult<AppointmentDto>> Update(Guid id, [FromBody] UpdateAppointmentCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID in URL must match ID in body.");

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>DELETE /api/appointments/{id} — User+ can cancel</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "UserPolicy")]
    public async Task<ActionResult<AppointmentDto>> Cancel(Guid id)
    {
        var result = await _mediator.Send(new CancelAppointmentCommand(id));
        return Ok(result);
    }
}
