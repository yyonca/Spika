using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;
using Spika.Domain.Entities;
using Spika.Domain.Enums;

namespace Spika.Application.Features.Auth.Commands.RegisterMentor;

public record RegisterMentorCommand(
    string FullName,
    string Email,
    string Password,
    string Expertise,
    string GradeLevels
) : IRequest<AuthResponse>;

public class RegisterMentorCommandHandler : IRequestHandler<RegisterMentorCommand, AuthResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public RegisterMentorCommandHandler(IApplicationDbContext context, IJwtTokenGenerator jwtTokenGenerator)
    {
        _context = context;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse> Handle(RegisterMentorCommand request, CancellationToken cancellationToken)
    {
        // E-posta büyük/küçük harf ve boşluktan bağımsız eşleşir
        var email = request.Email.Trim().ToLowerInvariant();
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        if (existingUser != null)
        {
            throw new ConflictException("Bu e-posta adresi zaten kullanılıyor.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Email = email,
            Role = UserRole.Mentor,
            CreatedAt = DateTime.UtcNow
        };

        var passwordHasher = new PasswordHasher<User>();
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        _context.Users.Add(user);

        var mentor = new Mentor
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Expertise = request.Expertise,
            GradeLevels = request.GradeLevels,
            IsVerified = false,
            TotalHours = 0,
            CreatedAt = DateTime.UtcNow
        };

        _context.Mentors.Add(mentor);

        await _context.SaveChangesAsync(cancellationToken);

        var token = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponse(user.Id, user.FullName, user.Email, user.Role.ToString(), token);

    }
}

