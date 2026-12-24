using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Mentoring.Common;

namespace Spika.Application.Features.Mentoring.Commands.CancelReservation;

// Okul henüz başlamamış rezervasyonunu iptal eder; slot yeniden boşa çıkar
public record CancelReservationCommand(Guid UserId, Guid ReservationId) : IRequest;

public class CancelReservationCommandHandler : IRequestHandler<CancelReservationCommand>
{
    private readonly IApplicationDbContext _context;

    public CancelReservationCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(CancelReservationCommand request, CancellationToken cancellationToken)
    {
        var school = await _context.GetManagedSchoolAsync(request.UserId, cancellationToken);

        var reservation = await _context.Reservations
            .Include(r => r.Slot)
            .FirstOrDefaultAsync(r => r.Id == request.ReservationId && r.SchoolId == school.Id, cancellationToken)
            ?? throw new NotFoundException("Rezervasyon bulunamadı.");

        if (reservation.CompletedAt != null)
        {
            throw new ConflictException("Tamamlanan seans iptal edilemez.");
        }

        if (reservation.Slot.StartTime <= DateTime.UtcNow)
        {
            throw new ConflictException("Başlamış ya da geçmiş bir seans iptal edilemez.");
        }

        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
