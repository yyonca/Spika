using FluentValidation;

namespace Spika.Application.Features.Donations.Commands.SetTrackingCheck;

public class SetTrackingCheckCommandValidator : AbstractValidator<SetTrackingCheckCommand>
{
    public SetTrackingCheckCommandValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Geçersiz kontrol durumu.");
    }
}
