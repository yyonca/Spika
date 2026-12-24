using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Mentoring.Common;

namespace Spika.Application.Features.Mentoring.Commands.SetMeetingLink;

// Mentor rezerve edilen seansa çevrim içi toplantı bağlantısı ekler; okul bağlantıyı rezervasyonlarında görür
public record SetMeetingLinkCommand(Guid UserId, Guid ReservationId, string MeetingLink) : IRequest;

public class SetMeetingLinkCommandHandler : IRequestHandler<SetMeetingLinkCommand>
{
    private readonly IApplicationDbContext _context;

    public SetMeetingLinkCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(SetMeetingLinkCommand request, CancellationToken cancellationToken)
    {
        var mentor = await _context.GetMentorAsync(request.UserId, cancellationToken);

        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == request.ReservationId && r.Slot.MentorId == mentor.Id, cancellationToken)
            ?? throw new NotFoundException("Seans bulunamadı.");

        if (reservation.CompletedAt != null)
        {
            throw new ConflictException("Tamamlanan seansın bağlantısı değiştirilemez.");
        }

        reservation.MeetingLink = request.MeetingLink.Trim();
        await _context.SaveChangesAsync(cancellationToken);
    }
}
