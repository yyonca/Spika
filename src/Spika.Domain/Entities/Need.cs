using Spika.Domain.Common;
using Spika.Domain.Enums;

namespace Spika.Domain.Entities;

public class Need : BaseEntity
{
    public Guid SchoolId { get; set; }
    public School School { get; set; } = default!;

    public NeedCategory Category { get; set; }
    public string ItemName { get; set; } = default!;
    public int Quantity { get; set; }
    public int FulfilledQuantity { get; set; }
    public int ReservedQuantity { get; set; }
    public string AgeGroup { get; set; } = default!;
    public bool OnlyNewOrLightlyUsed { get; set; }
    public bool NoSmallParts { get; set; }
    public bool CleanAndComplete { get; set; }

    public NeedStatus Status
    {
        get
        {
            if (FulfilledQuantity >= Quantity) return NeedStatus.Fulfilled;
            if (FulfilledQuantity > 0 || ReservedQuantity > 0) return NeedStatus.PartiallyFulfilled;
            return NeedStatus.Open;
        }
    }

    public ICollection<DonationItem> DonationItems { get; set; } = new List<DonationItem>();
}