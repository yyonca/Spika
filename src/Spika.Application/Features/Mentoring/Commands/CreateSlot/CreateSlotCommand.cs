using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Domain.Entities;

namespace Spika.Application.Features.Mentoring.Commands.CreateSlot;

// Mentor müsait olduğu bir zaman aralığını (slot) açar; okullar sonraki sürümde bu slotları rezerve eder
public record CreateSlotCommand(
    Guid UserId,
    DateTime StartTime,
    DateTime EndTime
) : IRequest<Guid>;

public class CreateSlotCommandHandler : IRequestHandler<CreateSlotCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateSlotCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateSlotCommand request, CancellationToken cancellationToken)
    {
        var mentor = await _context.Mentors.FirstOrDefaultAsync(m => m.UserId == request.UserId, cancellationToken)
            ?? throw new NotFoundException("Mentor profili bulunamadı.");

        if (!mentor.IsVerified)
        {
            throw new ForbiddenException("Mentor profiliniz admin onayı bekliyor; onaydan sonra slot açabilirsiniz.");
        }

        // PostgreSQL timestamptz yalnızca UTC kabul eder
        var start = request.StartTime.ToUniversalTime();
        var end = request.EndTime.ToUniversalTime();

        var overlaps = await _context.Slots.AnyAsync(
            s => s.MentorId == mentor.Id && s.StartTime < end && start < s.EndTime,
            cancellationToken);

        if (overlaps)
        {
            throw new ConflictException("Bu saat aralığında zaten açık bir slotunuz var.");
        }

        var slot = new Slot
        {
            Id = Guid.NewGuid(),
            MentorId = mentor.Id,
            StartTime = start,
            EndTime = end,
            CreatedAt = DateTime.UtcNow
        };

        _context.Slots.Add(slot);
        await _context.SaveChangesAsync(cancellationToken);

        return slot.Id;
    }
}
