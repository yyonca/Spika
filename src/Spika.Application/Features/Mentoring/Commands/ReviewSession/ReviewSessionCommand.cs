using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;
using Spika.Application.Features.Mentoring.Common;
using Spika.Domain.Entities;

namespace Spika.Application.Features.Mentoring.Commands.ReviewSession;

// Okul tamamlanmış seansı bir kez puanlar ve isteğe bağlı yorum bırakır
public record ReviewSessionCommand(Guid UserId, Guid ReservationId, int Rating, string? Comment) : IRequest;

public class ReviewSessionCommandHandler : IRequestHandler<ReviewSessionCommand>
{
    private readonly IApplicationDbContext _context;

    public ReviewSessionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(ReviewSessionCommand request, CancellationToken cancellationToken)
    {
        var school = await _context.GetManagedSchoolAsync(request.UserId, cancellationToken);

        var reservation = await _context.Reservations
            .Include(r => r.Review)
            .FirstOrDefaultAsync(r => r.Id == request.ReservationId && r.SchoolId == school.Id, cancellationToken)
            ?? throw new NotFoundException("Rezervasyon bulunamadı.");

        if (reservation.CompletedAt == null)
        {
            throw new ConflictException("Seans mentor tarafından tamamlandı olarak işaretlenmeden değerlendirilemez.");
        }

        if (reservation.Review != null)
        {
            throw new ConflictException("Bu seansı zaten değerlendirdiniz.");
        }

        var comment = request.Comment?.Trim();

        _context.Reviews.Add(new Review
        {
            Id = Guid.NewGuid(),
            ReservationId = reservation.Id,
            Rating = request.Rating,
            Comment = string.IsNullOrEmpty(comment) ? null : comment,
            CreatedAt = DateTime.UtcNow
        });

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // ReservationId üzerindeki unique index: aynı anda iki değerlendirme gönderildi
            throw new ConflictException("Bu seansı zaten değerlendirdiniz.");
        }
    }
}
