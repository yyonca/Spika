using FluentValidation;

namespace Spika.Application.Features.Donations.Commands.RejectDonation;

public class RejectDonationCommandValidator : AbstractValidator<RejectDonationCommand>
{
    public RejectDonationCommandValidator()
    {
        RuleFor(x => x.PackageCode)
            .Must(c => !string.IsNullOrWhiteSpace(c)).WithMessage("Paket kodu zorunludur.")
            .MaximumLength(50).WithMessage("Paket kodu en fazla 50 karakter olabilir.");

        RuleFor(x => x.Reason)
            .Must(r => r is not null && r.Trim().Length >= 5).WithMessage("Reddetme gerekçesi en az 5 karakter olmalıdır.")
            .MaximumLength(500).WithMessage("Gerekçe en fazla 500 karakter olabilir.");
    }
}
