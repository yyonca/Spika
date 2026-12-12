using Spika.Domain.Common;
using Spika.Domain.Enums;

namespace Spika.Domain.Entities;

public class School : BaseEntity
{
    public string Name { get; set; } = default!;
    public SchoolType Type { get; set; }
    public int StudentCount { get; set; }
    public string Province { get; set; } = default!;
    public string District { get; set; } = default!;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsVerified { get; set; }
    public bool IsRejected { get; set; }
    public bool IsDigitallyReady { get; set; }

    public Guid ManagerId { get; set; }
    public User Manager { get; set; } = default!;

    public ICollection<Need> Needs { get; set; } = new List<Need>();
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    public ICollection<DeliveryStop> DeliveryStops { get; set; } = new List<DeliveryStop>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

}