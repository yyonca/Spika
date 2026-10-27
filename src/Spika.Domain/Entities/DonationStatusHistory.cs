using Spika.Domain.Common;
using Spika.Domain.Enums;

namespace Spika.Domain.Entities;

public class DonationStatusHistory : BaseEntity
{
    public Guid DonationId { get; set; }
    public Donation Donation { get; set; } = null!;

    public DonationStatus OldStatus { get; set; }
    public DonationStatus NewStatus { get; set; }

    public Guid ChangedById { get; set; }
    public User ChangedBy { get; set; } = null!;

    public string? Reason { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

}