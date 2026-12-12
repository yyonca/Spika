using FluentValidation;

namespace Spika.Application.Features.Donations.Commands.CreateDonation;

public class CreateDonationCommandValidator : AbstractValidator<CreateDonationCommand>
{
    public CreateDonationCommandValidator()
    {
        RuleFor(x => x.DonorId)
            .NotEmpty().WithMessage("Bağışçı kimliği zorunludur.");

        RuleFor(x => x.SchoolId)
            .NotEmpty().WithMessage("Okul kimliği zorunludur.");

        RuleFor(x => x.DeliveryMethod)
            .IsInEnum().WithMessage("Geçersiz teslim yöntemi.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Bağış en az bir ürün içermelidir.");

        // Aynı ihtiyaç bir bağışta iki kez yer alamaz (kalan miktar kontrolünü atlatmasın)
        RuleFor(x => x.Items)
            .Must(items => items.Where(i => i.NeedId.HasValue).GroupBy(i => i.NeedId).All(g => g.Count() == 1))
            .WithMessage("Aynı ihtiyaç bağışta yalnızca bir kez yer alabilir.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ItemName)
                .NotEmpty().WithMessage("Ürün adı zorunludur.")
                .MaximumLength(150).WithMessage("Ürün adı en fazla 150 karakter olabilir.");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("Ürün adedi sıfırdan büyük olmalıdır.");

            item.RuleFor(i => i.ItemCondition)
                .IsInEnum().WithMessage("Geçersiz ürün durumu.");
        });
    }
}