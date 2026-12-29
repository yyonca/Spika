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

    public record DevUserDto(Guid Id, string FullName, string Email, string Role, string Password, string Note);

    private record DemoAccount(string Email, string Password, string Note);

    // Giriş sayfasındaki hızlı giriş listesi: DbInitializer'daki demo hesapları, gösterim sırasıyla.
    // Parolalar yalnızca bu geliştirme listesinde görünür; seed verisindeki parolalarla aynı olmalı.
    private static readonly DemoAccount[] DemoAccounts =
    [
        new("admin@spika.com", "Admin123*", "Okul/mentor onayı, kargo takibi"),
        new("donor@spika.com", "Donor123*", "Bağış yap, kargo bilgisi gir, iptal et"),
        new("kozakli@spika.com", "Manager123*", "Gecikmiş bağış, mentorluk seansları"),
        new("cukurca@spika.com", "Manager123*", "Yolda bağış: K-2026-CKR2TB ile teslim al"),
        new("dogubayazit@spika.com", "Manager123*", "Kargo bekleyen bağış"),
        new("patnos@spika.com", "Manager123*", "Onay bekleyen okul"),
        new("mentor@gmail.com", "Mentor123*", "Onaylı mentor: takvim ve seanslar"),
        new("can.mentor@gmail.com", "Mentor123*", "Onay bekleyen mentor")
    ];

    [HttpGet("users")]
    public async Task<ActionResult<List<DevUserDto>>> GetUsers(CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment()) return NotFound();

        var emails = DemoAccounts.Select(a => a.Email).ToArray();
        var users = await _context.Users
            .Where(u => emails.Contains(u.Email))
            .Select(u => new { u.Id, u.FullName, u.Email, Role = u.Role.ToString() })
            .ToListAsync(cancellationToken);

        var result = DemoAccounts
            .Select(a => (Account: a, User: users.FirstOrDefault(u => u.Email == a.Email)))
            .Where(x => x.User is not null)
            .Select(x => new DevUserDto(x.User!.Id, x.User.FullName, x.User.Email, x.User.Role, x.Account.Password, x.Account.Note))
            .ToList();

        return Ok(result);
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
