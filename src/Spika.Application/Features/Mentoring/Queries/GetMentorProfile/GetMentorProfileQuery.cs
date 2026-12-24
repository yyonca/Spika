using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;

namespace Spika.Application.Features.Mentoring.Queries.GetMentorProfile;

public record GetMentorProfileQuery(Guid UserId) : IRequest<MentorProfileDto>;

public class GetMentorProfileQueryHandler : IRequestHandler<GetMentorProfileQuery, MentorProfileDto>
{
    private readonly IApplicationDbContext _context;

    public GetMentorProfileQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MentorProfileDto> Handle(GetMentorProfileQuery request, CancellationToken cancellationToken)
    {
        var mentor = await _context.Mentors
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.UserId == request.UserId, cancellationToken)
            ?? throw new NotFoundException("Mentor profili bulunamadı.");

        var now = DateTime.UtcNow;
        var slots = _context.Slots.Where(s => s.MentorId == mentor.Id);

        var openSlots = await slots.CountAsync(s => s.Reservation == null && s.StartTime > now, cancellationToken);
        var upcoming = await slots.CountAsync(s => s.Reservation != null && s.Reservation.CompletedAt == null, cancellationToken);
        var completed = await slots.CountAsync(s => s.Reservation != null && s.Reservation.CompletedAt != null, cancellationToken);

        var averageRating = await _context.Reviews
            .Where(r => r.Reservation.Slot.MentorId == mentor.Id)
            .Select(r => (double?)r.Rating)
            .AverageAsync(cancellationToken);

        return new MentorProfileDto(
            mentor.User.FullName,
            mentor.Expertise,
            mentor.GradeLevels,
            mentor.IsVerified,
            mentor.TotalHours,
            openSlots,
            upcoming,
            completed,
            averageRating is null ? null : Math.Round(averageRating.Value, 1));
    }
}
