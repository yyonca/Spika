using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Donations.Common;
using Spika.Domain.Enums;

namespace Spika.Application.Features.Donations.Commands.CancelStaleDonations;

// Arka plan görevi her saat çalıştırır: süresi içinde kargoya verilmeyen bağışları iptal eder,
// böylece rezerve edilen miktar sonsuza kadar kilitli kalmaz. İptal edilen bağış sayısını döner.
public record CancelStaleDonationsCommand : IRequest<int>;

public class CancelStaleDonationsCommandHandler : IRequestHandler<CancelStaleDonationsCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CancelStaleDonationsCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CancelStaleDonationsCommand request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var cutoff = now.AddDays(-DonationRules.AutoCancelDays);

        var stale = await _context.Donations
            .Include(d => d.DonationItems).ThenInclude(i => i.Need)
            .Where(d => d.Status == DonationStatus.AwaitingShipment && d.CreatedAt < cutoff)
            .ToListAsync(cancellationToken);

        foreach (var donation in stale)
        {
            donation.ReleaseReservations();
            donation.ChangeStatus(DonationStatus.Cancelled, null,
                $"{DonationRules.AutoCancelDays} gün içinde kargoya verilmediği için otomatik iptal edildi.", now);
        }

        if (stale.Count > 0)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        return stale.Count;
    }
}
