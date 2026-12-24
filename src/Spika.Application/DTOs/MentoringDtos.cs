namespace Spika.Application.DTOs;

// Mentor paneli üst kartları ve profil bölümü
public record MentorProfileDto(
    string FullName,
    string Expertise,
    string GradeLevels,
    bool IsVerified,
    int TotalHours,
    int OpenSlots,
    int UpcomingSessions,
    int CompletedSessions,
    double? AverageRating);

// Status: Open (boş), Booked (rezerve), Completed (tamamlandı), Expired (boş geçti)
public record MentorSlotDto(
    Guid Id,
    DateTime StartTime,
    DateTime EndTime,
    string Status,
    string? SchoolName,
    string? Topic);

public record MentorSessionDto(
    Guid ReservationId,
    DateTime StartTime,
    DateTime EndTime,
    string SchoolName,
    string Province,
    string District,
    string Topic,
    string? MeetingLink,
    bool IsCompleted,
    int? Rating,
    string? Comment);

// Okulun rezerve edebileceği açık slot
public record AvailableSlotDto(
    Guid SlotId,
    string MentorName,
    string Expertise,
    string GradeLevels,
    DateTime StartTime,
    DateTime EndTime,
    double? MentorRating);

public record SchoolReservationDto(
    Guid ReservationId,
    DateTime StartTime,
    DateTime EndTime,
    string MentorName,
    string Expertise,
    string Topic,
    string? MeetingLink,
    bool IsCompleted,
    int? Rating,
    string? Comment);
