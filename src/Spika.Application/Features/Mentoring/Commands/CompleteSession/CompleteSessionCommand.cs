using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Mentoring.Common;

namespace Spika.Application.Features.Mentoring.Commands.CompleteSession;

// Mentor seans başladıktan sonra seansı tamamlandı olarak işaretler; süre gönüllülük saatine eklenir
public record CompleteSessionCommand(Guid UserId, Guid ReservationId) : IRequest;

public class CompleteSessionCommandHandler : IRequestHandler<CompleteSessionCommand>
{
    private readonly IApplicationDbContext _context;

    public CompleteSessionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(CompleteSessionCommand request, CancellationToken cancellationToken)
    {
        var mentor = await _context.GetMentorAsync(request.UserId, cancellationToken);

        var reservation = await _context.Reservations
            .Include(r => r.Slot)
            .FirstOrDefaultAsync(r => r.Id == request.ReservationId && r.Slot.MentorId == mentor.Id, cancellationToken)
            ?? throw new NotFoundException("Seans bulunamadı.");

        if (reservation.CompletedAt != null)
        {
            throw new ConflictException("Bu seans zaten tamamlandı olarak işaretlendi.");
        }

        if (reservation.Slot.StartTime > DateTime.UtcNow)
        {
            throw new ConflictException("Seans başlamadan tamamlandı olarak işaretlenemez.");
        }

        reservation.CompletedAt = DateTime.UtcNow;

        // Gönüllülük saati tam saat olarak tutulur; 30 dakikalık seans da 1 saat sayılır
        var hours = (int)Math.Ceiling((reservation.Slot.EndTime - reservation.Slot.StartTime).TotalHours);
        mentor.TotalHours += Math.Max(1, hours);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
