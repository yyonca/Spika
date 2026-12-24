using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;

namespace Spika.Application.Features.Mentoring.Queries.GetAvailableSlots;

// Onaylı mentorların henüz başlamamış ve rezerve edilmemiş slotları, mentorun ortalama puanıyla
public record GetAvailableSlotsQuery : IRequest<List<AvailableSlotDto>>;

public class GetAvailableSlotsQueryHandler : IRequestHandler<GetAvailableSlotsQuery, List<AvailableSlotDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAvailableSlotsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<AvailableSlotDto>> Handle(GetAvailableSlotsQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var slots = await _context.Slots
            .Where(s => s.Reservation == null && s.StartTime > now && s.Mentor.IsVerified)
            .OrderBy(s => s.StartTime)
            .Select(s => new AvailableSlotDto(
                s.Id,
                s.Mentor.User.FullName,
                s.Mentor.Expertise,
                s.Mentor.GradeLevels,
                s.StartTime,
                s.EndTime,
                _context.Reviews
                    .Where(r => r.Reservation.Slot.MentorId == s.MentorId)
                    .Average(r => (double?)r.Rating)))
            .ToListAsync(cancellationToken);

        return slots
            .Select(s => s with { MentorRating = s.MentorRating is null ? null : Math.Round(s.MentorRating.Value, 1) })
            .ToList();
    }
}
