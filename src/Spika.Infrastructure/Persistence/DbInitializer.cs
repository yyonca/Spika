using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Spika.Domain.Entities;
using Spika.Domain.Enums;

namespace Spika.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Schools.AnyAsync())
        {
            return;
        }

        var passwordHasher = new PasswordHasher<User>();
        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Sistem Yöneticisi",
            Email = "admin@spika.com",
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow
        };
        adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin123*");

        // Her okulun kendi yetkilisi vardır; panel yetkilinin tek okulunu gösterir
        User Manager(string fullName, string email)
        {
            var manager = new User
            {
                Id = Guid.NewGuid(),
                FullName = fullName,
                Email = email,
                Role = UserRole.SchoolManager,
                CreatedAt = DateTime.UtcNow
            };
            manager.PasswordHash = passwordHasher.HashPassword(manager, "Manager123*");
            return manager;
        }

        var kozakliManager = Manager("Dilara Savaşkan", "kozakli@spika.com");
        var cukurcaManager = Manager("Emre Yıldız", "cukurca@spika.com");
        var malazgirtManager = Manager("Zeynep Arslan", "malazgirt@spika.com");
        var dogubayazitManager = Manager("Berna Boler", "dogubayazit@spika.com");
        var patnosManager = Manager("Murat Kaya", "patnos@spika.com");

        var donorUser = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Melisa Baş",
            Email = "donor@spika.com",
            Role = UserRole.Donor,
            CreatedAt = DateTime.UtcNow
        };
        donorUser.PasswordHash = passwordHasher.HashPassword(donorUser, "Donor123*");

        var mentorUser = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Tuğba Çakar",
            Email = "mentor@gmail.com",
            Role = UserRole.Mentor,
            CreatedAt = DateTime.UtcNow
        };
        mentorUser.PasswordHash = passwordHasher.HashPassword(mentorUser, "Mentor123*");

        // Demo için admin onayı bekleyen mentor
        var pendingMentorUser = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Can Demir",
            Email = "can.mentor@gmail.com",
            Role = UserRole.Mentor,
            CreatedAt = DateTime.UtcNow
        };
        pendingMentorUser.PasswordHash = passwordHasher.HashPassword(pendingMentorUser, "Mentor123*");

        context.Users.AddRange(adminUser, kozakliManager, cukurcaManager, malazgirtManager, dogubayazitManager,
            patnosManager, donorUser, mentorUser, pendingMentorUser);

        var mentorProfile = new Mentor
        {
            Id = Guid.NewGuid(),
            UserId = mentorUser.Id,
            Expertise = "Matematik",
            GradeLevels = "İlkokul, Ortaokul",
            IsVerified = true,
            TotalHours = 15,
            CreatedAt = DateTime.UtcNow
        };
        var pendingMentorProfile = new Mentor
        {
            Id = Guid.NewGuid(),
            UserId = pendingMentorUser.Id,
            Expertise = "Fen Bilimleri",
            GradeLevels = "Ortaokul",
            IsVerified = false,
            TotalHours = 0,
            CreatedAt = DateTime.UtcNow
        };
        context.Mentors.AddRange(mentorProfile, pendingMentorProfile);

        var warehouse = new Warehouse
        {
            Id = Guid.NewGuid(),
            Name = "Van Merkez Lojistik Deposu",
            Province = "Van",
            Latitude = 38.4942,
            Longitude = 43.3800,
            CreatedAt = DateTime.UtcNow
        };
        context.Warehouses.Add(warehouse);

        // Nevşehir'in turizm bölgesi dışında kalan kırsal ilçesindeki köy okulu (örnek veri)
        var schoolNevsehir = new School
        {
            Id = Guid.NewGuid(),
            Name = "Kozaklı Köy İlkokulu",
            Type = SchoolType.Primary,
            StudentCount = 48,
            Province = "Nevşehir",
            District = "Kozaklı",
            Latitude = 39.2181,
            Longitude = 34.8481,
            IsVerified = true,
            IsDigitallyReady = false,
            ManagerId = kozakliManager.Id,
            CreatedAt = DateTime.UtcNow
        };

        var schoolHakkari = new School
        {
            Id = Guid.NewGuid(),
            Name = "Çukurca Atatürk Ortaokulu",
            Type = SchoolType.Secondary,
            StudentCount = 210,
            Province = "Hakkari",
            District = "Çukurca",
            Latitude = 37.2568,
            Longitude = 43.6127,
            IsVerified = true,
            IsDigitallyReady = true,
            ManagerId = cukurcaManager.Id,
            CreatedAt = DateTime.UtcNow
        };

        var schoolMus = new School
        {
            Id = Guid.NewGuid(),
            Name = "Malazgirt Lisesi",
            Type = SchoolType.High,
            StudentCount = 75,
            Province = "Muş",
            District = "Malazgirt",
            Latitude = 39.1444,
            Longitude = 42.5461,
            IsVerified = true,
            IsDigitallyReady = false,
            ManagerId = malazgirtManager.Id,
            CreatedAt = DateTime.UtcNow
        };

        var schoolAgri = new School
        {
            Id = Guid.NewGuid(),
            Name = "Doğubayazıt İlkokulu",
            Type = SchoolType.Primary,
            StudentCount = 180,
            Province = "Ağrı",
            District = "Doğubayazıt",
            Latitude = 39.5471,
            Longitude = 44.0855,
            IsVerified = true,
            IsDigitallyReady = true,
            ManagerId = dogubayazitManager.Id,
            CreatedAt = DateTime.UtcNow
        };

        // Demo için admin onayı bekleyen okul
        var schoolPending = new School
        {
            Id = Guid.NewGuid(),
            Name = "Güneşli Anaokulu",
            Type = SchoolType.Kindergarten,
            StudentCount = 42,
            Province = "Ağrı",
            District = "Patnos",
            Latitude = 39.2339,
            Longitude = 42.8628,
            IsVerified = false,
            IsDigitallyReady = false,
            ManagerId = patnosManager.Id,
            CreatedAt = DateTime.UtcNow
        };

        context.Schools.AddRange(schoolNevsehir, schoolHakkari, schoolMus, schoolAgri, schoolPending);

        var needs = new List<Need>
        {
            new()
            {
                Id = Guid.NewGuid(),
                SchoolId = schoolNevsehir.Id,
                Category = NeedCategory.Books,
                ItemName = "Hikâye ve roman seti",
                Quantity = 50,
                FulfilledQuantity = 10,
                ReservedQuantity = 5,
                AgeGroup = "10-14",
                OnlyNewOrLightlyUsed = true,
                NoSmallParts = false,
                CleanAndComplete = true,
                CreatedAt = DateTime.UtcNow.AddDays(-45)
            },

            new()
            {
                Id = Guid.NewGuid(),
                SchoolId = schoolHakkari.Id,
                Category = NeedCategory.Technology,
                ItemName = "Tablet",
                Quantity = 15,
                FulfilledQuantity = 0,
                ReservedQuantity = 2,
                AgeGroup = "11-15",
                OnlyNewOrLightlyUsed = false,
                NoSmallParts = false,
                CleanAndComplete = true,
                CreatedAt = DateTime.UtcNow.AddDays(-12)
            },

            new()
            {
                Id = Guid.NewGuid(),
                SchoolId = schoolMus.Id,
                Category = NeedCategory.Stationery,
                ItemName = "Kalem seti",
                Quantity = 75,
                FulfilledQuantity = 75,
                ReservedQuantity = 0,
                AgeGroup = "4-6",
                OnlyNewOrLightlyUsed = true,
                NoSmallParts = true,
                CleanAndComplete = true,
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            },

            new()
            {
                Id = Guid.NewGuid(),
                SchoolId = schoolAgri.Id,
                Category = NeedCategory.Clothing,
                ItemName = "Mont ve bot seti",
                Quantity = 60,
                FulfilledQuantity = 20,
                ReservedQuantity = 10,
                AgeGroup = "7-10",
                OnlyNewOrLightlyUsed = true,
                NoSmallParts = false,
                CleanAndComplete = true,
                CreatedAt = DateTime.UtcNow.AddDays(-25)
            }
        };

        context.Needs.AddRange(needs);

        // Onaylı mentorun önümüzdeki günlerde açık slotları (yerel 10:00 ve 14:00, Türkiye UTC+3)
        var today = DateTime.UtcNow.Date;
        var openSlots = new[] { (1, 7), (2, 11), (4, 7), (6, 11) }
            .Select(x => new Slot
            {
                Id = Guid.NewGuid(),
                MentorId = mentorProfile.Id,
                StartTime = today.AddDays(x.Item1).AddHours(x.Item2),
                EndTime = today.AddDays(x.Item1).AddHours(x.Item2 + 1),
                CreatedAt = DateTime.UtcNow
            })
            .ToList();
        context.Slots.AddRange(openSlots);

        // Kozaklı okuluyla geçen hafta yapılmış, tamamlanmış ve puanlanmış örnek seans
        var pastSlot = new Slot
        {
            Id = Guid.NewGuid(),
            MentorId = mentorProfile.Id,
            StartTime = today.AddDays(-7).AddHours(8),
            EndTime = today.AddDays(-7).AddHours(9),
            CreatedAt = DateTime.UtcNow.AddDays(-14)
        };
        var pastReservation = new Reservation
        {
            Id = Guid.NewGuid(),
            SlotId = pastSlot.Id,
            SchoolId = schoolNevsehir.Id,
            Topic = "Kesirler ve ondalık sayılar",
            MeetingLink = "https://meet.google.com/abc-defg-hij",
            CompletedAt = pastSlot.EndTime,
            CreatedAt = DateTime.UtcNow.AddDays(-10)
        };
        var pastReview = new Review
        {
            Id = Guid.NewGuid(),
            ReservationId = pastReservation.Id,
            Rating = 5,
            Comment = "Öğrencilerimiz çok keyif aldı, kesirleri oyunlarla anlatması harikaydı.",
            CreatedAt = DateTime.UtcNow.AddDays(-6)
        };
        context.Slots.Add(pastSlot);
        context.Reservations.Add(pastReservation);
        context.Reviews.Add(pastReview);

        await context.SaveChangesAsync();
    }
}
