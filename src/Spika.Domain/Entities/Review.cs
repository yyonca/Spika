using Spika.Domain.Common;

namespace Spika.Domain.Entities;

public class Review : BaseEntity
{
    public Guid ReservationId { get; set; }
    public Reservation Reservation { get; set; } = default!;

    public int Rating { get; set; }
    public string? Comment { get; set; }
}