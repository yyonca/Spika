using MediatR;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Domain.Enums;

namespace Spika.Application.Features.Schools.Commands.CreateNeed;

public record CreateNeedCommand(
    Guid SchoolId,
    Guid RequestingUserId,
    NeedCategory Category,
    string ItemName,
    int Quantity,
    string AgeGroup,
    bool OnlyNewOrLightlyUsed,
    bool NoSmallParts,
    bool CleanAndComplete
) : IRequest<Guid>;

public class CreateNeedCommandHandler : IRequestHandler<CreateNeedCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateNeedCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateNeedCommand request, CancellationToken cancellationToken)
    {
        var school = await _context.Schools.FindAsync(new object[] { request.SchoolId }, cancellationToken);
        if (school == null)
        {
            throw new NotFoundException("Okul bulunamadı.");
        }

        if (school.ManagerId != request.RequestingUserId)
        {
            throw new ForbiddenException("Yalnızca kendi okulunuzun ihtiyaçlarını yönetebilirsiniz.");
        }

        var need = new Domain.Entities.Need
        {
            Id = Guid.NewGuid(),
            SchoolId = request.SchoolId,
            Category = request.Category,
            ItemName = request.ItemName,
            Quantity = request.Quantity,
            FulfilledQuantity = 0,
            ReservedQuantity = 0,
            AgeGroup = request.AgeGroup,
            OnlyNewOrLightlyUsed = request.OnlyNewOrLightlyUsed,
            NoSmallParts = request.NoSmallParts,
            CleanAndComplete = request.CleanAndComplete,
            CreatedAt = DateTime.UtcNow
        };

        _context.Needs.Add(need);
        await _context.SaveChangesAsync(cancellationToken);

        return need.Id;
    }
}