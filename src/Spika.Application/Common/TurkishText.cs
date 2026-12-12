namespace Spika.Application.Common;

// Aramalar için Türkçe metni sadeleştirir: büyük/küçük harf ve Türkçe karakter farkı ortadan kalkar.
// "AĞRI", "Ağrı" ve "agri" aynı sonucu verir; veritabanının küçültmesi I/İ harflerini Türkçeye göre çevirmediği için
// karşılaştırma bellekte yapılır.
public static class TurkishText
{
    public static string Fold(string? text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        var chars = new char[text.Length];
        for (var i = 0; i < text.Length; i++)
        {
            chars[i] = text[i] switch
            {
                'İ' or 'I' or 'ı' or 'i' => 'i',
                'Ğ' or 'ğ' => 'g',
                'Ü' or 'ü' => 'u',
                'Ş' or 'ş' => 's',
                'Ö' or 'ö' => 'o',
                'Ç' or 'ç' => 'c',
                'Â' or 'â' => 'a',
                'Î' or 'î' => 'i',
                'Û' or 'û' => 'u',
                var c => char.ToLowerInvariant(c)
            };
        }

        return new string(chars).Trim();
    }

    public static bool Contains(string? source, string? query) => Fold(source).Contains(Fold(query), StringComparison.Ordinal);
}
