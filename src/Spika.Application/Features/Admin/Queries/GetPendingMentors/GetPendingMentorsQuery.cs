using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;

namespace Spika.Application.Features.Admin.Queries.GetPendingMentors;

public record GetPendingMentorsQuery() : IRequest<List<PendingMentorDto>>;

public record PendingMentorDto(
    Guid MentorId,
    string FullName,
    string Email,
    string Expertise,
    string GradeLevels,
    DateTime CreatedAt
);

public class GetPendingMentorsQueryHandler : IRequestHandler<GetPendingMentorsQuery, List<PendingMentorDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPendingMentorsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PendingMentorDto>> Handle(GetPendingMentorsQuery request, CancellationToken cancellationToken)
    {
        var mentors = await _context.Mentors
            .Include(m => m.User)
            .Where(m => !m.IsVerified)
            .ToListAsync(cancellationToken);
            
        return mentors.Select(m => new PendingMentorDto(
            m.Id,
            m.User.FullName,
            m.User.Email,
            m.Expertise,
            m.GradeLevels,
            m.CreatedAt
        )).ToList();
    }
}