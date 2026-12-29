using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Domain.Enums;

namespace Spika.Application.Features.Donations.Commands.SetTrackingCheck;

// Admin takip numarasını kargo firmasının sitesinden elle kontrol edip işaretler.
// Kontrol isteğe bağlıdır ve bağışın durumunu değiştirmez; zorunlu onay admini "sanal depoya" çevirirdi.
public record SetTrackingCheckCommand(Guid AdminId, Guid DonationId, TrackingCheckStatus Status) : IRequest;

public class SetTrackingCheckCommandHandler : IRequestHandler<SetTrackingCheckCommand>
{
    private readonly IApplicationDbContext _context;

    public SetTrackingCheckCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(SetTrackingCheckCommand request, CancellationToken cancellationToken)
    {
        var donation = await _context.Donations.FirstOrDefaultAsync(d => d.Id == request.DonationId, cancellationToken)
            ?? throw new NotFoundException("Bağış bulunamadı.");

        if (donation.TrackingNumber is null)
        {
            throw new ConflictException("Bağışçı henüz takip numarası girmedi.");
        }

        var cleared = request.Status == TrackingCheckStatus.NotChecked;
        donation.TrackingCheck = request.Status;
        donation.TrackingCheckedAt = cleared ? null : DateTime.UtcNow;
        donation.TrackingCheckedById = cleared ? null : request.AdminId;

        await _context.SaveChangesAsync(cancellationToken);
    }
}
