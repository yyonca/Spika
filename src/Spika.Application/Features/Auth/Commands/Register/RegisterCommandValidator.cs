using FluentValidation;
using Spika.Domain.Enums;

namespace Spika.Application.Features.Auth.Commands.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Request.FullName)
            .NotEmpty().WithMessage("Ad soyad zorunludur.")
            .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");

        RuleFor(x => x.Request.Email)
            .NotEmpty().WithMessage("E-posta zorunludur.")
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.")
            .MaximumLength(100).WithMessage("E-posta en fazla 100 karakter olabilir.");

        RuleFor(x => x.Request.Password)
            .NotEmpty().WithMessage("Parola zorunludur.")
            .MinimumLength(6).WithMessage("Parola en az 6 karakter olmalıdır.");

        // Genel kayıt yalnızca bağışçı içindir. Okul yetkilisi MEB kontrolünden geçen register-school ile,
        // mentor profil bilgileriyle register-mentor ile kayıt olur; admin kayıt ekranından açılamaz.
        RuleFor(x => x.Request.Role)
            .Equal(UserRole.Donor).WithMessage("Bu kayıt formu yalnızca bağışçılar içindir. Okul ve mentor kaydı için ilgili sekmeyi kullanın.");
    }
}