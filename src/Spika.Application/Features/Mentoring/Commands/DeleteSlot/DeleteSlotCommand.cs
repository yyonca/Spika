using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Mentoring.Common;

namespace Spika.Application.Features.Mentoring.Commands.DeleteSlot;

// Mentor yalnızca henüz rezerve edilmemiş slotunu silebilir
public record DeleteSlotCommand(Guid UserId, Guid SlotId) : IRequest;

public class DeleteSlotCommandHandler : IRequestHandler<DeleteSlotCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteSlotCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteSlotCommand request, CancellationToken cancellationToken)
    {
        var mentor = await _context.GetMentorAsync(request.UserId, cancellationToken);

        var slot = await _context.Slots
            .Include(s => s.Reservation)
            .FirstOrDefaultAsync(s => s.Id == request.SlotId && s.MentorId == mentor.Id, cancellationToken)
            ?? throw new NotFoundException("Slot bulunamadı.");

        if (slot.Reservation != null)
        {
            throw new ConflictException("Bu slot bir okul tarafından rezerve edildi; silinemez.");
        }

        _context.Slots.Remove(slot);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
