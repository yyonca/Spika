using Spika.Domain.Common;

namespace Spika.Domain.Entities;

public class Warehouse : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Province { get; set; } = default!;
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}