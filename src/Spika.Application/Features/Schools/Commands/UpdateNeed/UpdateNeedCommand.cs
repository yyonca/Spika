using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;

namespace Spika.Application.Features.Schools.Commands.UpdateNeed;

public record UpdateNeedCommand(
    Guid SchoolId,
    Guid NeedId,
    Guid RequestingUserId,
    int Quantity,
    string AgeGroup,
    bool OnlyNewOrLightlyUsed,
    bool NoSmallParts,
    bool CleanAndComplete
) : IRequest<bool>;

public class UpdateNeedCommandHandler : IRequestHandler<UpdateNeedCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateNeedCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateNeedCommand request, CancellationToken cancellationToken)
    {
        var need = await _context.Needs
            .Include(n => n.School)
            .FirstOrDefaultAsync(n => n.Id == request.NeedId, cancellationToken);

        if (need == null || need.SchoolId != request.SchoolId)
        {
            throw new NotFoundException("İhtiyaç bulunamadı.");
        }

        if (need.School.ManagerId != request.RequestingUserId)
        {
            throw new ForbiddenException("Yalnızca kendi okulunuzun ihtiyaçlarını yönetebilirsiniz.");
        }

        // Teslim edilmiş ve bağışla ayrılmış miktarın altına inilemez; aksi hâlde bağışçının ayırdığı ürün boşa çıkar
        var committed = need.FulfilledQuantity + need.ReservedQuantity;
        if (request.Quantity < committed)
        {
            throw new ConflictException(
                $"Adet en az {committed} olmalı: {need.FulfilledQuantity} adet teslim edildi, {need.ReservedQuantity} adet bağışla ayrıldı.");
        }

        need.Quantity = request.Quantity;
        need.AgeGroup = request.AgeGroup;
        need.OnlyNewOrLightlyUsed = request.OnlyNewOrLightlyUsed;
        need.NoSmallParts = request.NoSmallParts;
        need.CleanAndComplete = request.CleanAndComplete;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
