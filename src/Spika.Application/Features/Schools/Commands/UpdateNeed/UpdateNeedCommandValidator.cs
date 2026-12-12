using FluentValidation;

namespace Spika.Application.Features.Schools.Commands.UpdateNeed;

public class UpdateNeedCommandValidator : AbstractValidator<UpdateNeedCommand>
{
    public UpdateNeedCommandValidator()
    {
        RuleFor(x => x.NeedId)
            .NotEmpty().WithMessage("İhtiyaç kimliği zorunludur.");

        RuleFor(x => x.RequestingUserId)
            .NotEmpty().WithMessage("Kullanıcı kimliği zorunludur.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Adet sıfırdan büyük olmalıdır.");

        RuleFor(x => x.AgeGroup)
            .NotEmpty().WithMessage("Yaş grubu zorunludur.")
            .MaximumLength(50).WithMessage("Yaş grubu en fazla 50 karakter olabilir.");
    }
}
