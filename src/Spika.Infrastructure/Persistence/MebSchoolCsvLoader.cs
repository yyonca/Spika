using System.Globalization;
using System.Text;
using Spika.Domain.Entities;
using Spika.Domain.Enums;

namespace Spika.Infrastructure.Persistence;

// MEB okul listesini CSV'den okur. Sütun adları tools/okul-veri/okul_topla.py'nin ürettiği okullar.csv ile aynıdır;
// bilinmeyen sütunlar yok sayılır, fiziki durum sütunları isteğe bağlıdır.
// Kurum kodu, ad, tür, il ya da ilçesi eksik satırlar atlanır. Konumu olmayan okula ilçesindeki
// okulların ortalama konumu verilir (yaklaşık konum); ilçede hiç konum yoksa satır atlanır.
public static class MebSchoolCsvLoader
{
    public const string ResourceName = "Spika.SeedData.meb-okullar.csv";

    public static List<MebSchool> LoadEmbedded()
    {
        using var stream = typeof(MebSchoolCsvLoader).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Gömülü kaynak bulunamadı: {ResourceName}");
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return Parse(reader.ReadToEnd());
    }

    public static List<MebSchool> Parse(string csv)
    {
        var rows = ReadRows(csv);
        if (rows.Count == 0) return [];

        var header = rows[0].Select(h => h.Trim().TrimStart('\uFEFF')).ToList();
        int Col(string name) => header.IndexOf(name);

        string[] required = ["kurum_kodu", "okul_adi", "tur", "il", "ilce"];
        var missing = required.Where(c => Col(c) < 0).ToList();
        if (missing.Count > 0)
        {
            throw new InvalidOperationException($"MEB okul CSV'sinde zorunlu sütunlar eksik: {string.Join(", ", missing)}.");
        }

        var result = new Dictionary<string, MebSchool>();
        foreach (var row in rows.Skip(1))
        {
            string? Cell(string column, int maxLength = 500)
            {
                var i = Col(column);
                if (i < 0 || i >= row.Count || string.IsNullOrWhiteSpace(row[i])) return null;
                var value = row[i].Trim();
                return value.Length > maxLength ? value[..maxLength] : value;
            }

            int? Int(string column) => int.TryParse(Cell(column), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) && n >= 0 ? n : null;
            double? Double(string column) => double.TryParse(Cell(column), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : null;

            var institutionCode = Cell("kurum_kodu", 20);
            var name = Cell("okul_adi", 200);
            var schoolType = ParseType(Cell("tur"));
            var province = Cell("il", 50);
            var district = Cell("ilce", 50);
            if (institutionCode is null || name is null || schoolType is null || province is null || district is null)
            {
                continue;
            }

            var lat = Double("lat");
            var lon = Double("lon");
            var hasLocation = lat is >= -90 and <= 90 && lon is >= -180 and <= 180 && !(lat == 0 && lon == 0);

            result[institutionCode] = new MebSchool
            {
                Id = Guid.NewGuid(),
                InstitutionCode = institutionCode,
                Name = name,
                Type = schoolType.Value,
                Province = province,
                District = district,
                Address = Cell("adres"),
                Latitude = hasLocation ? lat!.Value : double.NaN,
                Longitude = hasLocation ? lon!.Value : double.NaN,
                StudentCount = Int("ogrenci") is > 0 and var students ? students : null,
                SegeRank = Int("sege_sira"),
                SegeScore = Double("sege_skor"),
                TeacherCount = Int("ogretmen"),
                ClassroomCount = Int("derslik"),
                LibraryCount = Int("kutuphane"),
                BookCount = Int("kitap_sayisi"),
                ComputerLabCount = Int("bt_sinifi"),
                ScienceLabCount = Int("fen_lab"),
                Internet = Cell("internet", 100),
                Heating = Cell("isinma", 200),
                DistanceToDistrictKm = Int("ilce_merkezi_km"),
                DistanceToProvinceKm = Int("il_merkezi_km"),
                SourceUrl = Cell("kaynak_url", 300),
                FetchedOn = DateOnly.TryParse(Cell("cekilme_tarihi"), CultureInfo.InvariantCulture, out var fetched) ? fetched : null,
                CreatedAt = DateTime.UtcNow
            };
        }

        return FillMissingLocations(result.Values.ToList());
    }

    // Konumsuz okullar ilçe ortalamasını alır; ilçede hiç konum yoksa listeye alınmaz (haritada gösterilemez)
    private static List<MebSchool> FillMissingLocations(List<MebSchool> schools)
    {
        var centers = schools
            .Where(s => !double.IsNaN(s.Latitude))
            .GroupBy(s => (s.Province, s.District))
            .ToDictionary(g => g.Key, g => (Lat: g.Average(s => s.Latitude), Lon: g.Average(s => s.Longitude)));

        var located = new List<MebSchool>(schools.Count);
        foreach (var school in schools)
        {
            if (!double.IsNaN(school.Latitude))
            {
                located.Add(school);
            }
            else if (centers.TryGetValue((school.Province, school.District), out var center))
            {
                school.Latitude = Math.Round(center.Lat, 6);
                school.Longitude = Math.Round(center.Lon, 6);
                school.IsLocationApproximate = true;
                located.Add(school);
            }
        }

        return located;
    }

    // Türkçe büyük harfler kültürden bağımsız ToLowerInvariant'ta yanlış çevrilir ("İ" → "i̇"); önce elle normalize edilir
    private static string? TurkishLower(string? value) => value?.Replace('İ', 'i').Replace('I', 'ı').ToLowerInvariant();

    private static SchoolType? ParseType(string? value) => TurkishLower(value) switch
    {
        "anaokulu" or "kindergarten" => SchoolType.Kindergarten,
        "ilkokul" or "primary" => SchoolType.Primary,
        "ortaokul" or "secondary" => SchoolType.Secondary,
        "lise" or "high" => SchoolType.High,
        _ => null
    };

    // RFC 4180: tırnaklı alanlarda virgül, satır sonu ve "" kaçışı desteklenir
    private static List<List<string>> ReadRows(string csv)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < csv.Length; i++)
        {
            var c = csv[i];
            if (inQuotes)
            {
                if (c == '"' && i + 1 < csv.Length && csv[i + 1] == '"') { field.Append('"'); i++; }
                else if (c == '"') inQuotes = false;
                else field.Append(c);
            }
            else if (c == '"') inQuotes = true;
            else if (c == ',') { row.Add(field.ToString()); field.Clear(); }
            else if (c == '\n' || c == '\r')
            {
                if (c == '\r' && i + 1 < csv.Length && csv[i + 1] == '\n') i++;
                row.Add(field.ToString()); field.Clear();
                if (row.Any(f => f.Length > 0)) rows.Add(row);
                row = new List<string>();
            }
            else field.Append(c);
        }

        row.Add(field.ToString());
        if (row.Any(f => f.Length > 0)) rows.Add(row);
        return rows;
    }
}
