using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spika.Application.Features.Admin.Commands.VerifyMentor;
using Spika.Application.Features.Admin.Queries.GetAdminStats;
using Spika.Application.Features.Admin.Queries.GetPendingMentors;
using Spika.Application.Features.Schools.Commands.VerifySchool;
using Spika.Application.Features.Schools.Queries.GetSchools;
using Spika.Application.Features.Schools.Queries.GetPendingSchools;

namespace Spika.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly ISender _mediator;

    public AdminController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<AdminStatsDto>> GetStats()
    {
        var result = await _mediator.Send(new GetAdminStatsQuery());
        return Ok(result);
    }

    // Harita için doğrulanmış ve onay bekleyen tüm okullar
    [HttpGet("schools")]
    public async Task<ActionResult<List<SchoolDto>>> GetAllSchools()
    {
        var result = await _mediator.Send(new GetSchoolsQuery(null, null, null, IncludeUnverified: true));
        return Ok(result);
    }

    [HttpGet("schools/pending")]
    public async Task<ActionResult<List<PendingSchoolDto>>> GetPendingSchools()
    {
        var result = await _mediator.Send(new GetPendingSchoolsQuery());
        return Ok(result);
    }

    [HttpPost("schools/{id:guid}/verify")]
    public async Task<ActionResult> Verify(Guid id)
    {
        await _mediator.Send(new VerifySchoolCommand(id, true));
        return NoContent();
    }

    [HttpPost("schools/{id:guid}/reject")]
    public async Task<ActionResult> Reject(Guid id)
    {
        await _mediator.Send(new VerifySchoolCommand(id, false));
        return NoContent();
    }

    [HttpGet("mentors/pending")]
    public async Task<ActionResult<List<PendingMentorDto>>> GetPendingMentors()
    {
        var result = await _mediator.Send(new GetPendingMentorsQuery());
        return Ok(result);
    }

    [HttpPost("mentors/{id:guid}/verify")]
    public async Task<ActionResult> VerifyMentor(Guid id)
    {
        await _mediator.Send(new VerifyMentorCommand(id, true));
        return NoContent();
    }
}
