using MediatR;
using Microsoft.AspNetCore.Mvc;
using Spika.Application.DTOs;
using Spika.Application.Features.Auth.Commands.Login;
using Spika.Application.Features.Auth.Commands.Register;
using Spika.Application.Features.Auth.Commands.RegisterMentor;
using Spika.Application.Features.Auth.Commands.RegisterSchoolManager;
using Spika.Application.Features.Schools.Queries.LookupMebSchool;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ISender _mediator;

    public AuthController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        var response = await _mediator.Send(new RegisterCommand(request));
        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var response = await _mediator.Send(new LoginCommand(request));
        return Ok(response);
    }

    // Kayıt formu: MEB adresinin hangi okula ait olduğunu gösterir (404: listede yok)
    [HttpGet("meb-school")]
    public async Task<ActionResult<MebSchoolLookupDto>> LookupMebSchool([FromQuery] string email)
    {
        return Ok(await _mediator.Send(new LookupMebSchoolQuery(email ?? string.Empty)));
    }

    [HttpPost("register-school")]
    public async Task<ActionResult<AuthResponse>> RegisterSchoolManager([FromBody] RegisterSchoolManagerCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    [HttpPost("register-mentor")]
    public async Task<ActionResult<AuthResponse>> RegisterMentor([FromBody] RegisterMentorCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }
}