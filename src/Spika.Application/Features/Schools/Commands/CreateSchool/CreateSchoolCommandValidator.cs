using FluentValidation;

namespace Spika.Application.Features.Schools.Commands.CreateSchool;

public class CreateSchoolCommandValidator : AbstractValidator<CreateSchoolCommand>
{
    public CreateSchoolCommandValidator()
    {
        RuleFor(x => x.ManagerId)
            .NotEmpty().WithMessage("Yönetici kimliği zorunludur.");

        RuleFor(x => x.StudentCount)
            .GreaterThan(0).WithMessage("Öğrenci sayısı sıfırdan büyük olmalıdır.");

        // Bağışçılar paketi kargoyla doğrudan bu adrese gönderir
        RuleFor(x => x.Address)
            .Must(a => a is not null && a.Trim().Length >= 10).WithMessage("Açık adres zorunludur (mahalle, sokak, no; en az 10 karakter).")
            .MaximumLength(500).WithMessage("Adres en fazla 500 karakter olabilir.");
    }
}
