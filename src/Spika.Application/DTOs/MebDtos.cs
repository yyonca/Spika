namespace Spika.Application.DTOs;

// Okulun MEB sitesindeki fiziki durum beyanı; boş alan "bilgi yok" demektir
public record MebProfileDto(
    string InstitutionCode,
    int? SegeRank,
    int? StudentCount,
    int? TeacherCount,
    int? ClassroomCount,
    int? LibraryCount,
    int? BookCount,
    int? ComputerLabCount,
    int? ScienceLabCount,
    string? Internet,
    bool HasInternet,
    string? Heating,
    int? DistanceToDistrictKm,
    int? DistanceToProvinceKm,
    string? SourceUrl,
    DateOnly? FetchedOn
);

// Kayıt formunda e-posta yazılırken okulun adını göstermek için
public record MebSchoolLookupDto(
    string InstitutionCode,
    string Name,
    string Type,
    string Province,
    string District,
    string? Address,
    int? StudentCount,
    bool IsRegistered
);

public record MebSchoolListItemDto(
    string InstitutionCode,
    string Name,
    string Type,
    string Province,
    string District,
    int? SegeRank,
    int? StudentCount,
    int? TeacherCount,
    int? ClassroomCount,
    bool HasInternet,
    string? Internet,
    int? ComputerLabCount,
    int? LibraryCount,
    int? BookCount,
    int? DistanceToDistrictKm,
    bool IsLocationApproximate,
    Guid? RegisteredSchoolId,
    string? SourceUrl
);

// Filtreye uyan okulların özeti (sayfadaki değil, tüm sonuçların)
public record MebSchoolSummaryDto(
    int Schools,
    int Registered,
    int Students,
    int WithoutInternet,
    int WithoutComputerLab,
    int WithoutLibrary
);

public record MebDistrictOptionDto(string Province, string District, int? SegeRank, int Schools);

public record MebSchoolPageDto(
    List<MebSchoolListItemDto> Items,
    int TotalCount,
    int Page,
    int PageSize,
    MebSchoolSummaryDto Summary,
    List<MebDistrictOptionDto> Districts
);
