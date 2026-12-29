using Spika.Domain.Common;
using Spika.Domain.Enums;

namespace Spika.Domain.Entities;

public class DonationStatusHistory : BaseEntity
{
    public Guid DonationId { get; set; }
    public Donation Donation { get; set; } = null!;

    public DonationStatus OldStatus { get; set; }
    public DonationStatus NewStatus { get; set; }

    // Boşsa değişikliği sistem yaptı (ör. 30 gün içinde kargoya verilmeyen bağışın otomatik iptali)
    public Guid? ChangedById { get; set; }
    public User? ChangedBy { get; set; }

    public string? Reason { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

}