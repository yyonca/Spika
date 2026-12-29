using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;

namespace Spika.Application.Features.Schools.Common;

public static class MebProfiles
{
    // Okulun MEB listesindeki fiziki durum bilgisi; kurum kodu yoksa ya da listede bulunmuyorsa null
    public static async Task<MebProfileDto?> FindAsync(IApplicationDbContext context, string? mebCode, CancellationToken cancellationToken)
    {
        if (mebCode is null) return null;

        var meb = await context.MebSchools.AsNoTracking().FirstOrDefaultAsync(m => m.InstitutionCode == mebCode, cancellationToken);
        return meb is null ? null : new MebProfileDto(
            meb.InstitutionCode, meb.SegeRank, meb.StudentCount, meb.TeacherCount, meb.ClassroomCount,
            meb.LibraryCount, meb.BookCount, meb.ComputerLabCount, meb.ScienceLabCount, meb.Internet,
            meb.HasInternet, meb.Heating, meb.DistanceToDistrictKm, meb.DistanceToProvinceKm,
            meb.SourceUrl, meb.FetchedOn);
    }
}
