using FluentValidation;

namespace Spika.Application.Features.Mentoring.Commands.CreateSlot;

public class CreateSlotCommandValidator : AbstractValidator<CreateSlotCommand>
{
    public CreateSlotCommandValidator()
    {
        RuleFor(x => x.StartTime)
            .Must(start => start.ToUniversalTime() > DateTime.UtcNow)
            .WithMessage("Slot ileri bir tarihte başlamalıdır.");

        RuleFor(x => x.EndTime)
            .Must((cmd, end) => end > cmd.StartTime)
            .WithMessage("Bitiş saati başlangıçtan sonra olmalıdır.")
            .Must((cmd, end) => end - cmd.StartTime <= TimeSpan.FromHours(3))
            .WithMessage("Bir slot en fazla 3 saat olabilir.");
    }
}
