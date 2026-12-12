using FluentValidation;

namespace Spika.Application.Features.Schools.Commands.CreateSchool;

public class CreateSchoolCommandValidator : AbstractValidator<CreateSchoolCommand>
{
    public CreateSchoolCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Okul adı zorunludur.")
            .MaximumLength(200).WithMessage("Okul adı en fazla 200 karakter olabilir.");

        RuleFor(x => x.Province)
            .NotEmpty().WithMessage("İl zorunludur.")
            .MaximumLength(50).WithMessage("İl en fazla 50 karakter olabilir.");

        RuleFor(x => x.District)
            .NotEmpty().WithMessage("İlçe zorunludur.")
            .MaximumLength(50).WithMessage("İlçe en fazla 50 karakter olabilir.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Geçersiz okul türü.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90).WithMessage("Enlem -90 ile 90 arasında olmalıdır.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180).WithMessage("Boylam -180 ile 180 arasında olmalıdır.");

        RuleFor(x => x.StudentCount)
            .GreaterThan(0).WithMessage("Öğrenci sayısı sıfırdan büyük olmalıdır.");

        RuleFor(x => x.ManagerId)
            .NotEmpty().WithMessage("Yönetici kimliği zorunludur.");
    }
}