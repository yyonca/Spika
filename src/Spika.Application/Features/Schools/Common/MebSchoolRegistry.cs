using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Domain.Entities;

namespace Spika.Application.Features.Schools.Common;

// Okul yetkilisi MEB kurumsal e-postasıyla (kurumkodu@meb.k12.tr) kayıt olur. Kurum kodu MEB okul listesinde
// aranır; liste yalnızca ihtiyaç sahibi ilçelerdeki okulları içerdiğinden listede olan okul otomatik onaylanır.
// Not: e-postanın kayıt olan kişiye ait olduğu doğrulanmaz (doğrulama kodu gönderilmez).
public static partial class MebSchoolRegistry
{
    public const string MebEmailDomain = "meb.k12.tr";

    [GeneratedRegex(@"^(\d{5,8})@meb\.k12\.tr$", RegexOptions.IgnoreCase)]
    private static partial Regex MebEmailRegex();

    public static bool IsMebEmail(string? email) => email is not null && MebEmailRegex().IsMatch(email.Trim());

    public static string? InstitutionCodeFrom(string? email)
    {
        var match = email is null ? null : MebEmailRegex().Match(email.Trim());
        return match is { Success: true } ? match.Groups[1].Value : null;
    }

    // Kurum kodu listede yoksa ya da okul zaten kayıtlıysa kayıt reddedilir
    public static async Task<MebSchool> FindRegistrableAsync(IApplicationDbContext context, string email, CancellationToken cancellationToken)
    {
        var code = InstitutionCodeFrom(email)
            ?? throw new UnprocessableException($"Okul kaydı için okulunuzun MEB kurumsal e-posta adresi (kurumkodu@{MebEmailDomain}) gereklidir.");

        var mebSchool = await context.MebSchools.FirstOrDefaultAsync(m => m.InstitutionCode == code, cancellationToken)
            ?? throw new UnprocessableException(
                $"{code} kurum kodlu okul, Spika'nın desteklediği okullar arasında bulunamadı. " +
                "Spika şu an yalnızca sosyo-ekonomik gelişmişliği en düşük ilçelerdeki (SEGE-2022 6. kademe) okullara hizmet veriyor.");

        if (await context.Schools.AnyAsync(s => s.MebCode == code, cancellationToken))
        {
            throw new ConflictException("Bu okul Spika'ya zaten kayıtlı. Okulunuzun hesabına erişemiyorsanız bizimle iletişime geçin.");
        }

        return mebSchool;
    }

    // Okul bilgileri MEB listesinden alınır; öğrenci sayısı ve kargo adresini yetkili girer (güncel bilgiyi o bilir)
    public static School CreateSchool(MebSchool mebSchool, Guid managerId, int studentCount, string address, DateTime nowUtc) => new()
    {
        Id = Guid.NewGuid(),
        Name = mebSchool.Name,
        Type = mebSchool.Type,
        StudentCount = studentCount,
        Province = mebSchool.Province,
        District = mebSchool.District,
        Address = address.Trim(),
        Latitude = mebSchool.Latitude,
        Longitude = mebSchool.Longitude,
        MebCode = mebSchool.InstitutionCode,
        IsVerified = true, // MEB listesinde bulundu: ihtiyaç sahibi ilçedeki gerçek okul
        IsDigitallyReady = mebSchool.IsDigitallyReady, // MEB sayfasında internet ve BT sınıfı varsa
        ManagerId = managerId,
        CreatedAt = nowUtc
    };
}
