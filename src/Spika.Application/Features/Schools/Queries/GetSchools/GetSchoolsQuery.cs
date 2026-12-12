using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common;
using Spika.Application.Common.Interfaces;
using Spika.Domain.Enums;
using Spika.Domain.Services;

namespace Spika.Application.Features.Schools.Queries.GetSchools;

public record GetSchoolsQuery(
    string? Province,
    SchoolType? Type,
    string? Search,
    bool IncludeUnverified = false,
    bool OnlyWithOpenNeeds = false
) : IRequest<List<SchoolDto>>;

public record SchoolDto(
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
    int OpenNeedsCount,
    int NeedScore,
    IReadOnlyList<NeedScoreFactor> ScoreFactors
);

public class GetSchoolsQueryHandler : IRequestHandler<GetSchoolsQuery, List<SchoolDto>>
{
    private readonly IApplicationDbContext _context;

    public GetSchoolsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<SchoolDto>> Handle(GetSchoolsQuery request, CancellationToken cancellationToken)
    {
        // Reddedilen okullar hiçbir listede görünmez
        var query = _context.Schools
            .Include(s => s.Needs)
            .Include(s => s.Donations)
            .Where(s => !s.IsRejected)
            .AsQueryable();

        // Varsayılan olarak yalnızca doğrulanmış okullar görünür; admin tümünü görebilir
        if (!request.IncludeUnverified)
        {
            query = query.Where(s => s.IsVerified);
        }

        if (request.OnlyWithOpenNeeds)
        {
            // Açık ihtiyaç: teslim edilmemiş ve başka bağışlarla ayrılmamış miktar kalan ihtiyaç
            // (bağış kuralı ve puan hesabıyla aynı tanım; tamamı ayrılmış ihtiyaç bağışçıya çıkmaz)
            query = query.Where(s => s.Needs.Any(n => n.FulfilledQuantity + n.ReservedQuantity < n.Quantity));
        }

        if (request.Type.HasValue)
        {
            query = query.Where(s => s.Type == request.Type.Value);
        }

        var schools = await query.ToListAsync(cancellationToken);
        var now = DateTime.UtcNow;

        // İl ve isim araması Türkçe karakterlere duyarsız yapılır ("AĞRI" = "ağrı" = "agri")
        if (!string.IsNullOrWhiteSpace(request.Province))
        {
            schools = schools.Where(s => TurkishText.Contains(s.Province, request.Province)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            schools = schools.Where(s => TurkishText.Contains(s.Name, request.Search)).ToList();
        }

        // Okullar ihtiyaç puanına göre sıralanır: destek görünene değil, ihtiyacı olana
        return schools
            .Select(s => (School: s, Score: NeedScoreCalculator.CalculateFor(s, now)))
            .OrderByDescending(x => x.Score.Score)
            .ThenBy(x => x.School.Name)
            .Select(x => new SchoolDto(
                x.School.Id,
                x.School.Name,
                x.School.Type.ToString(),
                x.School.StudentCount,
                x.School.Province,
                x.School.District,
                x.School.Latitude,
                x.School.Longitude,
                x.School.IsVerified,
                x.School.IsDigitallyReady,
                x.School.Needs.Count(n => n.FulfilledQuantity + n.ReservedQuantity < n.Quantity),
                x.Score.Score,
                x.Score.Factors
            )).ToList();
    }
}