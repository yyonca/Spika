using FluentValidation;

namespace Spika.Application.Features.Schools.Commands.CreateNeed;

public class CreateNeedCommandValidator : AbstractValidator<CreateNeedCommand>
{
    public CreateNeedCommandValidator()
    {
        RuleFor(x => x.SchoolId)
            .NotEmpty().WithMessage("Okul kimliği zorunludur.");

        RuleFor(x => x.RequestingUserId)
            .NotEmpty().WithMessage("Kullanıcı kimliği zorunludur.");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Geçersiz ihtiyaç kategorisi.");

        RuleFor(x => x.ItemName)
            .NotEmpty().WithMessage("Ürün adı zorunludur.")
            .MaximumLength(150).WithMessage("Ürün adı en fazla 150 karakter olabilir.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Adet sıfırdan büyük olmalıdır.");

        RuleFor(x => x.AgeGroup)
            .NotEmpty().WithMessage("Yaş grubu zorunludur.")
            .MaximumLength(50).WithMessage("Yaş grubu en fazla 50 karakter olabilir.");
    }
}