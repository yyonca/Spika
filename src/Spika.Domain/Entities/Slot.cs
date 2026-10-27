using Spika.Domain.Common;
namespace Spika.Domain.Entities;
public class Slot : BaseEntity
{
    public Guid MentorId { get; set; }
    public Mentor Mentor { get; set; } = default!;

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public Reservation? Reservation { get; set; }
}