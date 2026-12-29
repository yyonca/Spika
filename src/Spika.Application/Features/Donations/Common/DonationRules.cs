using Spika.Domain.Entities;
using Spika.Domain.Enums;
using Spika.Application.DTOs;

namespace Spika.Application.Features.Donations.Common;

public static class DonationRules
{
    // Bu süreden uzun bekleyen (teslim edilmemiş) bağış admin ekranında gecikmiş sayılır
    public const int OverdueDays = 14;

    // Bu süre içinde kargoya verilmeyen bağış arka plan görevi tarafından otomatik iptal edilir
    public const int AutoCancelDays = 30;

    public static bool IsOverdue(Donation d, DateTime nowUtc) => !d.IsFinal && (nowUtc - d.CreatedAt).TotalDays > OverdueDays;

    public static bool CanEditTracking(Donation d) => d.Status is DonationStatus.AwaitingShipment or DonationStatus.Shipped;

    public static bool CanCancel(Donation d) => d.Status == DonationStatus.AwaitingShipment;

    // Okul, bağışçı takip numarasını girmeyi unutsa bile paket koduyla teslim alabilir ya da reddedebilir
    public static bool CanRespond(Donation d) => d.Status is DonationStatus.AwaitingShipment or DonationStatus.Shipped;

    // Paket kodu büyük/küçük harf ve baştaki/sondaki boşluklardan bağımsız karşılaştırılır
    public static bool CodeMatches(Donation d, string enteredCode) =>
        string.Equals(d.PackageCode, enteredCode.Trim(), StringComparison.OrdinalIgnoreCase);

    // Karışabilecek karakterler (0/O, 1/I) yok; 6 karakter ≈ 1 milyar olasılık
    private const string CodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string NewPackageCode(DateTime nowUtc)
    {
        var chars = new char[6];
        for (var i = 0; i < chars.Length; i++)
        {
            chars[i] = CodeAlphabet[System.Security.Cryptography.RandomNumberGenerator.GetInt32(CodeAlphabet.Length)];
        }
        return $"K-{nowUtc.Year}-{new string(chars)}";
    }

    // Admin dışındaki görünümlerde kişilerin adı yerine rolü gösterilir (anonim bağışçı okula ifşa olmasın)
    public static List<DonationHistoryDto> HistoryByRole(Donation d) =>
        d.StatusHistories
            .OrderBy(h => h.ChangedAt)
            .Select(h => new DonationHistoryDto(
                h.OldStatus.ToString(),
                h.NewStatus.ToString(),
                h.ChangedById == null ? "Sistem"
                    : h.ChangedById == d.DonorId ? "Bağışçı"
                    : h.ChangedById == d.School.ManagerId ? "Okul"
                    : "Yönetici",
                h.Reason,
                h.ChangedAt))
            .ToList();

    public static List<DonationItemSummaryDto> Items(Donation d) =>
        d.DonationItems.Select(i => new DonationItemSummaryDto(i.ItemName, i.Quantity, i.Condition.ToString())).ToList();

    public static string CargoLabel(CargoCompany company) => company switch
    {
        CargoCompany.ArasKargo => "Aras Kargo",
        CargoCompany.YurticiKargo => "Yurtiçi Kargo",
        CargoCompany.MngKargo => "MNG Kargo",
        CargoCompany.PttKargo => "PTT Kargo",
        CargoCompany.SuratKargo => "Sürat Kargo",
        _ => "Diğer"
    };
}
