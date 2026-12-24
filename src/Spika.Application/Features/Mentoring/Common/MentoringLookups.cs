using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Domain.Entities;

namespace Spika.Application.Features.Mentoring.Common;

// Mentorluk işlemlerinde giriş yapan kullanıcının mentor profilini veya okulunu bulur
internal static class MentoringLookups
{
    public static async Task<Mentor> GetMentorAsync(this IApplicationDbContext context, Guid userId, CancellationToken cancellationToken)
    {
        return await context.Mentors.FirstOrDefaultAsync(m => m.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("Mentor profili bulunamadı.");
    }

    // Birden fazla okulu olan yetkili için okul paneliyle aynı kural: ilk kaydedilen okul
    public static async Task<School> GetManagedSchoolAsync(this IApplicationDbContext context, Guid managerId, CancellationToken cancellationToken)
    {
        return await context.Schools
            .Where(s => s.ManagerId == managerId)
            .OrderBy(s => s.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Bu kullanıcıya bağlı bir okul bulunamadı.");
    }
}
