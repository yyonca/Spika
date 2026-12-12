using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;

namespace Spika.Application.Features.Schools.Queries.GetSchoolById;

public record GetSchoolByIdQuery(Guid Id, Guid? RequestingUserId = null, bool IsAdmin = false) : IRequest<SchoolDetailDto>;

public record SchoolDetailDto(
    Guid Id,
    string Name,
    string Type,
    int StudentCount,
    string Province,
    string District,
    double Latitude,
    double Longitude,
    bool IsVerified,
    bool IsDigitallyReady,
    List<NeedDto> Needs
);

public record NeedDto(
    Guid Id,
    string Category,
    string ItemName,
    int Quantity,
    int FulfilledQuantity,
    int ReservedQuantity,
    string AgeGroup,
    string Status,
    bool OnlyNewOrLightlyUsed,
    bool NoSmallParts,
    bool CleanAndComplete
);

public class GetSchoolByIdQueryHandler : IRequestHandler<GetSchoolByIdQuery, SchoolDetailDto>
{
    private readonly IApplicationDbContext _context;

    public GetSchoolByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SchoolDetailDto> Handle(GetSchoolByIdQuery request, CancellationToken cancellationToken)
    {
        var school = await _context.Schools
            .Include(s => s.Needs)
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        // Onaylanmamış okul yalnızca admin'e ve okulun kendi yetkilisine görünür
        var canSeeUnverified = request.IsAdmin || school?.ManagerId == request.RequestingUserId;
        if (school == null || (!school.IsVerified && !canSeeUnverified))
        {
            throw new NotFoundException("Okul bulunamadı.");
        }

        return new SchoolDetailDto(
            school.Id,
            school.Name,
            school.Type.ToString(),
            school.StudentCount,
            school.Province,
            school.District,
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
            )).ToList()
        );
    }
}