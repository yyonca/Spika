using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spika.Api.Common;
using Spika.Application.DTOs;
using Spika.Application.Features.Donations.Commands.CreateDonation;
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

    // Bağışçı bir okulun açık ihtiyaçlarına bağış yapar; ürün adları ihtiyaçlardan alınır
    [HttpPost]
    public async Task<ActionResult<CreateDonationResponse>> Create([FromBody] CreateDonationRequest request)
    {
        var packageCode = await _mediator.Send(new CreateDonationCommand(
            User.GetUserId(),
            request.SchoolId,
            request.DeliveryMethod,
            request.IsAnonymous,
            request.Items.Select(i => new DonationItemDto(i.NeedId, "-", i.Quantity, i.ItemCondition)).ToList()));

        return Ok(new CreateDonationResponse(packageCode));
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<MyDonationDto>>> GetMine()
    {
        var result = await _mediator.Send(new GetMyDonationsQuery(User.GetUserId()));
        return Ok(result);
    }
}
