using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;
using Spika.Application.Features.Mentoring.Common;

namespace Spika.Application.Features.Mentoring.Queries.GetMentorSessions;

// Mentorun rezerve edilmiş tüm seansları; yaklaşanlar önce gelir
public record GetMentorSessionsQuery(Guid UserId) : IRequest<List<MentorSessionDto>>;

public class GetMentorSessionsQueryHandler : IRequestHandler<GetMentorSessionsQuery, List<MentorSessionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetMentorSessionsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MentorSessionDto>> Handle(GetMentorSessionsQuery request, CancellationToken cancellationToken)
    {
        var mentor = await _context.GetMentorAsync(request.UserId, cancellationToken);

        return await _context.Reservations
            .Where(r => r.Slot.MentorId == mentor.Id)
            .OrderBy(r => r.CompletedAt != null)
            .ThenBy(r => r.Slot.StartTime)
            .Select(r => new MentorSessionDto(
                r.Id,
                r.Slot.StartTime,
                r.Slot.EndTime,
                r.School.Name,
                r.School.Province,
                r.School.District,
                r.Topic,
                r.MeetingLink,
                r.CompletedAt != null,
                r.Review != null ? r.Review.Rating : null,
                r.Review != null ? r.Review.Comment : null))
            .ToListAsync(cancellationToken);
    }
}
