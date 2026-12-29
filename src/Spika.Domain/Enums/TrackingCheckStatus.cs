namespace Spika.Domain.Enums;

// Admin takip numarasını kargo firmasının sitesinden elle kontrol eder. İsteğe bağlıdır,
// bağışın ilerlemesini durdurmaz; bağışçı numarayı değiştirirse kontrol sıfırlanır.
public enum TrackingCheckStatus
{
    NotChecked,
    Verified,
    Invalid
}
