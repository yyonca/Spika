using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;
using Spika.Application.Features.Mentoring.Common;

namespace Spika.Application.Features.Mentoring.Queries.GetMySlots;

public record GetMySlotsQuery(Guid UserId) : IRequest<List<MentorSlotDto>>;

public class GetMySlotsQueryHandler : IRequestHandler<GetMySlotsQuery, List<MentorSlotDto>>
{
    private readonly IApplicationDbContext _context;

    public GetMySlotsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MentorSlotDto>> Handle(GetMySlotsQuery request, CancellationToken cancellationToken)
    {
        var mentor = await _context.GetMentorAsync(request.UserId, cancellationToken);
        var now = DateTime.UtcNow;

        return await _context.Slots
            .Where(s => s.MentorId == mentor.Id)
            .OrderBy(s => s.StartTime)
            .Select(s => new MentorSlotDto(
                s.Id,
                s.StartTime,
                s.EndTime,
                s.Reservation == null
                    ? (s.StartTime < now ? "Expired" : "Open")
                    : (s.Reservation.CompletedAt != null ? "Completed" : "Booked"),
                s.Reservation != null ? s.Reservation.School.Name : null,
                s.Reservation != null ? s.Reservation.Topic : null))
            .ToListAsync(cancellationToken);
    }
}
