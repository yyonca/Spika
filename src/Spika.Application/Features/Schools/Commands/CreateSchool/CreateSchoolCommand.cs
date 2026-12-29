using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Schools.Common;

namespace Spika.Application.Features.Schools.Commands.CreateSchool;

// Okulu olmayan okul yetkilisi okulunu ekler. Kayıttaki kuralın aynısı: okul, yetkilinin MEB kurumsal
// e-postasındaki kurum koduyla MEB listesinde aranır; bulunursa otomatik onaylanır, bulunamazsa reddedilir.
public record CreateSchoolCommand(Guid ManagerId, int StudentCount, string Address) : IRequest<Guid>;

public class CreateSchoolCommandHandler : IRequestHandler<CreateSchoolCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateSchoolCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateSchoolCommand request, CancellationToken cancellationToken)
    {
        var manager = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.ManagerId, cancellationToken)
            ?? throw new NotFoundException("Kullanıcı bulunamadı.");

        if (await _context.Schools.AnyAsync(s => s.ManagerId == manager.Id, cancellationToken))
        {
            throw new ConflictException("Hesabınıza bağlı bir okul zaten var.");
        }

        var mebSchool = await MebSchoolRegistry.FindRegistrableAsync(_context, manager.Email, cancellationToken);
        var school = MebSchoolRegistry.CreateSchool(mebSchool, manager.Id, request.StudentCount, request.Address, DateTime.UtcNow);

        _context.Schools.Add(school);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictException("Bu okul az önce başka bir hesapla kaydedildi.");
        }

        return school.Id;
    }
}
