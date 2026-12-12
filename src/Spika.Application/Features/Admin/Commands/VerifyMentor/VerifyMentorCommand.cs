using MediatR;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;

namespace Spika.Application.Features.Admin.Commands.VerifyMentor;

public record VerifyMentorCommand(
    Guid MentorId,
    bool IsVerified
) : IRequest<bool>;

public class VerifyMentorCommandHandler : IRequestHandler<VerifyMentorCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public VerifyMentorCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(VerifyMentorCommand request, CancellationToken cancellationToken)
    {
        var mentor = await _context.Mentors.FindAsync(new object[] { request.MentorId }, cancellationToken);
        if (mentor == null)
        {
            throw new NotFoundException("Mentor profili bulunamadı.");
        }

        mentor.IsVerified = request.IsVerified;
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}