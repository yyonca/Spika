using Spika.Domain.Common;

namespace Spika.Domain.Entities;

public class Delivery : BaseEntity
{
    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = default!;

    public DateTime DeliveryDate { get; set; }
    public double? TotalKm { get; set; }

    public ICollection<DeliveryStop> Stops { get; set; } = new List<DeliveryStop>();
}