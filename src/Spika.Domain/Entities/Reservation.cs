using Spika.Domain.Common;

namespace Spika.Domain.Entities;

public class Reservation : BaseEntity
{
    public Guid SlotId { get; set; }
    public Slot Slot { get; set; } = default!;

    public Guid SchoolId { get; set; }
    public School School { get; set; } = default!;

    public string Topic { get; set; } = default!;
    public string? MeetingLink { get; set; }

    // Mentor seansı tamamlandı olarak işaretlediğinde dolar; okul ancak bundan sonra değerlendirme yapabilir
    public DateTime? CompletedAt { get; set; }

    public Review? Review { get; set; }
}