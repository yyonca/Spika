using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spika.Api.Common;
using Spika.Application.DTOs;
using Spika.Application.Features.Donations.Commands.SetTrackingCheck;
using Spika.Application.Features.Donations.Queries.GetShipments;
using Spika.Application.Features.Admin.Commands.VerifyMentor;
using Spika.Application.Features.Admin.Queries.GetAdminStats;
using Spika.Application.Features.Admin.Queries.GetMebSchools;
using Spika.Application.Features.Admin.Queries.GetMentorActivity;
using Spika.Application.Features.Admin.Queries.GetSystemOverview;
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

    // Sistemin tamamı: kullanıcılar, okullar, ihtiyaçlar, bağışlar, mentorluk ve okul bazında etkinlik
    [HttpGet("overview")]
    public async Task<ActionResult<SystemOverviewDto>> GetOverview()
    {
        return Ok(await _mediator.Send(new GetSystemOverviewQuery()));
    }

    // Tüm mentorların toplu etkinliği ve seans geçmişi
    [HttpGet("mentors")]
    public async Task<ActionResult<List<MentorActivityDto>>> GetMentorActivity()
    {
        return Ok(await _mediator.Send(new GetMentorActivityQuery()));
    }

    // MEB okul listesinin tamamı: il/ilçe, arama ve eksiklik filtreleriyle sayfalı
    [HttpGet("meb-schools")]
    public async Task<ActionResult<MebSchoolPageDto>> GetMebSchools(
        [FromQuery] string? province,
        [FromQuery] string? district,
        [FromQuery] string? search,
        [FromQuery] bool? registered,
        [FromQuery] bool noInternet = false,
        [FromQuery] bool noComputerLab = false,
        [FromQuery] string? sort = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25)
    {
        return Ok(await _mediator.Send(new GetMebSchoolsQuery(province, district, search, registered, noInternet, noComputerLab, sort, page, pageSize)));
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

    // Kargo izleme: admin yalnızca izler; gecikmiş bağışlar listenin başındadır
    [HttpGet("shipments")]
    public async Task<ActionResult<List<ShipmentDto>>> GetShipments()
    {
        var result = await _mediator.Send(new GetShipmentsQuery());
        return Ok(result);
    }

    // İsteğe bağlı elle kontrol: takip numarası kargo firmasının sitesinde doğrulandı mı, hatalı mı
    [HttpPut("shipments/{id:guid}/tracking-check")]
    public async Task<IActionResult> SetTrackingCheck(Guid id, [FromBody] SetTrackingCheckRequest request)
    {
        await _mediator.Send(new SetTrackingCheckCommand(User.GetUserId(), id, request.Status));
        return NoContent();
    }
}
