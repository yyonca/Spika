using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;
using Spika.Application.Features.Donations.Common;
using Spika.Domain.Enums;

namespace Spika.Application.Features.Admin.Queries.GetSystemOverview;

public record GetSystemOverviewQuery : IRequest<SystemOverviewDto>;

public class GetSystemOverviewQueryHandler : IRequestHandler<GetSystemOverviewQuery, SystemOverviewDto>
{
    private readonly IApplicationDbContext _context;

    public GetSystemOverviewQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SystemOverviewDto> Handle(GetSystemOverviewQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var roles = await _context.Users
            .GroupBy(u => u.Role)
            .Select(g => new { Role = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        int RoleCount(UserRole role) => roles.FirstOrDefault(r => r.Role == role)?.Count ?? 0;
        var users = new UserCountsDto(roles.Sum(r => r.Count), RoleCount(UserRole.Admin),
            RoleCount(UserRole.SchoolManager), RoleCount(UserRole.Mentor), RoleCount(UserRole.Donor));

        var schoolActivity = await _context.Schools
            .Select(s => new
            {
                s.Id,
                s.Name,
                s.Province,
                s.District,
                s.StudentCount,
                s.IsVerified,
                s.IsRejected,
                ManagerEmail = s.Manager.Email,
                NeedQuantity = s.Needs.Sum(n => n.Quantity),
                FulfilledQuantity = s.Needs.Sum(n => n.FulfilledQuantity),
                ReservedQuantity = s.Needs.Sum(n => n.ReservedQuantity),
                ActiveDonations = s.Donations.Count(d => d.Status == DonationStatus.AwaitingShipment || d.Status == DonationStatus.Shipped),
                DeliveredDonations = s.Donations.Count(d => d.Status == DonationStatus.Delivered),
                MentorSessions = s.Reservations.Count(),
                CompletedMentorSessions = s.Reservations.Count(r => r.CompletedAt != null)
            })
            .ToListAsync(cancellationToken);

        var schoolRows = schoolActivity
            .Select(s => new SchoolActivityDto(s.Id, s.Name, s.Province, s.District, s.StudentCount,
                s.IsRejected ? "Rejected" : s.IsVerified ? "Verified" : "Pending",
                s.ManagerEmail, s.NeedQuantity, s.FulfilledQuantity, s.ReservedQuantity,
                s.ActiveDonations, s.DeliveredDonations, s.MentorSessions, s.CompletedMentorSessions))
            // Onay bekleyenler önce, sonra en çok açık ihtiyacı olan okullar
            .OrderBy(s => s.Status == "Pending" ? 0 : s.Status == "Verified" ? 1 : 2)
            .ThenByDescending(s => s.NeedQuantity - s.FulfilledQuantity)
            .ToList();

        var schools = new SchoolCountsDto(
            schoolActivity.Count(s => s.IsVerified),
            schoolActivity.Count(s => !s.IsVerified && !s.IsRejected),
            schoolActivity.Count(s => s.IsRejected),
            schoolActivity.Where(s => s.IsVerified).Sum(s => s.StudentCount),
            await _context.MebSchools.CountAsync(cancellationToken));

        var needs = new NeedCountsDto(
            await _context.Needs.CountAsync(cancellationToken),
            schoolActivity.Sum(s => s.NeedQuantity),
            schoolActivity.Sum(s => s.FulfilledQuantity),
            schoolActivity.Sum(s => s.ReservedQuantity));

        var donationRows = await _context.Donations
            .Select(d => new
            {
                d.Status,
                d.CreatedAt,
                d.DonorId,
                Quantity = d.DonationItems.Sum(i => i.Quantity)
            })
            .ToListAsync(cancellationToken);
        int StatusCount(DonationStatus status) => donationRows.Count(d => d.Status == status);
        var overdueCutoff = now.AddDays(-DonationRules.OverdueDays);
        var donations = new DonationCountsDto(
            donationRows.Count,
            StatusCount(DonationStatus.AwaitingShipment),
            StatusCount(DonationStatus.Shipped),
            StatusCount(DonationStatus.Delivered),
            StatusCount(DonationStatus.RejectedBySchool),
            StatusCount(DonationStatus.Cancelled),
            donationRows.Count(d => (d.Status == DonationStatus.AwaitingShipment || d.Status == DonationStatus.Shipped)
                                    && d.CreatedAt < overdueCutoff),
            donationRows.Where(d => d.Status == DonationStatus.Delivered).Sum(d => d.Quantity),
            donationRows.Select(d => d.DonorId).Distinct().Count());

        var mentors = await _context.Mentors
            .Select(m => new { m.IsVerified, m.TotalHours })
            .ToListAsync(cancellationToken);
        var reservations = await _context.Reservations
            .Select(r => new { r.Slot.StartTime, r.CompletedAt, Rating = r.Review != null ? (int?)r.Review.Rating : null })
            .ToListAsync(cancellationToken);
        var ratings = reservations.Where(r => r.Rating.HasValue).Select(r => r.Rating!.Value).ToList();
        var mentoring = new MentoringCountsDto(
            mentors.Count(m => m.IsVerified),
            mentors.Count(m => !m.IsVerified),
            await _context.Slots.CountAsync(s => s.Reservation == null && s.StartTime > now, cancellationToken),
            reservations.Count(r => r.CompletedAt == null && r.StartTime > now),
            reservations.Count(r => r.CompletedAt == null && r.StartTime <= now),
            reservations.Count(r => r.CompletedAt != null),
            mentors.Sum(m => m.TotalHours),
            ratings.Count > 0 ? Math.Round(ratings.Average(), 1) : null);

        return new SystemOverviewDto(users, schools, needs, donations, mentoring, schoolRows);
    }
}
