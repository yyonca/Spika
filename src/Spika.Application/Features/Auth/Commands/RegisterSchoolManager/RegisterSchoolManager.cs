using MediatR;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Spika.Application.DTOs;
using Spika.Application.Features.Schools.Common;
using Spika.Domain.Enums;
using Spika.Domain.Entities;

namespace Spika.Application.Features.Auth.Commands.RegisterSchoolManager;

// Okul yetkilisi okulun MEB kurumsal e-postasıyla kayıt olur. Kurum kodu MEB listesinde varsa okul otomatik
// onaylanır; yoksa kayıt reddedilir ve hesap açılmaz. Okulun adı, türü, il/ilçesi ve konumu MEB verisinden gelir.
public record RegisterSchoolManagerCommand(
    string FullName,
    string Email,
    string Password,
    int StudentCount,
    string Address
) : IRequest<AuthResponse>;

public class RegisterSchoolManagerCommandHandler : IRequestHandler<RegisterSchoolManagerCommand, AuthResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public RegisterSchoolManagerCommandHandler(IApplicationDbContext context, IJwtTokenGenerator jwtTokenGenerator)
    {
        _context = context;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse> Handle(RegisterSchoolManagerCommand request, CancellationToken cancellationToken)
    {
        // E-posta büyük/küçük harf ve boşluktan bağımsız eşleşir
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _context.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            throw new ConflictException("Bu e-posta adresi zaten kullanılıyor.");
        }

        var mebSchool = await MebSchoolRegistry.FindRegistrableAsync(_context, email, cancellationToken);
        var now = DateTime.UtcNow;

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Email = email,
            Role = UserRole.SchoolManager,
            CreatedAt = now
        };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.Password);

        _context.Users.Add(user);
        _context.Schools.Add(MebSchoolRegistry.CreateSchool(mebSchool, user.Id, request.StudentCount, request.Address, now));

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Aynı anda aynı okul ya da e-postayla iki kayıt: MebCode ve Email üzerindeki unique index'ler
            throw new ConflictException("Bu okul ya da e-posta adresi az önce kaydedildi. Giriş yapmayı deneyin.");
        }

        var token = _jwtTokenGenerator.GenerateToken(user);
        return new AuthResponse(user.Id, user.FullName, user.Email, user.Role.ToString(), token);
    }
}
