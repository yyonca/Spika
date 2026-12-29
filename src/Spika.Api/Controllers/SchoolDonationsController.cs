using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spika.Api.Common;
using Spika.Application.DTOs;
using Spika.Application.Features.Donations.Commands.ReceiveDonation;
using Spika.Application.Features.Donations.Commands.RejectDonation;
using Spika.Application.Features.Donations.Queries.GetIncomingDonations;

namespace Spika.Api.Controllers;

// Okul yetkilisi gelen bağışları görür; kutudaki paket koduyla teslim alır ya da reddeder
[ApiController]
[Route("api/school/donations")]
[Authorize(Roles = "SchoolManager")]
public class SchoolDonationsController : ControllerBase
{
    private readonly ISender _mediator;

    public SchoolDonationsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<IncomingDonationDto>>> GetIncoming()
    {
        var result = await _mediator.Send(new GetIncomingDonationsQuery(User.GetUserId()));
        return Ok(result);
    }

    [HttpPost("{id:guid}/receive")]
    public async Task<IActionResult> Receive(Guid id, [FromBody] ReceiveDonationRequest request)
    {
        await _mediator.Send(new ReceiveDonationCommand(User.GetUserId(), id, request.PackageCode));
        return NoContent();
    }

    [HttpPost("{id:guid}/reject")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectDonationRequest request)
    {
        await _mediator.Send(new RejectDonationCommand(User.GetUserId(), id, request.PackageCode, request.Reason));
        return NoContent();
    }
}
