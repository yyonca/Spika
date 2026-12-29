using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Donations.Common;
using Spika.Application.Features.Mentoring.Common;
using Spika.Domain.Enums;

namespace Spika.Application.Features.Donations.Commands.RejectDonation;

// Okul ulaşan paketi gerekçe yazarak reddeder (ör. kabul koşullarına uymuyor); miktar ihtiyaçlara geri açılır
public record RejectDonationCommand(Guid ManagerId, Guid DonationId, string PackageCode, string Reason) : IRequest;

public class RejectDonationCommandHandler : IRequestHandler<RejectDonationCommand>
{
    private readonly IApplicationDbContext _context;

    public RejectDonationCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(RejectDonationCommand request, CancellationToken cancellationToken)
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

        donation.ReleaseReservations();
        donation.ChangeStatus(DonationStatus.RejectedBySchool, request.ManagerId, request.Reason.Trim(), DateTime.UtcNow);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
