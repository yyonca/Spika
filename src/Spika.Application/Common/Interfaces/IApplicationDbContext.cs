using Microsoft.EntityFrameworkCore;
using Spika.Domain.Entities;

namespace Spika.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<School> Schools { get; }
    DbSet<Need> Needs { get; }
    DbSet<Donation> Donations { get; }
    DbSet<DonationItem> DonationItems { get; }
    DbSet<DonationStatusHistory> DonationStatusHistories { get; }
    DbSet<Mentor> Mentors { get; }
    DbSet<Slot> Slots { get; }
    DbSet<Reservation> Reservations { get; }
    DbSet<Review> Reviews { get; }
    DbSet<MebSchool> MebSchools { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
