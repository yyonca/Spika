using Spika.Domain.Enums;

namespace Spika.Application.DTOs;

// Okulun adı, türü, il/ilçesi ve konumu MEB listesinden gelir
public record CreateSchoolRequest(int StudentCount, string Address);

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
