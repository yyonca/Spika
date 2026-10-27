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
            FullName = "System Admin",
            Email = "admin@spika.com",
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow
        };
        adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin123*");

        var managerUser = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Dilara Savaşkan (School Manager)",
            Email = "manager@ankaraokul.edu.tr",
            Role = UserRole.SchoolManager,
            CreatedAt = DateTime.UtcNow
        };
        managerUser.PasswordHash = passwordHasher.HashPassword(managerUser, "Manager123*");

        var donorUser = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Melisa Baş (Donor)",
            Email = "donor@spika.com",
            Role = UserRole.Donor,
            CreatedAt = DateTime.UtcNow
        };
        donorUser.PasswordHash = passwordHasher.HashPassword(donorUser, "Donor123*");

        var mentorUser = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Tuğba Çakar (Mentor)",
            Email = "mentor@gmail.com",
            Role = UserRole.Mentor,
            CreatedAt = DateTime.UtcNow
        };
        mentorUser.PasswordHash = passwordHasher.HashPassword(mentorUser, "Mentor123*");

        context.Users.AddRange(adminUser, managerUser, donorUser, mentorUser);

        var mentorProfile = new Mentor
        {
            Id = Guid.NewGuid(),
            UserId = mentorUser.Id,
            Expertise = "Mathematics",
            GradeLevels = "Primary, Secondary",
            IsVerified = true,
            TotalHours = 15,
            CreatedAt = DateTime.UtcNow
        };
        context.Mentors.Add(mentorProfile);

        var warehouse = new Warehouse
        {
            Id = Guid.NewGuid(),
            Name = "Ankara Central Logistics Warehouse",
            Province = "Ankara",
            Latitude = 39.9334,
            Longitude = 32.8597,
            CreatedAt = DateTime.UtcNow
        };
        context.Warehouses.Add(warehouse);

        var schoolVan = new School
        {
            Id = Guid.NewGuid(),
            Name = "Yüzüncü Yıl Primary School",
            Type = SchoolType.Primary,
            StudentCount = 110,
            Province = "Van",
            Distirict = "İpekyolu",
            Latitude = 39.9208,
            Longitude = 32.8541,
            IsVerified = true,
            IsDigitallyReady = false,
            ManagerId = managerUser.Id,
            CreatedAt = DateTime.UtcNow
        };

        var schoolHakkari = new School
        {
            Id = Guid.NewGuid(),
            Name = "Çukarda Atatürk Secondary School",
            Type = SchoolType.Secondary,
            StudentCount = 210,
            Province = "Hakkari",
            Distirict = "Çukurca",
            Latitude = 37.2568,
            Longitude = 43.6127,
            IsVerified = true,
            IsDigitallyReady = true,
            ManagerId = managerUser.Id,
            CreatedAt = DateTime.UtcNow
        };

        var schoolMus = new School
        {
            Id = Guid.NewGuid(),
            Name = "Malazgirt High School",
            Type = SchoolType.High,
            StudentCount = 75,
            Province = "Muş",
            Distirict = "Malazgirt",
            Latitude = 39.1444,
            Longitude = 42.5461,
            IsVerified = true,
            IsDigitallyReady = false,
            ManagerId = managerUser.Id,
            CreatedAt = DateTime.UtcNow
        };

        var schoolAgri = new School
        {
            Id = Guid.NewGuid(),
            Name = "Doğubayazıt Primary School",
            Type = SchoolType.Primary,
            StudentCount = 180,
            Province = "Ağrı",
            Distirict = "Doğubayazıt",
            Latitude = 39.5471,
            Longitude = 44.0855,
            IsVerified = true,
            IsDigitallyReady = true,
            ManagerId = managerUser.Id,
            CreatedAt = DateTime.UtcNow
        };

        context.Schools.AddRange(schoolVan, schoolHakkari, schoolMus, schoolAgri);

        var needs = new List<Need>
        {
            new()
            {
                Id = Guid.NewGuid(),
                SchoolId = schoolVan.Id,
                Category = NeedCategory.Books,
                ItemName = "Short story and novel set (secondary school)",
                Quantity = 50,
                FulfilledQuantity = 10,
                ReservedQuantity = 5,
                AgeGroup = "10-14",
                OnlyNewOrLightlyUsed = true,
                NoSmallParts = false,
                CleanAndComplete = true,
                CreatedAt = DateTime.UtcNow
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
                CreatedAt = DateTime.UtcNow
            },

            new()
            {
                Id = Guid.NewGuid(),
                SchoolId = schoolMus.Id,
                Category = NeedCategory.Stationery,
                ItemName = "Pencil Set",
                Quantity = 75,
                FulfilledQuantity = 75,
                ReservedQuantity = 0,
                AgeGroup = "4-6",
                OnlyNewOrLightlyUsed = true,
                NoSmallParts = true,
                CleanAndComplete = true,
                CreatedAt = DateTime.UtcNow
            },

            new()
            {
                Id = Guid.NewGuid(),
                SchoolId = schoolAgri.Id,
                Category = NeedCategory.Clothing,
                ItemName = "Winter Jacket and Boots Set",
                Quantity = 60,
                FulfilledQuantity = 20,
                ReservedQuantity = 10,
                AgeGroup = "7-10",
                OnlyNewOrLightlyUsed = true,
                NoSmallParts = false,
                CleanAndComplete = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Needs.AddRange(needs);

        await context.SaveChangesAsync();
    }
}
