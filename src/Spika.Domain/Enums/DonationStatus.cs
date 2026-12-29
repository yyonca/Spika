namespace Spika.Domain.Enums;

// Bağışçı paketi kargoyla doğrudan okulun adresine gönderir; depo yoktur.
// Ana akış: AwaitingShipment → Shipped → Delivered. Çıkışlar: RejectedBySchool, Cancelled.
public enum DonationStatus
{
    AwaitingShipment,
    Shipped,
    Delivered,
    RejectedBySchool,
    Cancelled
}
