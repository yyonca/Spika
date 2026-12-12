using MediatR;
using Microsoft.EntityFrameworkCore;
using Spika.Application.Common.Exceptions;
using Spika.Application.Common.Interfaces;

namespace Spika.Application.Features.Mentoring.Queries.GetMySlots;

public record GetMySlotsQuery(Guid UserId) : IRequest<List<SlotDto>>;

public record SlotDto(Guid Id, DateTime StartTime, DateTime EndTime, bool IsReserved);

public class GetMySlotsQueryHandler : IRequestHandler<GetMySlotsQuery, List<SlotDto>>
{
    private readonly IApplicationDbContext _context;

    public GetMySlotsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<SlotDto>> Handle(GetMySlotsQuery request, CancellationToken cancellationToken)
    {
        var mentor = await _context.Mentors.FirstOrDefaultAsync(m => m.UserId == request.UserId, cancellationToken)
            ?? throw new NotFoundException("Mentor profili bulunamadı.");

        return await _context.Slots
            .Where(s => s.MentorId == mentor.Id)
            .OrderBy(s => s.StartTime)
            .Select(s => new SlotDto(s.Id, s.StartTime, s.EndTime, s.Reservation != null))
            .ToListAsync(cancellationToken);
    }
}
