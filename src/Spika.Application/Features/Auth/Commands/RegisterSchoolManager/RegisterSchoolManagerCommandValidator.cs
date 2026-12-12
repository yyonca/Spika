using FluentValidation;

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
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.")
            .MaximumLength(100).WithMessage("E-posta en fazla 100 karakter olabilir.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Parola zorunludur.")
            .MinimumLength(6).WithMessage("Parola en az 6 karakter olmalıdır.");

        RuleFor(x => x.SchoolName)
            .NotEmpty().WithMessage("Okul adı zorunludur.")
            .MaximumLength(200).WithMessage("Okul adı en fazla 200 karakter olabilir.");

        RuleFor(x => x.SchoolType)
            .IsInEnum().WithMessage("Geçersiz okul türü.");

        RuleFor(x => x.StudentCount)
            .GreaterThan(0).WithMessage("Öğrenci sayısı sıfırdan büyük olmalıdır.");

        RuleFor(x => x.Province)
            .NotEmpty().WithMessage("İl zorunludur.")
            .MaximumLength(50).WithMessage("İl en fazla 50 karakter olabilir.");

        RuleFor(x => x.District)
            .NotEmpty().WithMessage("İlçe zorunludur.")
            .MaximumLength(50).WithMessage("İlçe en fazla 50 karakter olabilir.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90).WithMessage("Enlem -90 ile 90 arasında olmalıdır.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180).WithMessage("Boylam -180 ile 180 arasında olmalıdır.");
    }
}
