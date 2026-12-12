using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;

namespace Spika.Application.Features.Schools.Queries.GetPendingSchools;

public record GetPendingSchoolsQuery() : IRequest<List<PendingSchoolDto>>;

public record PendingSchoolDto(
    Guid Id,
    string Name,
    string Province,
    string District,
    double Latitude,
    double Longitude,
    int StudentCount,
    string ManagerEmail,
    DateTime CreatedAt
);

public class GetPendingSchoolsQueryHandler : IRequestHandler<GetPendingSchoolsQuery, List<PendingSchoolDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPendingSchoolsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PendingSchoolDto>> Handle(GetPendingSchoolsQuery request, CancellationToken cancellationToken)
    {
        var schools = await _context.Schools
            .Include(s => s.Manager)
            .Where(s => !s.IsVerified && !s.IsRejected)
            .ToListAsync(cancellationToken);

        return schools.Select(s => new PendingSchoolDto(
            s.Id,
            s.Name,
            s.Province,
            s.District,
            s.Latitude,
            s.Longitude,
            s.StudentCount,
            s.Manager?.Email ?? string.Empty,
            s.CreatedAt
        )).ToList();
    }
}