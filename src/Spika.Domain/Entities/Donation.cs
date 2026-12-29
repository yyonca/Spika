using Spika.Domain.Common;
using Spika.Domain.Enums;

namespace Spika.Domain.Entities;

public class Donation : BaseEntity
{
    // Bağışçı kutunun üzerine yazar; okul teslim alırken kutudan okuyup girer (okula listede gösterilmez)
    public string PackageCode { get; set; } = default!;
    public Guid DonorId { get; set; }
    public User Donor { get; set; } = default!;

    public Guid SchoolId { get; set; }
    public School School { get; set; } = default!;

    public DonationStatus Status { get; set; }
    public bool IsAnonymous { get; set; }

    // Kargo bilgisi bağışçı paketi kargoya verdikten sonra girilir; okul teslim alana kadar düzeltilebilir
    public CargoCompany? CargoCompany { get; set; }
    public string? TrackingNumber { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }

    public TrackingCheckStatus TrackingCheck { get; set; }
    public DateTime? TrackingCheckedAt { get; set; }
    public Guid? TrackingCheckedById { get; set; }
    public User? TrackingCheckedBy { get; set; }

    public ICollection<DonationItem> DonationItems { get; set; } = new List<DonationItem>();
    public ICollection<DonationStatusHistory> StatusHistories { get; set; } = new List<DonationStatusHistory>();

    public bool IsFinal => Status is DonationStatus.Delivered or DonationStatus.RejectedBySchool or DonationStatus.Cancelled;

    // Durumu değiştirir ve geçmişe kimin, neden yaptığını yazar. changedById boşsa sistem yapmıştır.
    public void ChangeStatus(DonationStatus newStatus, Guid? changedById, string reason, DateTime nowUtc)
    {
        StatusHistories.Add(new DonationStatusHistory
        {
            Id = Guid.NewGuid(),
            DonationId = Id,
            OldStatus = Status,
            NewStatus = newStatus,
            ChangedById = changedById,
            Reason = reason,
            ChangedAt = nowUtc,
            CreatedAt = nowUtc
        });
        Status = newStatus;
    }

    // Teslim alındı: rezerve edilen miktar karşılanmış sayılır. DonationItems ve Need yüklenmiş olmalı.
    public void FulfillNeeds()
    {
        foreach (var item in DonationItems.Where(i => i.Need != null))
        {
            item.Need!.ReservedQuantity = Math.Max(item.Need.ReservedQuantity - item.Quantity, 0);
            item.Need.FulfilledQuantity += item.Quantity;
        }
    }

    // İptal ya da ret: rezerve edilen miktar başka bağışçılara yeniden açılır. DonationItems ve Need yüklenmiş olmalı.
    public void ReleaseReservations()
    {
        foreach (var item in DonationItems.Where(i => i.Need != null))
        {
            item.Need!.ReservedQuantity = Math.Max(item.Need.ReservedQuantity - item.Quantity, 0);
        }
    }
}
