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

### Application modülleri
`Schools`, `Donations`, `Logistics`, `Mentoring`, `Notifications`, `Reporting` — her biri `Commands`, `Queries`, `Events` alt klasörleriyle.

## Teknoloji
- .NET 10 (LTS)
- PostgreSQL (PostGIS imajı ile, docker-compose üzerinden)
- EF Core + Npgsql
- MediatR (CQRS) + FluentValidation

## Geliştirme ortamını çalıştırma
```bash
docker compose up -d
dotnet build
```

> Bu aşamada yalnızca backend iskeleti ve veritabanı kurulur. Kimlik doğrulama, controller'lar ve frontend (Angular) ayrı adımlarda eklenecektir.
