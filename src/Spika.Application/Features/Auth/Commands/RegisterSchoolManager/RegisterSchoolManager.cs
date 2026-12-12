using MediatR;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Spika.Application.DTOs;
using Spika.Domain.Enums;
using Spika.Domain.Entities;

namespace Spika.Application.Features.Auth.Commands.RegisterSchoolManager;

public record RegisterSchoolManagerCommand(
    string FullName,
    string Email,
    string Password,
    string SchoolName,
    SchoolType SchoolType,
    int StudentCount,
    string Province,
    string District,
    double Latitude,
    double Longitude 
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
            Role = UserRole.SchoolManager,
            CreatedAt = DateTime.UtcNow
        };

        var passwordHasher = new PasswordHasher<User>();
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        _context.Users.Add(user);

        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = request.SchoolName,
            Type = request.SchoolType,
            StudentCount = request.StudentCount,
            Province = request.Province,
            District = request.District,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            IsVerified = false,
            IsDigitallyReady = false,
            ManagerId = user.Id,
            CreatedAt = DateTime.UtcNow
        };

        _context.Schools.Add(school);
        await _context.SaveChangesAsync(cancellationToken);

        var token = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponse( user.Id, user.FullName, user.Email, user.Role.ToString(), token);
        
            
    }
}