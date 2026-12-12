using MediatR;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;

namespace Spika.Application.Features.Schools.Commands.VerifySchool;

public record VerifySchoolCommand(Guid SchoolId, bool IsVerified) : IRequest<bool>;

public class VerifySchoolCommandHandler : IRequestHandler<VerifySchoolCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public VerifySchoolCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(VerifySchoolCommand request, CancellationToken cancellationToken)
    {
        var school = await _context.Schools.FindAsync(new object[] { request.SchoolId }, cancellationToken);
        if (school == null)
        {
            throw new NotFoundException("Okul bulunamadı.");
        }

        // Onaylanan okul bağışçılara görünür; reddedilen okul bekleyenler listesinden düşer
        school.IsVerified = request.IsVerified;
        school.IsRejected = !request.IsVerified;
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}