using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;

namespace Spika.Api.Controllers;

// Geliştirme kolaylığı: giriş sayfasında kullanıcıları listeleyip parolasız giriş yapmayı sağlar.
// Yalnızca Development ortamında çalışır, diğer ortamlarda 404 döner.
[ApiController]
[Route("api/dev")]
public class DevController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IWebHostEnvironment _environment;

    public DevController(IApplicationDbContext context, IJwtTokenGenerator jwtTokenGenerator, IWebHostEnvironment environment)
    {
        _context = context;
        _jwtTokenGenerator = jwtTokenGenerator;
        _environment = environment;
    }

    public record DevUserDto(Guid Id, string FullName, string Email, string Role);

    // Giriş sayfasındaki hızlı giriş listesinde yalnızca demo hesapları görünür
    private static readonly string[] QuickLoginEmails =
    [
        "admin@spika.com",
        "donor@spika.com",
        "mentor@gmail.com",
        "kozakli@spika.com"
    ];

    [HttpGet("users")]
    public async Task<ActionResult<List<DevUserDto>>> GetUsers(CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment()) return NotFound();

        var users = await _context.Users
            .Where(u => QuickLoginEmails.Contains(u.Email))
            .OrderBy(u => u.Role)
            .ThenBy(u => u.FullName)
            .Select(u => new DevUserDto(u.Id, u.FullName, u.Email, u.Role.ToString()))
            .ToListAsync(cancellationToken);

        return Ok(users);
    }

    [HttpPost("login/{id:guid}")]
    public async Task<ActionResult<AuthResponse>> LoginAs(Guid id, CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment()) return NotFound();

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user is null) return NotFound();

        var token = _jwtTokenGenerator.GenerateToken(user);
        return Ok(new AuthResponse(user.Id, user.FullName, user.Email, user.Role.ToString(), token));
    }
}
