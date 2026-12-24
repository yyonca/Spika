using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Mentoring.Common;
using Spika.Domain.Entities;

namespace Spika.Application.Features.Mentoring.Commands.ReserveSlot;

// Doğrulanmış okul, onaylı bir mentorun boş slotunu bir konu belirterek rezerve eder
public record ReserveSlotCommand(Guid UserId, Guid SlotId, string Topic) : IRequest<Guid>;

public class ReserveSlotCommandHandler : IRequestHandler<ReserveSlotCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public ReserveSlotCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(ReserveSlotCommand request, CancellationToken cancellationToken)
    {
        var school = await _context.GetManagedSchoolAsync(request.UserId, cancellationToken);

        if (!school.IsVerified)
        {
            throw new ForbiddenException("Okulunuz admin onayı bekliyor; onaydan sonra mentor seansı rezerve edebilirsiniz.");
        }

        var slot = await _context.Slots
            .Include(s => s.Mentor)
            .Include(s => s.Reservation)
            .FirstOrDefaultAsync(s => s.Id == request.SlotId, cancellationToken)
            ?? throw new NotFoundException("Slot bulunamadı.");

        if (!slot.Mentor.IsVerified)
        {
            throw new NotFoundException("Slot bulunamadı.");
        }

        if (slot.Reservation != null)
        {
            throw new ConflictException("Bu slot başka bir okul tarafından rezerve edildi.");
        }

        if (slot.StartTime <= DateTime.UtcNow)
        {
            throw new ConflictException("Başlamış ya da geçmiş bir slot rezerve edilemez.");
        }

        var schoolBusy = await _context.Reservations.AnyAsync(
            r => r.SchoolId == school.Id && r.Slot.StartTime < slot.EndTime && slot.StartTime < r.Slot.EndTime,
            cancellationToken);

        if (schoolBusy)
        {
            throw new ConflictException("Okulunuzun bu saat aralığında başka bir mentor seansı var.");
        }

        var reservation = new Reservation
        {
            Id = Guid.NewGuid(),
            SlotId = slot.Id,
            SchoolId = school.Id,
            Topic = request.Topic.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Reservations.Add(reservation);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // SlotId üzerindeki unique index: aynı anda iki okul aynı slotu almaya çalıştı
            throw new ConflictException("Bu slot başka bir okul tarafından rezerve edildi.");
        }

        return reservation.Id;
    }
}
