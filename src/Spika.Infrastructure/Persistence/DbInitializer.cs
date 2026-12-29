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

        // Nevşehir'in turizm bölgesi dışında kalan kırsal ilçesindeki köy okulu (örnek veri)
        var schoolNevsehir = new School
        {
            Id = Guid.NewGuid(),
            Name = "Kozaklı Köy İlkokulu",
            Type = SchoolType.Primary,
            StudentCount = 48,
            Province = "Nevşehir",
            District = "Kozaklı",
            MebCode = "9900001",
            Address = "Yeni Mahalle, Okul Sokak No: 4, 50600 Kozaklı/Nevşehir",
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
            MebCode = "9900002",
            Address = "Cumhuriyet Mahallesi, Atatürk Caddesi No: 12, 30700 Çukurca/Hakkari",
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
            MebCode = "9900003",
            Address = "Kale Mahallesi, Eğitim Sokak No: 3, 49400 Malazgirt/Muş",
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
            MebCode = "9900004",
            Address = "Ahmedi Hani Mahallesi, Okul Caddesi No: 8, 04400 Doğubayazıt/Ağrı",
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
            MebCode = "9900005",
            Address = "Fatih Mahallesi, Güneş Sokak No: 2, 04500 Patnos/Ağrı",
            Latitude = 39.2339,
            Longitude = 42.8628,
            IsVerified = false,
            IsDigitallyReady = false,
            ManagerId = patnosManager.Id,
            CreatedAt = DateTime.UtcNow
        };

        context.Schools.AddRange(schoolNevsehir, schoolHakkari, schoolMus, schoolAgri, schoolPending);

        // Örnek adresler temsilidir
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

        // Örnek bağışlar; ihtiyaçlardaki karşılanan ve rezerve miktarlarla tutarlıdır.
        // Okul paneli teslim alırken bu paket kodlarını ister (README'de listelenir).
        var now = DateTime.UtcNow;
        Donation SampleDonation(Need need, int quantity, string code, int createdDaysAgo, bool anonymous = false)
        {
            var created = now.AddDays(-createdDaysAgo);
            var donation = new Donation
            {
                Id = Guid.NewGuid(),
                PackageCode = code,
                DonorId = donorUser.Id,
                SchoolId = need.SchoolId,
                Status = DonationStatus.AwaitingShipment,
                IsAnonymous = anonymous,
                TrackingCheck = TrackingCheckStatus.NotChecked,
                CreatedAt = created
            };
            donation.DonationItems.Add(new DonationItem
            {
                Id = Guid.NewGuid(),
                NeedId = need.Id,
                ItemName = need.ItemName,
                Quantity = quantity,
                Condition = ItemCondition.New,
                CreatedAt = created
            });
            donation.StatusHistories.Add(new DonationStatusHistory
            {
                Id = Guid.NewGuid(),
                OldStatus = DonationStatus.AwaitingShipment,
                NewStatus = DonationStatus.AwaitingShipment,
                ChangedById = donorUser.Id,
                Reason = "Bağış oluşturuldu; paketin kargoya verilmesi bekleniyor.",
                ChangedAt = created,
                CreatedAt = created
            });
            return donation;
        }

        void Ship(Donation donation, CargoCompany company, string trackingNumber, int daysAgo)
        {
            var at = now.AddDays(-daysAgo);
            donation.CargoCompany = company;
            donation.TrackingNumber = trackingNumber;
            donation.ShippedAt = at;
            donation.ChangeStatus(DonationStatus.Shipped, donorUser.Id, $"Kargoya verildi ({trackingNumber}).", at);
        }

        void Deliver(Donation donation, Guid managerId, int daysAgo)
        {
            var at = now.AddDays(-daysAgo);
            donation.DeliveredAt = at;
            donation.ChangeStatus(DonationStatus.Delivered, managerId, "Okul paket koduyla teslim aldı.", at);
        }

        // Kozaklı kitap: 10 adet teslim edildi, 5 adet 20 gündür kargoya verilmedi (admin ekranında gecikmiş)
        var kozakliDelivered = SampleDonation(needs[0], 10, "K-2026-KZKTEA", 40);
        Ship(kozakliDelivered, CargoCompany.ArasKargo, "3456789012", 38);
        Deliver(kozakliDelivered, kozakliManager.Id, 35);
        kozakliDelivered.TrackingCheck = TrackingCheckStatus.Verified;
        kozakliDelivered.TrackingCheckedAt = now.AddDays(-37);
        kozakliDelivered.TrackingCheckedById = adminUser.Id;
        var kozakliOverdue = SampleDonation(needs[0], 5, "K-2026-KZK5BK", 20);

        // Çukurca tablet: 2 adet anonim bağış kargoda
        var cukurcaShipped = SampleDonation(needs[1], 2, "K-2026-CKR2TB", 4, anonymous: true);
        Ship(cukurcaShipped, CargoCompany.YurticiKargo, "YK123456789", 3);

        // Malazgirt kalem seti: tamamı teslim edildi
        var malazgirtDelivered = SampleDonation(needs[2], 75, "K-2026-MLZKLM", 28);
        Ship(malazgirtDelivered, CargoCompany.PttKargo, "KP0123456789", 27);
        Deliver(malazgirtDelivered, malazgirtManager.Id, 24);

        // Doğubayazıt mont: 20 adet teslim edildi, 10 adet yeni oluşturuldu
        var dogubayazitDelivered = SampleDonation(needs[3], 20, "K-2026-DGBMTB", 22);
        Ship(dogubayazitDelivered, CargoCompany.MngKargo, "MNG98765432", 21);
        Deliver(dogubayazitDelivered, dogubayazitManager.Id, 18);
        var dogubayazitWaiting = SampleDonation(needs[3], 10, "K-2026-DGBMNT", 2);

        context.Donations.AddRange(kozakliDelivered, kozakliOverdue, cukurcaShipped, malazgirtDelivered,
            dogubayazitDelivered, dogubayazitWaiting);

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
