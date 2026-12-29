using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.DTOs;
using Spika.Application.Features.Donations.Common;
using Spika.Domain.Entities;
using Spika.Domain.Enums;

namespace Spika.Application.Features.Donations.Commands.CreateDonation;

public record CreateDonationCommand(
    Guid DonorId,
    Guid SchoolId,
    bool IsAnonymous,
    List<DonationItemDto> Items
) : IRequest<CreateDonationResult>;

public record DonationItemDto(
    Guid? NeedId,
    string ItemName,
    int Quantity,
    ItemCondition ItemCondition
);

public class CreateDonationCommandHandler : IRequestHandler<CreateDonationCommand, CreateDonationResult>
{
    private readonly IApplicationDbContext _context;

    public CreateDonationCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CreateDonationResult> Handle(CreateDonationCommand request, CancellationToken cancellationToken)
    {
        // Bağış yalnızca doğrulanmış okullara yapılabilir
        var school = await _context.Schools
            .Include(s => s.Needs)
            .FirstOrDefaultAsync(s => s.Id == request.SchoolId && s.IsVerified && !s.IsRejected, cancellationToken);

        if (school == null)
        {
            throw new NotFoundException("Okul bulunamadı.");
        }

        var now = DateTime.UtcNow;
        var packageCode = DonationRules.NewPackageCode(now);

        var donation = new Donation
        {
            Id = Guid.NewGuid(),
            PackageCode = packageCode,
            DonorId = request.DonorId,
            SchoolId = request.SchoolId,
            Status = DonationStatus.AwaitingShipment,
            TrackingCheck = TrackingCheckStatus.NotChecked,
            IsAnonymous = request.IsAnonymous,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var itemDto in request.Items)
        {
            var itemName = itemDto.ItemName;

            if (itemDto.NeedId is { } needId)
            {
                var need = school.Needs.FirstOrDefault(n => n.Id == needId)
                    ?? throw new NotFoundException("İhtiyaç bu okulda bulunamadı.");

                // Kalan ihtiyaç: henüz karşılanmamış ve başka bağışlarla rezerve edilmemiş miktar
                var remaining = need.Quantity - need.FulfilledQuantity - need.ReservedQuantity;
                if (itemDto.Quantity > remaining)
                {
                    throw new ConflictException($"\"{need.ItemName}\" için en fazla {Math.Max(remaining, 0)} adet bağışlanabilir.");
                }

                // Kabul koşulu: okul yalnızca yeni veya az kullanılmış ürün istiyorsa kullanılmış ürün kabul edilmez
                if (need.OnlyNewOrLightlyUsed && itemDto.ItemCondition == ItemCondition.Used)
                {
                    throw new ConflictException($"\"{need.ItemName}\" için yalnızca yeni veya az kullanılmış ürün kabul ediliyor.");
                }

                // Bağış teslim edilene kadar miktar rezerve edilir; xmin eşzamanlı bağışlarda çakışmayı yakalar
                need.ReservedQuantity += itemDto.Quantity;
                itemName = need.ItemName;
            }

            donation.DonationItems.Add(new DonationItem
            {
                Id = Guid.NewGuid(),
                NeedId = itemDto.NeedId,
                ItemName = itemName,
                Quantity = itemDto.Quantity,
                Condition = itemDto.ItemCondition,
                CreatedAt = DateTime.UtcNow
            });
        }

        donation.StatusHistories.Add(new DonationStatusHistory
        {
            Id = Guid.NewGuid(),
            OldStatus = DonationStatus.AwaitingShipment,
            NewStatus = DonationStatus.AwaitingShipment,
            ChangedById = request.DonorId,
            Reason = "Bağış oluşturuldu; paketin kargoya verilmesi bekleniyor.",
            ChangedAt = DateTime.UtcNow
        });

        _context.Donations.Add(donation);
        await _context.SaveChangesAsync(cancellationToken);

        return new CreateDonationResult(packageCode, school.Name, school.Address);
    }
}
