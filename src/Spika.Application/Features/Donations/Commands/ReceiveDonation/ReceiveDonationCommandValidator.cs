using FluentValidation;

namespace Spika.Application.Features.Donations.Commands.ReceiveDonation;

public class ReceiveDonationCommandValidator : AbstractValidator<ReceiveDonationCommand>
{
    public ReceiveDonationCommandValidator()
    {
        RuleFor(x => x.PackageCode)
            .Must(c => !string.IsNullOrWhiteSpace(c)).WithMessage("Paket kodu zorunludur.")
            .MaximumLength(50).WithMessage("Paket kodu en fazla 50 karakter olabilir.");
    }
}
