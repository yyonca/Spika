using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;

namespace Spika.Application.Features.Admin.Queries.GetAdminStats;

public record GetAdminStatsQuery : IRequest<AdminStatsDto>;

public record AdminStatsDto(
    int PendingSchools,
    int VerifiedSchools,
    int PendingMentors,
    int Users
);

public class GetAdminStatsQueryHandler : IRequestHandler<GetAdminStatsQuery, AdminStatsDto>
{
    private readonly IApplicationDbContext _context;

    public GetAdminStatsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AdminStatsDto> Handle(GetAdminStatsQuery request, CancellationToken cancellationToken)
    {
        var pending = await _context.Schools.CountAsync(s => !s.IsVerified && !s.IsRejected, cancellationToken);
        var verified = await _context.Schools.CountAsync(s => s.IsVerified, cancellationToken);
        var pendingMentors = await _context.Mentors.CountAsync(m => !m.IsVerified, cancellationToken);
        var users = await _context.Users.CountAsync(cancellationToken);

        return new AdminStatsDto(pending, verified, pendingMentors, users);
    }
}
