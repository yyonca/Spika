using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;
using Spika.Application.Features.Donations.Common;
using Spika.Application.Features.Mentoring.Common;

namespace Spika.Application.Features.Donations.Queries.GetIncomingDonations;

// Okula gelen bağışlar; işlem bekleyenler önce. Paket kodu bilerek dönülmez.
public record GetIncomingDonationsQuery(Guid ManagerId) : IRequest<List<IncomingDonationDto>>;

public class GetIncomingDonationsQueryHandler : IRequestHandler<GetIncomingDonationsQuery, List<IncomingDonationDto>>
{
    private readonly IApplicationDbContext _context;

    public GetIncomingDonationsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<IncomingDonationDto>> Handle(GetIncomingDonationsQuery request, CancellationToken cancellationToken)
    {
        var school = await _context.GetManagedSchoolAsync(request.ManagerId, cancellationToken);

        var donations = await _context.Donations
            .AsNoTracking()
            .Include(d => d.Donor)
            .Include(d => d.School)
            .Include(d => d.DonationItems)
            .Include(d => d.StatusHistories)
            .Where(d => d.SchoolId == school.Id)
            .ToListAsync(cancellationToken);

        return donations
            .OrderByDescending(DonationRules.CanRespond)
            .ThenByDescending(d => d.CreatedAt)
            .Select(d => new IncomingDonationDto(
                d.Id,
                d.IsAnonymous ? "Anonim bağışçı" : d.Donor.FullName,
                d.Status.ToString(),
                d.CreatedAt,
                d.CargoCompany?.ToString(),
                d.TrackingNumber,
                d.ShippedAt,
                d.DeliveredAt,
                DonationRules.CanRespond(d),
                DonationRules.Items(d),
                DonationRules.HistoryByRole(d)))
            .ToList();
    }
}
