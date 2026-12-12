using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spika.Api.Common;
using Spika.Application.Features.Mentoring.Commands.CreateSlot;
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

    [HttpGet("slots")]
    public async Task<ActionResult<List<SlotDto>>> GetMySlots()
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
}
