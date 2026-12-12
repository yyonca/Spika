using MediatR;
using Spika.Application.Common.Interfaces;
using Spika.Domain.Enums;
using Spika.Domain.Entities;

namespace Spika.Application.Features.Schools.Commands.CreateSchool;

public record CreateSchoolCommand(
    string Name,
    SchoolType Type,
    int StudentCount,
    string Province,
    string District,
    double Latitude,
    double Longitude,
    Guid ManagerId
) : IRequest<Guid>;

public class CreateSchoolCommandHandler : IRequestHandler<CreateSchoolCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateSchoolCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateSchoolCommand request, CancellationToken cancellationToken)
    {
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Type = request.Type,
            StudentCount = request.StudentCount,
            Province = request.Province,
            District = request.District,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            ManagerId = request.ManagerId,
            IsVerified = false, // Admin onayına kadar bağışçılara görünmez
            IsDigitallyReady = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Schools.Add(school);
        await _context.SaveChangesAsync(cancellationToken);

        return school.Id;
    }
}