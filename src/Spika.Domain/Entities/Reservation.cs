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

    public Review? Review { get; set; }
}