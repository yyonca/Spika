using FluentValidation;

namespace Spika.Application.Features.Mentoring.Commands.SetMeetingLink;

public class SetMeetingLinkCommandValidator : AbstractValidator<SetMeetingLinkCommand>
{
    public SetMeetingLinkCommandValidator()
    {
        RuleFor(x => x.MeetingLink)
            .NotEmpty().WithMessage("Toplantı bağlantısı boş olamaz.")
            .MaximumLength(500).WithMessage("Bağlantı en fazla 500 karakter olabilir.")
            .Must(BeHttpUrl).WithMessage("Bağlantı http:// veya https:// ile başlayan geçerli bir adres olmalıdır.");
    }

    private static bool BeHttpUrl(string? link)
    {
        return Uri.TryCreate(link?.Trim(), UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
