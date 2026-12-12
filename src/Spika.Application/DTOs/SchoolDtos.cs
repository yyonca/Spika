using Spika.Domain.Enums;

namespace Spika.Application.DTOs;

public record CreateSchoolRequest(
    string Name,
    SchoolType Type,
    int StudentCount,
    string Province,
    string District,
    double Latitude,
    double Longitude
);

public record CreateNeedRequest(
    NeedCategory Category,
    string ItemName,
    int Quantity,
    string AgeGroup,
    bool OnlyNewOrLightlyUsed,
    bool NoSmallParts,
    bool CleanAndComplete
);

public record UpdateNeedRequest(
    int Quantity,
    string AgeGroup,
    bool OnlyNewOrLightlyUsed,
    bool NoSmallParts,
    bool CleanAndComplete
);

public record CreateDonationItemRequest(
    Guid NeedId,
    int Quantity,
    ItemCondition ItemCondition
);

public record CreateDonationRequest(
    Guid SchoolId,
    DeliveryMethod DeliveryMethod,
    bool IsAnonymous,
    List<CreateDonationItemRequest> Items
);

public record CreateDonationResponse(string PackageCode);
