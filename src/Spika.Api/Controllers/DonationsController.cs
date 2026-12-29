using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spika.Api.Common;
using Spika.Application.DTOs;
using Spika.Application.Features.Donations.Commands.CancelDonation;
using Spika.Application.Features.Donations.Commands.CreateDonation;
using Spika.Application.Features.Donations.Commands.SetTracking;
using Spika.Application.Features.Donations.Queries.GetMyDonations;

namespace Spika.Api.Controllers;

[ApiController]
[Route("api/donations")]
[Authorize(Roles = "Donor")]
public class DonationsController : ControllerBase
{
    private readonly ISender _mediator;

    public DonationsController(ISender mediator)
    {
        _mediator = mediator;
    }

    // Bağışçı bir okulun açık ihtiyaçlarına bağış yapar; paketi kargoyla doğrudan okulun adresine gönderir
    [HttpPost]
    public async Task<ActionResult<CreateDonationResult>> Create([FromBody] CreateDonationRequest request)
    {
        var result = await _mediator.Send(new CreateDonationCommand(
            User.GetUserId(),
            request.SchoolId,
            request.IsAnonymous,
            request.Items.Select(i => new DonationItemDto(i.NeedId, "-", i.Quantity, i.ItemCondition)).ToList()));

        return Ok(result);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<MyDonationDto>>> GetMine()
    {
        var result = await _mediator.Send(new GetMyDonationsQuery(User.GetUserId()));
        return Ok(result);
    }

    [HttpPut("{id:guid}/tracking")]
    public async Task<IActionResult> SetTracking(Guid id, [FromBody] SetTrackingRequest request)
    {
        await _mediator.Send(new SetTrackingCommand(User.GetUserId(), id, request.CargoCompany, request.TrackingNumber));
        return NoContent();
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        await _mediator.Send(new CancelDonationCommand(User.GetUserId(), id));
        return NoContent();
    }
}
