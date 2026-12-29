using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Schools.Common;
using Spika.Application.Features.Schools.Queries.GetSchoolById;

namespace Spika.Application.Features.Schools.Queries.GetMySchool;

public record GetMySchoolQuery(Guid ManagerId) : IRequest<SchoolDetailDto?>;

public class GetMySchoolQueryHandler : IRequestHandler<GetMySchoolQuery, SchoolDetailDto?>
{
    private readonly IApplicationDbContext _context;

    public GetMySchoolQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SchoolDetailDto?> Handle(GetMySchoolQuery request, CancellationToken cancellationToken)
    {
        var school = await _context.Schools
            .Include(s => s.Needs)
            .Where(s => s.ManagerId == request.ManagerId)
            .OrderBy(s => s.CreatedAt) // Birden fazla okulu olan yetkili için her zaman ilk kaydedilen okul
            .FirstOrDefaultAsync(cancellationToken);

        if (school == null)
        {
            return null;
        }

        return new SchoolDetailDto(
            school.Id,
            school.Name,
            school.Type.ToString(),
            school.StudentCount,
            school.Province,
            school.District,
            school.Address,
            school.Latitude,
            school.Longitude,
            school.IsVerified,
            school.IsDigitallyReady,
            school.Needs.Select(n => new NeedDto(
                n.Id,
                n.Category.ToString(),
                n.ItemName,
                n.Quantity,
                n.FulfilledQuantity,
                n.ReservedQuantity,
                n.AgeGroup,
                n.Status.ToString(),
                n.OnlyNewOrLightlyUsed,
                n.NoSmallParts,
                n.CleanAndComplete
            )).ToList(),
            await MebProfiles.FindAsync(_context, school.MebCode, cancellationToken)
        );
    }
}
