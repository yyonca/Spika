using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Interfaces;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence;

public class AppDbContext : DbContext, IApplicationDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<School> Schools => Set<School>();
    public DbSet<Need> Needs => Set<Need>();
    public DbSet<Donation> Donations => Set<Donation>();
    public DbSet<DonationItem> DonationItems => Set<DonationItem>();
    public DbSet<DonationStatusHistory> DonationStatusHistories => Set<DonationStatusHistory>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<Mentor> Mentors => Set<Mentor>();
    public DbSet<Slot> Slots => Set<Slot>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<DeliveryStop> DeliveryStops => Set<DeliveryStop>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}