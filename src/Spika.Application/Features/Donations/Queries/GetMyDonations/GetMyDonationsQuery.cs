using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;
using Spika.Application.Features.Donations.Common;
using Spika.Domain.Enums;

namespace Spika.Application.Features.Donations.Queries.GetMyDonations;

public record GetMyDonationsQuery(Guid DonorId) : IRequest<List<MyDonationDto>>;

public class GetMyDonationsQueryHandler : IRequestHandler<GetMyDonationsQuery, List<MyDonationDto>>
{
    private readonly IApplicationDbContext _context;

    public GetMyDonationsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MyDonationDto>> Handle(GetMyDonationsQuery request, CancellationToken cancellationToken)
    {
        var donations = await _context.Donations
            .AsNoTracking()
            .Include(d => d.School)
            .Include(d => d.DonationItems)
            .Include(d => d.StatusHistories)
            .Where(d => d.DonorId == request.DonorId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);

        return donations.Select(d => new MyDonationDto(
            d.Id,
            d.PackageCode,
            d.School.Name,
            d.School.Province,
            d.School.Address,
            d.Status.ToString(),
            d.IsAnonymous,
            d.CreatedAt,
            d.CargoCompany?.ToString(),
            d.TrackingNumber,
            d.ShippedAt,
            d.DeliveredAt,
            d.TrackingCheck.ToString(),
            DonationRules.CanEditTracking(d),
            DonationRules.CanCancel(d),
            d.Status == DonationStatus.AwaitingShipment ? d.CreatedAt.AddDays(DonationRules.AutoCancelDays) : null,
            DonationRules.Items(d),
            DonationRules.HistoryByRole(d)
        )).ToList();
    }
}
