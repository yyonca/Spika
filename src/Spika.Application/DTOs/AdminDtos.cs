namespace Spika.Application.DTOs;

// Yönetici genel bakış ekranı: sistemin tamamının özeti
public record SystemOverviewDto(
    UserCountsDto Users,
    SchoolCountsDto Schools,
    NeedCountsDto Needs,
    DonationCountsDto Donations,
    MentoringCountsDto Mentoring,
    List<SchoolActivityDto> SchoolActivity
);

public record UserCountsDto(int Total, int Admins, int SchoolManagers, int Mentors, int Donors);

// MebListed: MEB listesindeki (ihtiyaç sahibi ilçelerdeki) okul sayısı; Verified bunların kaçının kayıtlı olduğunu gösterir
public record SchoolCountsDto(int Verified, int Pending, int Rejected, int TotalStudents, int MebListed);

// Adetler ihtiyaç kalemlerinin toplamıdır (ör. 40 kitap)
public record NeedCountsDto(int Items, int Quantity, int Fulfilled, int Reserved);

public record DonationCountsDto(
    int Total,
    int AwaitingShipment,
    int Shipped,
    int Delivered,
    int RejectedBySchool,
    int Cancelled,
    int Overdue,
    int DeliveredItemQuantity,
    int Donors
);

public record MentoringCountsDto(
    int VerifiedMentors,
    int PendingMentors,
    int OpenSlots,
    int UpcomingSessions,
    int AwaitingCompletion,
    int CompletedSessions,
    int MentorHours,
    double? AverageRating
);

public record SchoolActivityDto(
    Guid Id,
    string Name,
    string Province,
    string District,
    int StudentCount,
    string Status,
    string ManagerEmail,
    int NeedQuantity,
    int FulfilledQuantity,
    int ReservedQuantity,
    int ActiveDonations,
    int DeliveredDonations,
    int MentorSessions,
    int CompletedMentorSessions
);

// Mentorların toplu etkinlik raporu
public record MentorActivityDto(
    Guid MentorId,
    string FullName,
    string Email,
    string Expertise,
    string GradeLevels,
    bool IsVerified,
    DateTime JoinedAt,
    int TotalHours,
    int SlotsOffered,
    int OpenSlots,
    int ExpiredSlots,
    int UpcomingSessions,
    int AwaitingCompletion,
    int CompletedSessions,
    int SchoolsServed,
    double? AverageRating,
    int ReviewCount,
    DateTime? LastSessionAt,
    List<MentorActivitySessionDto> Sessions
);

// State: Upcoming, AwaitingCompletion, Completed, Reviewed
public record MentorActivitySessionDto(
    Guid ReservationId,
    DateTime StartTime,
    DateTime EndTime,
    string SchoolName,
    string Province,
    string District,
    string Topic,
    string State,
    int? Rating,
    string? Comment
);
