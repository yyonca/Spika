using Spika.Domain.Common;

namespace Spika.Domain.Entities;

public class DeliveryStop : BaseEntity
{
    public Guid DeliveryId { get; set; }
    public Delivery Delivery { get; set; } = default!;

    public Guid SchoolId { get; set; }
    public School School { get; set; } = default!;
    public int Order { get; set; }

}