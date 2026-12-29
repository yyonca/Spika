using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;

namespace Spika.Application.Features.Admin.Queries.GetMebSchools;

// Sort: sege (varsayılan; en az gelişmiş ilçe önce), students (kalabalık önce), name
// Registered: null tümü, true yalnızca Spika'ya kayıtlı, false kayıtsız
public record GetMebSchoolsQuery(
    string? Province,
    string? District,
    string? Search,
    bool? Registered,
    bool NoInternet,
    bool NoComputerLab,
    string? Sort,
    int Page = 1,
    int PageSize = 25
) : IRequest<MebSchoolPageDto>;

public class GetMebSchoolsQueryHandler : IRequestHandler<GetMebSchoolsQuery, MebSchoolPageDto>
{
    public const int MaxPageSize = 100;

    private readonly IApplicationDbContext _context;

    public GetMebSchoolsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MebSchoolPageDto> Handle(GetMebSchoolsQuery request, CancellationToken cancellationToken)
    {
        var districts = await _context.MebSchools
            .GroupBy(m => new { m.Province, m.District })
            .Select(g => new MebDistrictOptionDto(g.Key.Province, g.Key.District, g.Max(m => m.SegeRank), g.Count()))
            .ToListAsync(cancellationToken);
        districts = districts.OrderByDescending(d => d.SegeRank).ThenBy(d => d.Province).ThenBy(d => d.District).ToList();

        var query = _context.MebSchools.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.Province)) query = query.Where(m => m.Province == request.Province);
        if (!string.IsNullOrWhiteSpace(request.District)) query = query.Where(m => m.District == request.District);
        if (request.NoComputerLab) query = query.Where(m => m.ComputerLabCount == null || m.ComputerLabCount == 0);

        // Liste birkaç bin satırdır; Türkçe arama ve internet yorumu bellekte yapılır
        var rows = await query.ToListAsync(cancellationToken);

        var registeredIds = await _context.Schools
            .Where(s => s.MebCode != null)
            .Select(s => new { s.MebCode, s.Id })
            .ToDictionaryAsync(s => s.MebCode!, s => s.Id, cancellationToken);

        IEnumerable<Domain.Entities.MebSchool> filtered = rows;
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            filtered = filtered.Where(m => TurkishText.Contains(m.Name, request.Search) || m.InstitutionCode.Contains(request.Search.Trim()));
        }
        if (request.NoInternet) filtered = filtered.Where(m => !m.HasInternet);
        if (request.Registered.HasValue) filtered = filtered.Where(m => registeredIds.ContainsKey(m.InstitutionCode) == request.Registered.Value);

        var list = (request.Sort switch
        {
            "students" => filtered.OrderByDescending(m => m.StudentCount ?? 0).ThenBy(m => m.Name),
            "name" => filtered.OrderBy(m => m.Name, StringComparer.Create(new System.Globalization.CultureInfo("tr-TR"), true)),
            _ => filtered.OrderByDescending(m => m.SegeRank ?? 0).ThenBy(m => m.District).ThenBy(m => m.Name)
        }).ToList();

        var summary = new MebSchoolSummaryDto(
            list.Count,
            list.Count(m => registeredIds.ContainsKey(m.InstitutionCode)),
            list.Sum(m => m.StudentCount ?? 0),
            list.Count(m => !m.HasInternet),
            list.Count(m => !(m.ComputerLabCount > 0)),
            list.Count(m => !(m.LibraryCount > 0)));

        var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);
        var page = Math.Max(1, request.Page);

        var items = list
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new MebSchoolListItemDto(
                m.InstitutionCode, m.Name, m.Type.ToString(), m.Province, m.District, m.SegeRank,
                m.StudentCount, m.TeacherCount, m.ClassroomCount, m.HasInternet, m.Internet,
                m.ComputerLabCount, m.LibraryCount, m.BookCount, m.DistanceToDistrictKm, m.IsLocationApproximate,
                registeredIds.TryGetValue(m.InstitutionCode, out var id) ? id : null,
                m.SourceUrl))
            .ToList();

        return new MebSchoolPageDto(items, list.Count, page, pageSize, summary, districts);
    }
}
