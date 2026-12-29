using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;
using Spika.Application.Features.Donations.Common;

namespace Spika.Application.Features.Donations.Queries.GetShipments;

// Admin kargo izleme: tüm bağışlar; gecikmişler en üstte, ardından en uzun bekleyenler
public record GetShipmentsQuery : IRequest<List<ShipmentDto>>;

public class GetShipmentsQueryHandler : IRequestHandler<GetShipmentsQuery, List<ShipmentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetShipmentsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ShipmentDto>> Handle(GetShipmentsQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var donations = await _context.Donations
            .AsNoTracking()
            .Include(d => d.Donor)
            .Include(d => d.School)
            .Include(d => d.DonationItems)
            .Include(d => d.StatusHistories).ThenInclude(h => h.ChangedBy)
            .ToListAsync(cancellationToken);

        return donations
            .OrderByDescending(d => DonationRules.IsOverdue(d, now))
            .ThenBy(d => d.IsFinal)
            .ThenBy(d => d.IsFinal ? DateTime.MaxValue.Ticks - d.CreatedAt.Ticks : d.CreatedAt.Ticks)
            .Select(d => new ShipmentDto(
                d.Id,
                d.PackageCode,
                d.Donor.FullName,
                d.IsAnonymous,
                d.School.Name,
                d.School.Province,
                d.Status.ToString(),
                d.CreatedAt,
                (int)Math.Floor(((d.DeliveredAt ?? now) - d.CreatedAt).TotalDays),
                DonationRules.IsOverdue(d, now),
                d.CargoCompany?.ToString(),
                d.TrackingNumber,
                d.ShippedAt,
                d.DeliveredAt,
                d.TrackingCheck.ToString(),
                d.TrackingCheckedAt,
                d.DonationItems.Sum(i => i.Quantity),
                d.StatusHistories
                    .OrderBy(h => h.ChangedAt)
                    .Select(h => new DonationHistoryDto(
                        h.OldStatus.ToString(),
                        h.NewStatus.ToString(),
                        h.ChangedBy?.FullName ?? "Sistem",
                        h.Reason,
                        h.ChangedAt))
                    .ToList()))
            .ToList();
    }
}
