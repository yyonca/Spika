using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Donations.Common;
using Spika.Application.Features.Mentoring.Common;
using Spika.Domain.Enums;

namespace Spika.Application.Features.Donations.Commands.ReceiveDonation;

// Okul yetkilisi kutunun üzerindeki paket kodunu girerek teslim aldığını onaylar; kod paketin okula ulaştığını kanıtlar
public record ReceiveDonationCommand(Guid ManagerId, Guid DonationId, string PackageCode) : IRequest;

public class ReceiveDonationCommandHandler : IRequestHandler<ReceiveDonationCommand>
{
    private readonly IApplicationDbContext _context;

    public ReceiveDonationCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(ReceiveDonationCommand request, CancellationToken cancellationToken)
    {
        var school = await _context.GetManagedSchoolAsync(request.ManagerId, cancellationToken);

        var donation = await _context.Donations
            .Include(d => d.DonationItems).ThenInclude(i => i.Need)
            .FirstOrDefaultAsync(d => d.Id == request.DonationId && d.SchoolId == school.Id, cancellationToken)
            ?? throw new NotFoundException("Bağış bulunamadı.");

        if (!DonationRules.CanRespond(donation))
        {
            throw new ConflictException("Bu bağış için işlem zaten tamamlandı.");
        }

        if (!DonationRules.CodeMatches(donation, request.PackageCode))
        {
            throw new ConflictException("Paket kodu bu bağışla eşleşmiyor. Kutunun üzerindeki kodu kontrol edin.");
        }

        var now = DateTime.UtcNow;
        donation.FulfillNeeds();
        donation.DeliveredAt = now;
        donation.ChangeStatus(DonationStatus.Delivered, request.ManagerId, "Okul paket koduyla teslim aldı.", now);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
