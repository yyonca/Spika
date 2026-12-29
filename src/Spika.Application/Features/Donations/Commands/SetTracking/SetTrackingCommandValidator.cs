using FluentValidation;

namespace Spika.Application.Features.Donations.Commands.SetTracking;

public class SetTrackingCommandValidator : AbstractValidator<SetTrackingCommand>
{
    public SetTrackingCommandValidator()
    {
        RuleFor(x => x.CargoCompany)
            .IsInEnum().WithMessage("Geçersiz kargo firması.");

        RuleFor(x => x.TrackingNumber)
            .Must(t => !string.IsNullOrWhiteSpace(t)).WithMessage("Takip numarası zorunludur.")
            .Must(t => t is null || t.Trim().Length is >= 6 and <= 50).WithMessage("Takip numarası 6 ile 50 karakter arasında olmalıdır.")
            .Matches("^\\s*[A-Za-z0-9-]+\\s*$").WithMessage("Takip numarası yalnızca harf, rakam ve tire içerebilir.");
    }
}
