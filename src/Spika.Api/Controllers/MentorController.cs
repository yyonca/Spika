using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spika.Api.Common;
using Spika.Application.DTOs;
using Spika.Application.Features.Mentoring.Commands.CompleteSession;
using Spika.Application.Features.Mentoring.Commands.CreateSlot;
using Spika.Application.Features.Mentoring.Commands.DeleteSlot;
using Spika.Application.Features.Mentoring.Commands.SetMeetingLink;
using Spika.Application.Features.Mentoring.Queries.GetMentorProfile;
using Spika.Application.Features.Mentoring.Queries.GetMentorSessions;
using Spika.Application.Features.Mentoring.Queries.GetMySlots;

namespace Spika.Api.Controllers;

[ApiController]
[Route("api/mentor")]
[Authorize(Roles = "Mentor")]
public class MentorController : ControllerBase
{
    private readonly ISender _mediator;

    public MentorController(ISender mediator)
    {
        _mediator = mediator;
    }

    public record CreateSlotRequest(DateTime StartTime, DateTime EndTime);

    public record SetMeetingLinkRequest(string MeetingLink);

    [HttpGet("profile")]
    public async Task<ActionResult<MentorProfileDto>> GetProfile()
    {
        var result = await _mediator.Send(new GetMentorProfileQuery(User.GetUserId()));
        return Ok(result);
    }

    [HttpGet("slots")]
    public async Task<ActionResult<List<MentorSlotDto>>> GetMySlots()
    {
        var result = await _mediator.Send(new GetMySlotsQuery(User.GetUserId()));
        return Ok(result);
    }

    [HttpPost("slots")]
    public async Task<ActionResult<Guid>> CreateSlot([FromBody] CreateSlotRequest request)
    {
        var id = await _mediator.Send(new CreateSlotCommand(User.GetUserId(), request.StartTime, request.EndTime));
        return Ok(id);
    }

    [HttpDelete("slots/{id:guid}")]
    public async Task<IActionResult> DeleteSlot(Guid id)
    {
        await _mediator.Send(new DeleteSlotCommand(User.GetUserId(), id));
        return NoContent();
    }

    [HttpGet("sessions")]
    public async Task<ActionResult<List<MentorSessionDto>>> GetSessions()
    {
        var result = await _mediator.Send(new GetMentorSessionsQuery(User.GetUserId()));
        return Ok(result);
    }

    [HttpPut("sessions/{id:guid}/meeting-link")]
    public async Task<IActionResult> SetMeetingLink(Guid id, [FromBody] SetMeetingLinkRequest request)
    {
        await _mediator.Send(new SetMeetingLinkCommand(User.GetUserId(), id, request.MeetingLink));
        return NoContent();
    }

    [HttpPost("sessions/{id:guid}/complete")]
    public async Task<IActionResult> CompleteSession(Guid id)
    {
        await _mediator.Send(new CompleteSessionCommand(User.GetUserId(), id));
        return NoContent();
    }
}
