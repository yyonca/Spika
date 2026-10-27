using Spika.Domain.Common;
using Spika.Domain.Enums;

namespace Spika.Domain.Entities;

public class DonationItem : BaseEntity
{
    public Guid DonationId { get; set; }
    public Donation Donation { get; set; } = default!;

    public Guid? NeedId { get; set; }
    public Need? Need { get; set; }

    public string ItemName { get; set; } = default!;
    public int Quantity { get; set; }
    public ItemCondition Condition { get; set; }
}