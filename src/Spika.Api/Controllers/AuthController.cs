using MediatR;
using Microsoft.AspNetCore.Mvc;
using Spika.Application.DTOs;
using Spika.Application.Features.Auth.Commands.Login;
using Spika.Application.Features.Auth.Commands.Register;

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
}