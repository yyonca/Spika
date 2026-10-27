using Spika.Domain.Common;

namespace Spika.Domain.Entities;

public class Mentor : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public string Expertise { get; set; } = default!;
    public string GradeLevels { get; set; } = default!;
    public bool IsVerified { get; set; }
    public int TotalHours { get; set; }

    public ICollection<Slot> Slots { get; set; } = new List<Slot>();
    
}