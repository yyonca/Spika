using Spika.Domain.Enums;

namespace Spika.Application.DTOs;

public record RegisterRequest(
    string FullName,
    string Email,
    string Password,
    UserRole Role
);

public record LoginRequest(
    string Email,
    string Password
);

public record AuthResponse(
    Guid Id,
    string FullName,
    string Email,
    string Role,
    string Token
);