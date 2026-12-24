using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spika.Api.Common;
using Spika.Application.DTOs;
using Spika.Application.Features.Mentoring.Commands.CancelReservation;
using Spika.Application.Features.Mentoring.Commands.ReserveSlot;
using Spika.Application.Features.Mentoring.Commands.ReviewSession;
using Spika.Application.Features.Mentoring.Queries.GetAvailableSlots;
using Spika.Application.Features.Mentoring.Queries.GetSchoolReservations;

namespace Spika.Api.Controllers;

// Okul yetkilisinin mentor slotlarını görüp rezerve ettiği, seansları değerlendirdiği uçlar
[ApiController]
[Route("api/school/mentoring")]
[Authorize(Roles = "SchoolManager")]
public class SchoolMentoringController : ControllerBase
{
    private readonly ISender _mediator;

    public SchoolMentoringController(ISender mediator)
    {
        _mediator = mediator;
    }

    public record ReserveSlotRequest(string Topic);

    public record ReviewSessionRequest(int Rating, string? Comment);

    [HttpGet("slots")]
    public async Task<ActionResult<List<AvailableSlotDto>>> GetAvailableSlots()
    {
        var result = await _mediator.Send(new GetAvailableSlotsQuery());
        return Ok(result);
    }

    [HttpPost("slots/{id:guid}/reserve")]
    public async Task<ActionResult<Guid>> ReserveSlot(Guid id, [FromBody] ReserveSlotRequest request)
    {
        var reservationId = await _mediator.Send(new ReserveSlotCommand(User.GetUserId(), id, request.Topic));
        return Ok(reservationId);
    }

    [HttpGet("reservations")]
    public async Task<ActionResult<List<SchoolReservationDto>>> GetReservations()
    {
        var result = await _mediator.Send(new GetSchoolReservationsQuery(User.GetUserId()));
        return Ok(result);
    }

    [HttpDelete("reservations/{id:guid}")]
    public async Task<IActionResult> CancelReservation(Guid id)
    {
        await _mediator.Send(new CancelReservationCommand(User.GetUserId(), id));
        return NoContent();
    }

    [HttpPost("reservations/{id:guid}/review")]
    public async Task<IActionResult> ReviewSession(Guid id, [FromBody] ReviewSessionRequest request)
    {
        await _mediator.Send(new ReviewSessionCommand(User.GetUserId(), id, request.Rating, request.Comment));
        return NoContent();
    }
}
