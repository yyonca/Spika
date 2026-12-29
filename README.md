# Spika

Kırsal ve dezavantajlı okullara bağış ve gönüllü mentorluk desteğini ihtiyaç önceliğine göre adil şekilde yönlendiren bir web platformu.

## Roller
- Okul yetkilisi (SchoolManager)
- Bağışçı (Donor)
- Mentor
- Admin

## Mimari
Clean Architecture, dört katman ve bir test projesi:

```
src/
  Spika.Domain          // Entity'ler, enum'lar, iş kuralları (dışa bağımlılık yok)
  Spika.Application     // CQRS (MediatR), FluentValidation, modül klasörleri
  Spika.Infrastructure  // EF Core + Npgsql (PostgreSQL), DbContext, konfigürasyonlar
  Spika.Api             // ASP.NET Core Web API host'u
tests/
  Spika.Tests           // xUnit test projesi
```

Bağımlılık yönü: `Application -> Domain`, `Infrastructure -> Application`, `Api -> Application + Infrastructure`.

### Application özellikleri
`Spika.Application/Features` altında her modül (`Auth`, `Schools`, `Donations`, `Mentoring`, `Admin`) `Commands` ve `Queries` alt klasörlerine ayrılır; her komut ve sorgu kendi klasöründe doğrulayıcısıyla birlikte durur.

### İhtiyaç puanı
`Spika.Domain/Services/NeedScoreCalculator` her okul için 0–100 arası açıklanabilir bir puan hesaplar; bağışçı listesi bu puana göre sıralanır:

| Etken | En fazla |
|---|---|
| Karşılanmamış ihtiyaç oranı | 50 |
| Aldığı destek (hiç bağış almayan tam puan) | 25 |
| Dijital altyapı eksikliği | 15 |
| Bekleme süresi (60 gün ve üzeri tam puan) | 10 |

### Okul kaydı ve MEB doğrulaması
Okul yetkilisi okulun MEB kurumsal e-posta adresiyle (`kurumkodu@meb.k12.tr`) kayıt olur. Backend adresteki kurum kodunu MEB okul listesinde (`MebSchools` tablosu) arar:

- **Listede varsa** okul otomatik onaylanır. Okulun adı, türü, il/ilçesi ve konumu MEB verisinden alınır; yetkili yalnızca güncel öğrenci sayısını ve kargo adresini girer. Form, adres yazılırken okulun adını gösterir ve MEB'deki öğrenci sayısıyla adresi öneri olarak doldurur.
- **Listede yoksa** kayıt reddedilir ve hesap açılmaz. Aynı okul ikinci kez kaydedilemez.

Liste yalnızca SEGE-2022 6. kademedeki (en az gelişmiş) ilçelerin okullarını içerdiği için listede bulunmak "ihtiyaç sahibi" sayılır. E-postanın kayıt olan kişiye ait olduğu doğrulanmaz (doğrulama kodu gönderilmez); kurum kodları herkese açık olduğundan bu bilinçli bir sınırlamadır. Genel kayıt formu (`/api/auth/register`) yalnızca bağışçı hesabı açar.

**Gerçek okul verisi.** Liste `tools/okul-veri/okul_topla.py` ile okulların MEB sitelerinden toplanır: öğrenci, öğretmen, derslik, internet, BT sınıfı, kütüphane, ısınma, ilçe merkezine uzaklık ve konum. Bu bilgiler bağışçının okul sayfasında ve okul panelinde *MEB'e göre okul* kartında, yöneticinin *MEB okul listesi* sayfasında (il/ilçe, arama, "interneti yok", "BT sınıfı yok" filtreleri) görünür. Kayıtta okulun "dijital hazır" bilgisi de bu veriden gelir (internet ve BT sınıfı varsa). Fiziki durum bilgileri okulların kendi beyanıdır.

**Gerçek veri repoda yok.** Repo herkese açık olduğu için toplanan okul verisi yalnızca yerelde durur ve `.gitignore`'dadır. Repoda uydurma bir örnek vardır: `SeedData/meb-okullar.ornek.csv` (8 okul, kurum kodları `9900101`–`9900108`; adlar, adresler ve konumlar uydurmadır). Derleme `SeedData/meb-okullar.csv` varsa onu, yoksa örneği uygulamaya gömer; projeyi yeni indiren biri örnek veriyle çalışır.

**Gerçek veriyi yüklemek ya da güncellemek:**

```bash
cd tools/okul-veri && python3 okul_topla.py --curl     # yarıda kalırsa kaldığı yerden devam eder
cp data/okullar.csv ../../src/Spika.Infrastructure/Persistence/SeedData/meb-okullar.csv
```

API her açılışta gömülü listeyi `MebSchools` tablosuyla eşitler (yeni okulları ekler, değişenleri günceller, listeden çıkanları siler); veritabanını sıfırlamak gerekmez. Boş ya da bozuk dosya mevcut listeyi silmez. Konumu olmayan okula ilçesindeki okulların ortalama konumu verilir. Docker imajı yerel klasörden derlendiği için gerçek dosya varsa imaja da girer. Örnek verideki beş seed okulun `99000xx` kodları listede yer almaz.

### Bağış ve kargo akışı
Depo yoktur: bağışçı paketi kargoyla doğrudan okulun açık adresine gönderir. Böylece bağışçı → depo → okul çift taşıması ve depoyu yönetecek bir aracı ortadan kalkar.

