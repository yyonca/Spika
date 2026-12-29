using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Donations.Common;
using Spika.Domain.Enums;

namespace Spika.Application.Features.Donations.Commands.SetTracking;

// Bağışçı paketi kargoya verdikten sonra firmayı ve takip numarasını girer; okul teslim alana kadar düzeltebilir
public record SetTrackingCommand(Guid DonorId, Guid DonationId, CargoCompany CargoCompany, string TrackingNumber) : IRequest;

public class SetTrackingCommandHandler : IRequestHandler<SetTrackingCommand>
{
    private readonly IApplicationDbContext _context;

    public SetTrackingCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(SetTrackingCommand request, CancellationToken cancellationToken)
    {
        var donation = await _context.Donations
            .FirstOrDefaultAsync(d => d.Id == request.DonationId && d.DonorId == request.DonorId, cancellationToken)
            ?? throw new NotFoundException("Bağış bulunamadı.");

        if (!DonationRules.CanEditTracking(donation))
        {
            throw new ConflictException("Teslim alınmış, reddedilmiş ya da iptal edilmiş bağışın kargo bilgisi değiştirilemez.");
        }

        var number = request.TrackingNumber.Trim().ToUpperInvariant();
        if (donation.CargoCompany == request.CargoCompany && donation.TrackingNumber == number)
        {
            return;
        }

        var now = DateTime.UtcNow;
        var label = $"{DonationRules.CargoLabel(request.CargoCompany)} · {number}";

        if (donation.Status == DonationStatus.AwaitingShipment)
        {
            donation.ShippedAt = now;
            donation.ChangeStatus(DonationStatus.Shipped, request.DonorId, $"Kargoya verildi ({label}).", now);
        }
        else
        {
            // Durum değişmez ama numaranın değiştiği geçmişte görünsün; admin önceki kontrolü sıfırlanmış görür
            donation.ChangeStatus(DonationStatus.Shipped, request.DonorId, $"Kargo bilgisi düzeltildi ({label}).", now);
        }

        donation.CargoCompany = request.CargoCompany;
        donation.TrackingNumber = number;
        donation.TrackingCheck = TrackingCheckStatus.NotChecked;
        donation.TrackingCheckedAt = null;
        donation.TrackingCheckedById = null;

        await _context.SaveChangesAsync(cancellationToken);
    }
}
