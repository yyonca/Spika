using FluentValidation;

namespace Spika.Application.Features.Mentoring.Commands.ReviewSession;

public class ReviewSessionCommandValidator : AbstractValidator<ReviewSessionCommand>
{
    public ReviewSessionCommandValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5).WithMessage("Puan 1 ile 5 arasında olmalıdır.");

        RuleFor(x => x.Comment)
            .MaximumLength(500).WithMessage("Yorum en fazla 500 karakter olabilir.");
    }
}
