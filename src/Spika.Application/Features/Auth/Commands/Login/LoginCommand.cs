using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;
using Spika.Domain.Entities;

namespace Spika.Application.Features.Auth.Commands.Login;

public record LoginCommand(LoginRequest Request) : IRequest<AuthResponse>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginCommandHandler(IApplicationDbContext context, IJwtTokenGenerator jwtTokenGenerator)
    {
        _context = context;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // E-posta büyük/küçük harf ve boşluktan bağımsız eşleşir
        var email = request.Request.Email.Trim().ToLowerInvariant();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        if (user == null)
        {
            throw new AuthenticationException("E-posta veya parola hatalı.");
        }

        var passwordHasher = new PasswordHasher<User>();
        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Request.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            throw new AuthenticationException("E-posta veya parola hatalı.");
        }

        var token = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponse(user.Id, user.FullName, user.Email, user.Role.ToString(), token);
    }
}