using Spika.Domain.Enums;

namespace Spika.Application.DTOs;

public record CreateDonationItemRequest(Guid NeedId, int Quantity, ItemCondition ItemCondition);

public record CreateDonationRequest(Guid SchoolId, bool IsAnonymous, List<CreateDonationItemRequest> Items);

// Bağışçı paketi kargoyla doğrudan bu adrese gönderir
public record CreateDonationResult(string PackageCode, string SchoolName, string ShippingAddress);

public record SetTrackingRequest(CargoCompany CargoCompany, string TrackingNumber);

public record ReceiveDonationRequest(string PackageCode);

public record RejectDonationRequest(string PackageCode, string Reason);

public record SetTrackingCheckRequest(TrackingCheckStatus Status);

public record DonationItemSummaryDto(string ItemName, int Quantity, string Condition);

// ChangedBy: admin görünümünde ad soyad, diğer görünümlerde rol (Bağışçı, Okul, Yönetici, Sistem)
public record DonationHistoryDto(string OldStatus, string NewStatus, string ChangedBy, string? Reason, DateTime ChangedAt);

public record MyDonationDto(
    Guid Id,
    string PackageCode,
    string SchoolName,
    string SchoolProvince,
    string ShippingAddress,
    string Status,
    bool IsAnonymous,
    DateTime CreatedAt,
    string? CargoCompany,
    string? TrackingNumber,
    DateTime? ShippedAt,
    DateTime? DeliveredAt,
    string TrackingCheck,
    bool CanEditTracking,
    bool CanCancel,
    DateTime? AutoCancelAt,
    List<DonationItemSummaryDto> Items,
    List<DonationHistoryDto> History);

// Okul paket kodunu görmez; kodu kutunun üzerinden okuyup girerek teslimi kanıtlar
public record IncomingDonationDto(
    Guid Id,
    string DonorName,
    string Status,
    DateTime CreatedAt,
    string? CargoCompany,
    string? TrackingNumber,
    DateTime? ShippedAt,
    DateTime? DeliveredAt,
    bool CanRespond,
    List<DonationItemSummaryDto> Items,
    List<DonationHistoryDto> History);

public record ShipmentDto(
    Guid Id,
    string PackageCode,
    string DonorName,
    bool IsAnonymous,
    string SchoolName,
    string SchoolProvince,
    string Status,
    DateTime CreatedAt,
    int DaysWaiting,
    bool IsOverdue,
    string? CargoCompany,
    string? TrackingNumber,
    DateTime? ShippedAt,
    DateTime? DeliveredAt,
    string TrackingCheck,
    DateTime? TrackingCheckedAt,
    int ItemCount,
    List<DonationHistoryDto> History);
