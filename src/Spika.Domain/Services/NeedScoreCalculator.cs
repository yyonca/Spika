using Spika.Domain.Entities;
using Spika.Domain.Enums;

namespace Spika.Domain.Services;

// Puanı oluşturan bir etken: kaç puan aldığı, en fazla kaç alabileceği ve kullanıcıya gösterilen açıklama
public record NeedScoreFactor(string Name, int Points, int MaxPoints, string Explanation);

public record NeedScoreResult(int Score, IReadOnlyList<NeedScoreFactor> Factors);

public record NeedScoreInput(
    int TotalQuantity,
    int RemainingQuantity,
    int DonationsReceived,
    bool IsDigitallyReady,
    int OldestOpenNeedAgeDays
);

// Açıklanabilir ihtiyaç puanı (0-100). Dört etkenin toplamıdır; her etken ayrı ayrı gösterilir,
// böylece bir okulun neden öne çıktığı bağışçıya ve jüriye tek tek açıklanabilir.
//   Karşılanmamış ihtiyaç oranı  50 puan
//   Az destek almış olmak        25 puan (hiç bağış almayan okul tam puan alır)
//   Dijital altyapı eksikliği    15 puan
//   Bekleme süresi               10 puan (60 gün ve üzeri tam puan)
public static class NeedScoreCalculator
{
    public const int UnmetMax = 50;
    public const int SupportMax = 25;
    public const int DigitalMax = 15;
    public const int WaitingMax = 10;
    public const int WaitingFullDays = 60;

    private static readonly DonationStatus[] NotCountedStatuses =
    [
        DonationStatus.Cancelled,
        DonationStatus.RejectedAtWarehouse,
        DonationStatus.RejectedBySchool
    ];

    public static NeedScoreResult Calculate(NeedScoreInput input)
    {
        // Açık ihtiyacı olmayan okul önceliklendirilmez
        if (input.TotalQuantity <= 0 || input.RemainingQuantity <= 0)
        {
            return new NeedScoreResult(0, [new NeedScoreFactor("Açık ihtiyaç", 0, 0, "Açık ihtiyaç yok")]);
        }

        var unmetRatio = Math.Clamp((double)input.RemainingQuantity / input.TotalQuantity, 0, 1);
        var unmetPoints = (int)Math.Round(unmetRatio * UnmetMax, MidpointRounding.AwayFromZero);

        var donations = Math.Max(input.DonationsReceived, 0);
        var supportPoints = (int)Math.Round((double)SupportMax / (1 + donations), MidpointRounding.AwayFromZero);

        var digitalPoints = input.IsDigitallyReady ? 0 : DigitalMax;

        var waitingDays = Math.Clamp(input.OldestOpenNeedAgeDays, 0, WaitingFullDays);
        var waitingPoints = (int)Math.Round((double)waitingDays / WaitingFullDays * WaitingMax, MidpointRounding.AwayFromZero);

        var factors = new List<NeedScoreFactor>
        {
            new("Karşılanmamış ihtiyaç", unmetPoints, UnmetMax,
                $"İhtiyaçların %{(int)Math.Round(unmetRatio * 100, MidpointRounding.AwayFromZero)}'i henüz karşılanmadı"),
            new("Aldığı destek", supportPoints, SupportMax,
                donations == 0 ? "Henüz hiç bağış almadı" : $"Şimdiye kadar {donations} bağış aldı"),
            new("Dijital altyapı", digitalPoints, DigitalMax,
                input.IsDigitallyReady ? "Dijital olarak hazır" : "Dijital altyapısı yok"),
            new("Bekleme süresi", waitingPoints, WaitingMax,
                input.OldestOpenNeedAgeDays <= 0 ? "İhtiyaçlar yeni girildi" : $"En eski açık ihtiyaç {input.OldestOpenNeedAgeDays} gündür bekliyor")
        };

        var score = Math.Clamp(factors.Sum(f => f.Points), 0, 100);
        return new NeedScoreResult(score, factors);
    }

    // Okulun ihtiyaçları ve bağışları yüklenmiş olmalıdır (Include(s => s.Needs), Include(s => s.Donations))
    public static NeedScoreResult CalculateFor(School school, DateTime nowUtc)
    {
        var total = 0;
        var remaining = 0;
        DateTime? oldestOpen = null;

        foreach (var need in school.Needs)
        {
            total += need.Quantity;
            var needRemaining = Math.Max(need.Quantity - need.FulfilledQuantity - need.ReservedQuantity, 0);
            remaining += needRemaining;

            if (needRemaining > 0 && (oldestOpen is null || need.CreatedAt < oldestOpen))
            {
                oldestOpen = need.CreatedAt;
            }
        }

        var donations = school.Donations.Count(d => !NotCountedStatuses.Contains(d.Status));
        var ageDays = oldestOpen is null ? 0 : (int)Math.Floor((nowUtc - oldestOpen.Value).TotalDays);

        return Calculate(new NeedScoreInput(total, remaining, donations, school.IsDigitallyReady, ageDays));
    }
}
