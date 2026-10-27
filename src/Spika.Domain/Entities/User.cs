using Spika.Domain.Enums;
using Spika.Domain.Common;

namespace Spika.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public UserRole Role { get; set; }

    public ICollection<School> ManagedSchools { get; set; } = new List<School>();
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    public ICollection<DonationStatusHistory> StatusHistories { get; set; } = new List<DonationStatusHistory>();
    public Mentor? MentorProfile { get; set; }
}