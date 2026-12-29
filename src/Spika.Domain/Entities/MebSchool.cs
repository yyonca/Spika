using Spika.Domain.Common;
using Spika.Domain.Enums;

namespace Spika.Domain.Entities;

// MEB okul listesinden gelen referans kayıt (tools/okul-veri/okul_topla.py çıktısı).
// Okul yetkilisi kurumkodu@meb.k12.tr adresiyle kayıt olduğunda okul bu listede aranır;
// liste yalnızca ihtiyaç sahibi (SEGE-2022 6. kademe) ilçelerdeki okulları içerir.
// Fiziki durum alanları okulun kendi MEB sitesindeki beyanıdır; boş alan "bilgi yok" demektir.
public class MebSchool : BaseEntity
{
    public string InstitutionCode { get; set; } = default!;
    public string Name { get; set; } = default!;
    public SchoolType Type { get; set; }
    public string Province { get; set; } = default!;
    public string District { get; set; } = default!;
    public string? Address { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    // Okulun kendi konumu yoksa ilçedeki diğer okulların ortalaması kullanılır
    public bool IsLocationApproximate { get; set; }
    public int? StudentCount { get; set; }

    // SEGE-2022 ilçe sırası (973 = en az gelişmiş) ve skoru
    public int? SegeRank { get; set; }
    public double? SegeScore { get; set; }

    public int? TeacherCount { get; set; }
    public int? ClassroomCount { get; set; }
    public int? LibraryCount { get; set; }
    public int? BookCount { get; set; }
    public int? ComputerLabCount { get; set; }
    public int? ScienceLabCount { get; set; }
    public string? Internet { get; set; }
    public string? Heating { get; set; }
    public int? DistanceToDistrictKm { get; set; }
    public int? DistanceToProvinceKm { get; set; }
    public string? SourceUrl { get; set; }
    public DateOnly? FetchedOn { get; set; }

    // Kaynak sayfada internet "Yok" yazıyorsa ya da hiç bilgi yoksa bağlantı yok sayılır
    public bool HasInternet => !string.IsNullOrWhiteSpace(Internet)
        && !Internet.Trim().Equals("yok", StringComparison.OrdinalIgnoreCase)
        && Internet.Trim() != "-";

    public bool IsDigitallyReady => HasInternet && ComputerLabCount > 0;
}
