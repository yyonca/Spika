using FluentValidation;

namespace Spika.Application.Features.Auth.Commands.RegisterMentor;

public class RegisterMentorCommandValidator : AbstractValidator<RegisterMentorCommand>
{
    public RegisterMentorCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Ad soyad zorunludur.")
            .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-posta zorunludur.")
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.")
            .MaximumLength(100).WithMessage("E-posta en fazla 100 karakter olabilir.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Parola zorunludur.")
            .MinimumLength(6).WithMessage("Parola en az 6 karakter olmalıdır.");

        RuleFor(x => x.Expertise)
            .NotEmpty().WithMessage("Uzmanlık alanı zorunludur.")
            .MaximumLength(200).WithMessage("Uzmanlık alanı en fazla 200 karakter olabilir.");

        RuleFor(x => x.GradeLevels)
            .NotEmpty().WithMessage("Sınıf düzeyleri zorunludur.")
            .MaximumLength(100).WithMessage("Sınıf düzeyleri en fazla 100 karakter olabilir.");
    }
}
