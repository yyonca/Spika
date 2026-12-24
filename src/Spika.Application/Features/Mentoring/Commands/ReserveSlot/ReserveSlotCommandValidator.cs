using FluentValidation;

namespace Spika.Application.Features.Mentoring.Commands.ReserveSlot;

public class ReserveSlotCommandValidator : AbstractValidator<ReserveSlotCommand>
{
    public ReserveSlotCommandValidator()
    {
        RuleFor(x => x.SlotId)
            .NotEmpty().WithMessage("Slot kimliği zorunludur.");

        RuleFor(x => x.Topic)
            .Must(t => !string.IsNullOrWhiteSpace(t)).WithMessage("Seans konusu zorunludur.")
            .MaximumLength(200).WithMessage("Konu en fazla 200 karakter olabilir.");
    }
}
