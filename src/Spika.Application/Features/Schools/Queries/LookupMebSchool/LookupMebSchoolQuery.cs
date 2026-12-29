using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;
using Spika.Application.Features.Schools.Common;

namespace Spika.Application.Features.Schools.Queries.LookupMebSchool;

// Kayıt formu: yazılan MEB adresinin hangi okula ait olduğunu gösterir. Veriler zaten MEB'in herkese açık
// okul listesinden geldiği için giriş gerektirmez; yalnızca kayıt formunun ihtiyaç duyduğu alanlar döner.
public record LookupMebSchoolQuery(string Email) : IRequest<MebSchoolLookupDto>;

public class LookupMebSchoolQueryHandler : IRequestHandler<LookupMebSchoolQuery, MebSchoolLookupDto>
{
    private readonly IApplicationDbContext _context;

    public LookupMebSchoolQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MebSchoolLookupDto> Handle(LookupMebSchoolQuery request, CancellationToken cancellationToken)
    {
        var code = MebSchoolRegistry.InstitutionCodeFrom(request.Email)
            ?? throw new UnprocessableException($"Adres kurumkodu@{MebSchoolRegistry.MebEmailDomain} biçiminde olmalı.");

        var school = await _context.MebSchools.AsNoTracking().FirstOrDefaultAsync(m => m.InstitutionCode == code, cancellationToken)
            ?? throw new NotFoundException(
                $"{code} kurum kodlu okul, Spika'nın desteklediği okullar arasında bulunamadı. " +
                "Spika şu an yalnızca sosyo-ekonomik gelişmişliği en düşük ilçelerdeki (SEGE-2022 6. kademe) okullara hizmet veriyor.");

        var registered = await _context.Schools.AnyAsync(s => s.MebCode == code, cancellationToken);

        return new MebSchoolLookupDto(school.InstitutionCode, school.Name, school.Type.ToString(), school.Province,
            school.District, school.Address, school.StudentCount, registered);
    }
}
