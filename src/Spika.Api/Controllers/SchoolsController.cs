using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spika.Api.Common;
using Spika.Application.DTOs;
using Spika.Application.Features.Schools.Commands.CreateNeed;
using Spika.Application.Features.Schools.Commands.CreateSchool;
using Spika.Application.Features.Schools.Commands.UpdateNeed;
using Spika.Application.Features.Schools.Queries.GetMySchool;
using Spika.Application.Features.Schools.Queries.GetSchoolById;
using Spika.Application.Features.Schools.Queries.GetSchools;
using Spika.Domain.Enums;

namespace Spika.Api.Controllers;

[ApiController]
[Route("api/schools")]
public class SchoolsController : ControllerBase
{
    private readonly ISender _mediator;

    public SchoolsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Roles = "Donor")]
    public async Task<ActionResult<List<SchoolDto>>> GetSchools(
        [FromQuery] string? province,
        [FromQuery] SchoolType? type,
        [FromQuery] string? search)
    {
        var result = await _mediator.Send(new GetSchoolsQuery(province, type, search, OnlyWithOpenNeeds: true));
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<SchoolDetailDto>> GetSchoolById(Guid id)
    {
        var result = await _mediator.Send(new GetSchoolByIdQuery(id, User.GetUserIdOrNull(), User.IsInRole("Admin")));
        return Ok(result);
    }

    [HttpGet("mine")]
    [Authorize(Roles = "SchoolManager")]
    public async Task<ActionResult<SchoolDetailDto>> GetMySchool()
    {
        var result = await _mediator.Send(new GetMySchoolQuery(User.GetUserId()));
        return result is null ? NotFound("Bu kullanıcıya bağlı bir okul bulunamadı.") : Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "SchoolManager")]
    public async Task<ActionResult<Guid>> CreateSchool([FromBody] CreateSchoolRequest request)
    {
        var id = await _mediator.Send(new CreateSchoolCommand(
            request.Name,
            request.Type,
            request.StudentCount,
            request.Province,
            request.District,
            request.Latitude,
            request.Longitude,
            User.GetUserId()));

        return Ok(id);
    }

    [HttpPost("{id:guid}/needs")]
    [Authorize(Roles = "SchoolManager")]
    public async Task<ActionResult<Guid>> CreateNeed(Guid id, [FromBody] CreateNeedRequest request)
    {
        var needId = await _mediator.Send(new CreateNeedCommand(
            id,
            User.GetUserId(),
            request.Category,
            request.ItemName,
            request.Quantity,
            request.AgeGroup,
            request.OnlyNewOrLightlyUsed,
            request.NoSmallParts,
            request.CleanAndComplete));

        return Ok(needId);
    }

    [HttpPut("{id:guid}/needs/{needId:guid}")]
    [Authorize(Roles = "SchoolManager")]
    public async Task<ActionResult> UpdateNeed(Guid id, Guid needId, [FromBody] UpdateNeedRequest request)
    {
        await _mediator.Send(new UpdateNeedCommand(
            id,
            needId,
            User.GetUserId(),
            request.Quantity,
            request.AgeGroup,
            request.OnlyNewOrLightlyUsed,
            request.NoSmallParts,
            request.CleanAndComplete));

        return NoContent();
    }
}
