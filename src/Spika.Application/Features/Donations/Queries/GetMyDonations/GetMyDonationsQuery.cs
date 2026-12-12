using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;

namespace Spika.Application.Features.Donations.Queries.GetMyDonations;

public record GetMyDonationsQuery(Guid DonorId) : IRequest<List<MyDonationDto>>;

public record MyDonationDto(
    Guid Id,
    string PackageCode,
    string SchoolName,
    string SchoolProvince,
    string Status,
    string DeliveryMethod,
    bool IsAnonymous,
    DateTime CreatedAt,
    List<MyDonationItemDto> Items
);

public record MyDonationItemDto(string ItemName, int Quantity, string Condition);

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
            .Include(d => d.School)
            .Include(d => d.DonationItems)
            .Where(d => d.DonorId == request.DonorId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);

        return donations.Select(d => new MyDonationDto(
            d.Id,
            d.PackageCode,
            d.School.Name,
            d.School.Province,
            d.Status.ToString(),
            d.DeliveryMethod.ToString(),
            d.IsAnonymous,
            d.CreatedAt,
            d.DonationItems.Select(i => new MyDonationItemDto(i.ItemName, i.Quantity, i.Condition.ToString())).ToList()
        )).ToList();
    }
}
