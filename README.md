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

Örnek veri yalnızca boş veritabanına yüklenir. Örnek veri değiştiyse veritabanını sıfırla: `docker compose down -v && docker compose up -d --build`.

Development ortamında giriş sayfası veritabanındaki kullanıcıları listeler ve parolasız hızlı giriş sağlar (`DevController`); diğer ortamlarda bu uçlar 404 döner.
