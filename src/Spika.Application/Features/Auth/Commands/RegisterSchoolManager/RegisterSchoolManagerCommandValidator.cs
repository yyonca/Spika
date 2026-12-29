using FluentValidation;
using Spika.Application.Features.Schools.Common;

namespace Spika.Application.Features.Auth.Commands.RegisterSchoolManager;

public class RegisterSchoolManagerCommandValidator : AbstractValidator<RegisterSchoolManagerCommand>
{
    public RegisterSchoolManagerCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Ad soyad zorunludur.")
            .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-posta zorunludur.")
            .MaximumLength(100).WithMessage("E-posta en fazla 100 karakter olabilir.")
            .Must(MebSchoolRegistry.IsMebEmail)
            .WithMessage($"Okulunuzun MEB kurumsal e-posta adresini girin (kurumkodu@{MebSchoolRegistry.MebEmailDomain}).");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Parola zorunludur.")
            .MinimumLength(6).WithMessage("Parola en az 6 karakter olmalıdır.");

        RuleFor(x => x.StudentCount)
            .GreaterThan(0).WithMessage("Öğrenci sayısı sıfırdan büyük olmalıdır.");

        // Bağışçılar paketi kargoyla doğrudan bu adrese gönderir
        RuleFor(x => x.Address)
            .Must(a => a is not null && a.Trim().Length >= 10).WithMessage("Açık adres zorunludur (mahalle, sokak, no; en az 10 karakter).")
            .MaximumLength(500).WithMessage("Adres en fazla 500 karakter olabilir.");
    }
}
