using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Donations.Common;
using Spika.Domain.Enums;

namespace Spika.Application.Features.Donations.Commands.CancelDonation;

// Bağışçı henüz kargoya vermediği bağışını iptal eder; rezerve edilen miktar ihtiyaçlara geri döner
public record CancelDonationCommand(Guid DonorId, Guid DonationId) : IRequest;

public class CancelDonationCommandHandler : IRequestHandler<CancelDonationCommand>
{
    private readonly IApplicationDbContext _context;

    public CancelDonationCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(CancelDonationCommand request, CancellationToken cancellationToken)
    {
        var donation = await _context.Donations
            .Include(d => d.DonationItems).ThenInclude(i => i.Need)
            .FirstOrDefaultAsync(d => d.Id == request.DonationId && d.DonorId == request.DonorId, cancellationToken)
            ?? throw new NotFoundException("Bağış bulunamadı.");

        if (!DonationRules.CanCancel(donation))
        {
            throw new ConflictException("Yalnızca henüz kargoya verilmemiş bağış iptal edilebilir.");
        }

        donation.ReleaseReservations();
        donation.ChangeStatus(DonationStatus.Cancelled, request.DonorId, "Bağışçı iptal etti.", DateTime.UtcNow);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