**Kargo bekleniyor → Kargoya verildi → Teslim edildi.** Çıkışlar: **Okul reddetti**, **İptal edildi**. Her durum değişikliği kimin yaptığı ve nedeniyle birlikte durum geçmişine yazılır.

| Rol | Yapabildikleri |
|---|---|
| Bağışçı | Bağış oluşturunca paket kodu ve gönderim adresini alır. Kodu kutuya yazar, paketi kargoya verir, *Bağışlarım*'da kargo firmasını ve takip numarasını girer. Okul teslim alana kadar numarayı düzeltebilir, kargoya vermediği bağışı iptal edebilir. |
| Okul | *Gelen bağışlar*'ı görür ama paket kodunu görmez. Kodu kutunun üzerinden okuyup girerek **Teslim aldım** ya da gerekçeyle **Reddet** der; kod paketin gerçekten okula ulaştığını kanıtlar. Takip numarası girilmemiş olsa da kodla onaylayabilir. |
| Admin | *Kargo izleme*'de yalnızca izler. 14 günden uzun bekleyen bağışlar gecikmiş sayılır ve en üstte durur. Takip numarasını kargo firmasının sitesinden elle kontrol edip **Doğrulandı** / **Hatalı** işaretleyebilir; bu isteğe bağlıdır ve bağışın ilerlemesini durdurmaz. |
| Sistem | Saatlik arka plan görevi 30 gün içinde kargoya verilmeyen bağışı otomatik iptal eder. |

Teslimde ayrılan miktar ihtiyacın *karşılanan* kısmına geçer; ret ve iptalde yeniden bağışa açılır.

## Teknoloji
- .NET 10 (LTS)
- PostgreSQL 16 (docker-compose üzerinden)
- Angular 22 + Leaflet / OpenStreetMap
- EF Core + Npgsql
- MediatR (CQRS) + FluentValidation

## Çalıştırma

### JWT imza anahtarı
Anahtar repoda tutulmaz; ilk çalıştırmadan önce bir kez ayarlanır (en az 32 karakter):
```bash
cp .env.example .env
echo "JWT_SECRET=$(openssl rand -base64 48)" >> .env          # Docker için
dotnet user-secrets set "JwtSettings:Secret" "$(openssl rand -base64 48)" --project src/Spika.Api   # dotnet run için
```
Anahtar tanımlı değilse `docker compose` başlamaz, API de açılışta neyin eksik olduğunu söyleyen bir hatayla durur.

### Tek komutla (Docker)
```bash
docker compose up -d --build
```
- Arayüz: http://localhost:8080
- API / Swagger: http://localhost:5080/swagger (port `API_PORT` ortam değişkeniyle değiştirilebilir)

### Geliştirme
```bash
docker compose up -d appdb                      # yalnızca veritabanı
cd src/Spika.Api && dotnet run --launch-profile http   # API: http://localhost:5199
cd Spika.Client && npx ng serve                 # Arayüz: http://localhost:4200
```
Arayüz `/api` isteklerini `proxy.conf.json` ile API'ye yönlendirir.

### Demo hesapları (örnek veri)
| Rol | E-posta | Parola |
|---|---|---|
| Admin | admin@spika.com | Admin123* |
| Okul yetkilisi (Nevşehir · Kozaklı Köy İlkokulu) | kozakli@spika.com | Manager123* |
| Okul yetkilisi (Hakkari · Çukurca Atatürk Ortaokulu) | cukurca@spika.com | Manager123* |
| Okul yetkilisi (Muş · Malazgirt Lisesi) | malazgirt@spika.com | Manager123* |
| Okul yetkilisi (Ağrı · Doğubayazıt İlkokulu) | dogubayazit@spika.com | Manager123* |
| Okul yetkilisi (Ağrı · Güneşli Anaokulu, onay bekliyor) | patnos@spika.com | Manager123* |
| Bağışçı | donor@spika.com | Donor123* |
| Mentor | mentor@gmail.com | Mentor123* |
| Mentor (onay bekliyor) | can.mentor@gmail.com | Mentor123* |

Okul kaydı denemesi için MEB listesindeki, henüz kayıtlı olmayan herhangi bir okulun kodu kullanılabilir: yönetici panelinde *MEB okul listesi* sayfasını "Kayıtsız" filtresiyle aç, kurum kodunu `kurumkodu@meb.k12.tr` biçiminde yaz. Örnek veriyle: `9900101@meb.k12.tr` (Örnek Yıldız İlkokulu, Harran). Listede olmayan bir kod (ör. `123456@meb.k12.tr`) reddedilir.

Örnek bağışların paket kodları (okul panelinde teslim alırken girilir):

| Paket kodu | Okul | Durum |
|---|---|---|
| K-2026-KZK5BK | Kozaklı Köy İlkokulu | Kargo bekleniyor, 20 gündür (gecikmiş) |
| K-2026-CKR2TB | Çukurca Atatürk Ortaokulu | Kargoya verildi (anonim) |
| K-2026-DGBMNT | Doğubayazıt İlkokulu | Kargo bekleniyor |

Örnek veri yalnızca boş veritabanına yüklenir. Örnek veri değiştiyse veritabanını sıfırla: `docker compose down -v && docker compose up -d --build`.

Development ortamında giriş sayfası veritabanındaki kullanıcıları listeler ve parolasız hızlı giriş sağlar (`DevController`); diğer ortamlarda bu uçlar 404 döner.
