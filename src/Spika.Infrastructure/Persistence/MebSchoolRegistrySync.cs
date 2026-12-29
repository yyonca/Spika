using Microsoft.EntityFrameworkCore;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence;

public record MebSyncResult(int Added, int Updated, int Removed, int Total)
{
    public bool Changed => Added + Updated + Removed > 0;
}

// Her açılışta gömülü MEB CSV'sini veritabanıyla eşitler: yeni okulları ekler, değişenleri günceller,
// listeden çıkanları siler. Böylece okul verisi yenilendiğinde veritabanını sıfırlamak gerekmez.
// Kayıtlı okullar (School.MebCode) bu tabloya bağlı değildir; listeden çıkan okulun kaydı silinmez.
public static class MebSchoolRegistrySync
{
    public static async Task<MebSyncResult> SyncAsync(AppDbContext context, IReadOnlyList<MebSchool> incoming, CancellationToken cancellationToken = default)
    {
        // Boş ya da bozuk CSV mevcut listeyi silmesin
        if (incoming.Count == 0)
        {
            return new MebSyncResult(0, 0, 0, await context.MebSchools.CountAsync(cancellationToken));
        }

        var existing = await context.MebSchools.ToDictionaryAsync(m => m.InstitutionCode, cancellationToken);
        var incomingCodes = new HashSet<string>(incoming.Select(m => m.InstitutionCode));
        int added = 0, updated = 0;

        foreach (var row in incoming)
        {
            if (!existing.TryGetValue(row.InstitutionCode, out var current))
            {
                context.MebSchools.Add(row);
                added++;
            }
            else if (CopyChanges(row, current))
            {
                updated++;
            }
        }

        var removed = existing.Values.Where(m => !incomingCodes.Contains(m.InstitutionCode)).ToList();
        context.MebSchools.RemoveRange(removed);

        await context.SaveChangesAsync(cancellationToken);
        return new MebSyncResult(added, updated, removed.Count, incoming.Count);
    }

    // Değişen alan varsa kopyalar ve true döner (değişmeyen kayıt için UPDATE gönderilmez)
    private static bool CopyChanges(MebSchool source, MebSchool target)
    {
        var changed = false;
        void Set<T>(T current, T next, Action<T> assign)
        {
            if (EqualityComparer<T>.Default.Equals(current, next)) return;
            assign(next);
            changed = true;
        }

        Set(target.Name, source.Name, v => target.Name = v);
        Set(target.Type, source.Type, v => target.Type = v);
        Set(target.Province, source.Province, v => target.Province = v);
        Set(target.District, source.District, v => target.District = v);
        Set(target.Address, source.Address, v => target.Address = v);
        Set(target.Latitude, source.Latitude, v => target.Latitude = v);
        Set(target.Longitude, source.Longitude, v => target.Longitude = v);
        Set(target.IsLocationApproximate, source.IsLocationApproximate, v => target.IsLocationApproximate = v);
        Set(target.StudentCount, source.StudentCount, v => target.StudentCount = v);
        Set(target.SegeRank, source.SegeRank, v => target.SegeRank = v);
        Set(target.SegeScore, source.SegeScore, v => target.SegeScore = v);
        Set(target.TeacherCount, source.TeacherCount, v => target.TeacherCount = v);
        Set(target.ClassroomCount, source.ClassroomCount, v => target.ClassroomCount = v);
        Set(target.LibraryCount, source.LibraryCount, v => target.LibraryCount = v);
        Set(target.BookCount, source.BookCount, v => target.BookCount = v);
        Set(target.ComputerLabCount, source.ComputerLabCount, v => target.ComputerLabCount = v);
        Set(target.ScienceLabCount, source.ScienceLabCount, v => target.ScienceLabCount = v);
        Set(target.Internet, source.Internet, v => target.Internet = v);
        Set(target.Heating, source.Heating, v => target.Heating = v);
        Set(target.DistanceToDistrictKm, source.DistanceToDistrictKm, v => target.DistanceToDistrictKm = v);
        Set(target.DistanceToProvinceKm, source.DistanceToProvinceKm, v => target.DistanceToProvinceKm = v);
        Set(target.SourceUrl, source.SourceUrl, v => target.SourceUrl = v);
        Set(target.FetchedOn, source.FetchedOn, v => target.FetchedOn = v);
        return changed;
    }
}
