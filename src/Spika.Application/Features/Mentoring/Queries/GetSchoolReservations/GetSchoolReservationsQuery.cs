using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;
using Spika.Application.Features.Mentoring.Common;

namespace Spika.Application.Features.Mentoring.Queries.GetSchoolReservations;

// Okulun tüm mentor rezervasyonları; tamamlanmamışlar önce, tarihe göre sıralı
public record GetSchoolReservationsQuery(Guid UserId) : IRequest<List<SchoolReservationDto>>;

public class GetSchoolReservationsQueryHandler : IRequestHandler<GetSchoolReservationsQuery, List<SchoolReservationDto>>
{
    private readonly IApplicationDbContext _context;

    public GetSchoolReservationsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<SchoolReservationDto>> Handle(GetSchoolReservationsQuery request, CancellationToken cancellationToken)
    {
        var school = await _context.GetManagedSchoolAsync(request.UserId, cancellationToken);

        return await _context.Reservations
            .Where(r => r.SchoolId == school.Id)
            .OrderBy(r => r.CompletedAt != null)
            .ThenBy(r => r.Slot.StartTime)
            .Select(r => new SchoolReservationDto(
                r.Id,
                r.Slot.StartTime,
                r.Slot.EndTime,
                r.Slot.Mentor.User.FullName,
                r.Slot.Mentor.Expertise,
                r.Topic,
                r.MeetingLink,
                r.CompletedAt != null,
                r.Review != null ? r.Review.Rating : null,
                r.Review != null ? r.Review.Comment : null))
            .ToListAsync(cancellationToken);
    }
}
