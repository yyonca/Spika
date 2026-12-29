using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;

namespace Spika.Application.Features.Admin.Queries.GetMentorActivity;

// Tüm mentorların ne kadar slot açtığı, kaç seans yaptığı, hangi okullara ulaştığı ve aldığı puanlar
public record GetMentorActivityQuery : IRequest<List<MentorActivityDto>>;

public class GetMentorActivityQueryHandler : IRequestHandler<GetMentorActivityQuery, List<MentorActivityDto>>
{
    private readonly IApplicationDbContext _context;

    public GetMentorActivityQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MentorActivityDto>> Handle(GetMentorActivityQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var mentors = await _context.Mentors
            .Select(m => new
            {
                m.Id,
                m.User.FullName,
                m.User.Email,
                m.Expertise,
                m.GradeLevels,
                m.IsVerified,
                m.CreatedAt,
                m.TotalHours,
                Slots = m.Slots.Select(s => new
                {
                    s.StartTime,
                    s.EndTime,
                    Reservation = s.Reservation == null ? null : new
                    {
                        s.Reservation.Id,
                        s.Reservation.SchoolId,
                        SchoolName = s.Reservation.School.Name,
                        s.Reservation.School.Province,
                        s.Reservation.School.District,
                        s.Reservation.Topic,
                        s.Reservation.CompletedAt,
                        Rating = s.Reservation.Review != null ? (int?)s.Reservation.Review.Rating : null,
                        Comment = s.Reservation.Review != null ? s.Reservation.Review.Comment : null
                    }
                }).ToList()
            })
            .ToListAsync(cancellationToken);

        return mentors
            .Select(m =>
            {
                var booked = m.Slots.Where(s => s.Reservation != null).ToList();
                var sessions = booked
                    .Select(s => new MentorActivitySessionDto(
                        s.Reservation!.Id,
                        s.StartTime,
                        s.EndTime,
                        s.Reservation.SchoolName,
                        s.Reservation.Province,
                        s.Reservation.District,
                        s.Reservation.Topic,
                        s.Reservation.Rating.HasValue ? "Reviewed"
                            : s.Reservation.CompletedAt.HasValue ? "Completed"
                            : s.StartTime > now ? "Upcoming"
                            : "AwaitingCompletion",
                        s.Reservation.Rating,
                        s.Reservation.Comment))
                    .OrderByDescending(s => s.StartTime)
                    .ToList();
                var ratings = sessions.Where(s => s.Rating.HasValue).Select(s => s.Rating!.Value).ToList();
                var past = sessions.Where(s => s.StartTime <= now).ToList();

                return new MentorActivityDto(
                    m.Id,
                    m.FullName,
                    m.Email,
                    m.Expertise,
                    m.GradeLevels,
                    m.IsVerified,
                    m.CreatedAt,
                    m.TotalHours,
                    m.Slots.Count,
                    m.Slots.Count(s => s.Reservation == null && s.StartTime > now),
                    m.Slots.Count(s => s.Reservation == null && s.StartTime <= now),
                    sessions.Count(s => s.State == "Upcoming"),
                    sessions.Count(s => s.State == "AwaitingCompletion"),
                    sessions.Count(s => s.State is "Completed" or "Reviewed"),
                    booked.Select(s => s.Reservation!.SchoolId).Distinct().Count(),
                    ratings.Count > 0 ? Math.Round(ratings.Average(), 1) : null,
                    ratings.Count,
                    past.Count > 0 ? past.Max(s => s.StartTime) : null,
                    sessions);
            })
            // Onay bekleyenler en üstte, sonra en çok seans yapanlar
            .OrderBy(m => m.IsVerified)
            .ThenByDescending(m => m.CompletedSessions)
            .ThenByDescending(m => m.TotalHours)
            .ThenBy(m => m.FullName)
            .ToList();
    }
}
