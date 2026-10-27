using Spika.Domain.Common;
using Spika.Domain.Enums;

namespace Spika.Domain.Entities;

public class Donation : BaseEntity
{
    public string PackageCode { get; set; } = default!;
    public Guid DonorId { get; set; }
    public User Donor { get; set; } = default!;

    public Guid SchoolId { get; set; }
    public School School { get; set; } = default!;

    public DonationStatus Status { get; set; }
    public DeliveryMethod DeliveryMethod { get; set; }
    public bool IsAnonymous { get; set; }

    public ICollection<DonationItem> DonationItems { get; set; } = new List<DonationItem>();
    public ICollection<DonationStatusHistory> StatusHistories { get; set; } = new List<DonationStatusHistory>();
    
}